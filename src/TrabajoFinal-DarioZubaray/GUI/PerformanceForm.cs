using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

using BE.DTOs;
using BE.Entities;
using BE.Properties;
using BLL.Helpers;
using BLL.Interfaces;

namespace TrabajoFinal_DarioZubaray
{
    public partial class PerformanceForm : Form
    {
        #region Clases Auxiliares
        private sealed class CourseGridRow
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Day { get; set; }
            public string StartTime { get; set; }
            public string EndTime { get; set; }
            public string Classroom { get; set; }
        }
        #endregion

        #region Propiedades
        private readonly UserBE _currentUser;
        private readonly ICourseBLL _courseBLL;
        private readonly IReportBLL _reportBLL;
        private List<CourseBE> _courses = new List<CourseBE>();
        #endregion

        #region Constructor
        public PerformanceForm(UserBE user)
        {
            InitializeComponent();
            _currentUser = user;
            _courseBLL = ServiceLocatorBLL.CreateCourseBLL();
            _reportBLL = ServiceLocatorBLL.CreateReportBLL();
            ApplyResources();
            LoadCourses();
            ThemeHelper.ApplyTheme(this, _currentUser.Theme ?? ThemeHelper.DefaultTheme);
            ShowChartMessage(Resources.Chart_GenerateFirst);
        }
        #endregion

        #region Métodos
        private void ApplyResources()
        {
            this.Text = Resources.PerformanceForm_Title;
            lblCoursesTitle.Text = Resources.PerformanceForm_CoursesTitle;
            lblCourseSearch.Text = Resources.PerformanceForm_CourseSearchLabel;
            btnCourseSearch.Text = Resources.PerformanceForm_SearchButton;
            btnConsult.Text = Resources.PerformanceForm_ConsultButton;
            tabData.Text = Resources.Chart_TabData;
            tabCharts.Text = Resources.Chart_TabCharts;
        }

        private void LoadCourses()
        {
            _courses = _courseBLL.FindAll().Where(c => c.IsActive).ToList();
            BindCourses(_courses);

            if (_courses.Count == 0)
            {
                btnConsult.Enabled = false;
                MessageBox.Show(Resources.PerformanceForm_NoCourses,
                    Resources.PerformanceForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BindCourses(List<CourseBE> courses)
        {
            var coursesGrid = courses.Select(c => new CourseGridRow
            {
                Id = c.Id,
                Name = c.Name,
                Day = GetDayOfWeekName(c.DayOfWeek),
                StartTime = c.StartTime.HasValue ? c.StartTime.Value.ToString(@"hh\:mm") : "-",
                EndTime = c.EndTime.HasValue ? c.EndTime.Value.ToString(@"hh\:mm") : "-",
                Classroom = c.ClassroomName ?? "-"
            }).ToList();

            dgvCourses.DataSource = null;
            dgvCourses.DataSource = coursesGrid;
            ConfigureCoursesGrid();
        }

        private void ConfigureCoursesGrid()
        {
            if (dgvCourses.Columns.Count == 0)
            {
                return;
            }

            dgvCourses.Columns["Id"].Visible = false;
            dgvCourses.Columns["Name"].HeaderText = Resources.CourseManagementForm_ColName;
            dgvCourses.Columns["Day"].HeaderText = Resources.CourseManagementForm_ColDay;
            dgvCourses.Columns["StartTime"].HeaderText = Resources.CourseManagementForm_ColStartTime;
            dgvCourses.Columns["EndTime"].HeaderText = Resources.CourseManagementForm_ColEndTime;
            dgvCourses.Columns["Classroom"].HeaderText = Resources.CourseManagementForm_ColClassroom;

            foreach (DataGridViewColumn column in dgvCourses.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.MultiSelect = false;
            dgvCourses.ReadOnly = true;
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;

            if (dgvCourses.Rows.Count > 0)
            {
                dgvCourses.CurrentCell = dgvCourses.Rows[0].Cells[1];
                dgvCourses.Rows[0].Selected = true;
            }
        }

        private string GetDayOfWeekName(int? dia)
        {
            if (!dia.HasValue)
            {
                return "-";
            }

            switch (dia.Value)
            {
                case 1: return Resources.Day_Monday;
                case 2: return Resources.Day_Tuesday;
                case 3: return Resources.Day_Wednesday;
                case 4: return Resources.Day_Thursday;
                case 5: return Resources.Day_Friday;
                case 6: return Resources.Day_Saturday;
                case 7: return Resources.Day_Sunday;
                default: return "-";
            }
        }

        private CourseBE GetSelectedCourse()
        {
            DataGridViewRow row = dgvCourses.CurrentRow
                ?? (dgvCourses.SelectedRows.Count > 0 ? dgvCourses.SelectedRows[0] : null);

            if (row == null || row.Cells["Id"].Value == null)
            {
                return null;
            }

            int courseId = Convert.ToInt32(row.Cells["Id"].Value);
            return _courses.FirstOrDefault(c => c.Id == courseId);
        }

        private int GetSelectedCourseId()
        {
            CourseBE course = GetSelectedCourse();
            return course == null ? 0 : course.Id;
        }

        private void LoadPerformance(int courseId)
        {
            List<StudentPerformanceBE> performance = _reportBLL.GetCoursePerformance(courseId);

            dgvPerformance.DataSource = null;
            dgvPerformance.Columns.Clear();
            lblStats.Visible = false;

            if (performance.Count == 0)
            {
                ShowChartMessage(Resources.Chart_GenerateFirst);
                MessageBox.Show(Resources.PerformanceForm_NoStudents,
                    Resources.PerformanceForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowStatistics(performance);

            DataTable dt = new DataTable();
            dt.Columns.Add("StudentId", typeof(int));
            dt.Columns.Add("Student", typeof(string));
            dt.Columns.Add("Attendance", typeof(string));
            dt.Columns.Add("GradesCount", typeof(string));
            dt.Columns.Add("Average", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            foreach (StudentPerformanceBE line in performance)
            {
                dt.Rows.Add(
                    line.StudentId,
                    line.StudentName,
                    line.AttendancePercent.HasValue ? line.AttendancePercent.Value.ToString() : "—",
                    line.GradesCount > 0 ? line.GradesCount.ToString() : "—",
                    line.Average.HasValue ? line.Average.Value.ToString("0.00") : "—",
                    GetStatusText(line.Average));
            }

            dgvPerformance.DataSource = dt;
            ConfigureGrid();
            RenderCharts(performance);
        }

        private void RenderCharts(List<StudentPerformanceBE> performance)
        {
            List<ReportChartHelper.StudentAverage> students = performance
                .Select(p => new ReportChartHelper.StudentAverage
                {
                    StudentName = p.StudentName,
                    Average = p.Average
                })
                .ToList();

            if (!ReportChartHelper.HasGradeData(students))
            {
                ShowChartMessage(Resources.Chart_NoGrades);
                return;
            }

            ReportStatisticsBE statistics = ReportStatisticsHelper.Compute(performance);
            int noGrades = statistics.TotalStudents - statistics.StudentsWithGrades;

            ReportChartHelper.Render(
                tableCharts,
                _currentUser.Theme,
                students,
                statistics.Approved,
                statistics.Failed,
                noGrades);
            ShowCharts();
        }

        private void ShowChartMessage(string message)
        {
            ReportChartHelper.Clear(tableCharts);
            tableCharts.Visible = false;
            lblChartsNoData.Text = message;
            lblChartsNoData.Visible = true;
        }

        private void ShowCharts()
        {
            lblChartsNoData.Visible = false;
            tableCharts.Visible = true;
        }

        private void ShowStatistics(List<StudentPerformanceBE> performance)
        {
            ReportStatisticsBE statistics = ReportStatisticsHelper.Compute(performance);

            lblStats.Text = string.Format(
                Resources.PerformanceForm_Stats,
                statistics.TotalStudents,
                statistics.StudentsWithGrades,
                statistics.GeneralAverage.HasValue
                    ? statistics.GeneralAverage.Value.ToString("0.00")
                    : "—",
                statistics.Approved,
                statistics.Failed,
                statistics.AverageAttendance.HasValue
                    ? statistics.AverageAttendance.Value.ToString()
                    : "—");
            lblStats.Visible = true;
        }

        private static string GetStatusText(decimal? average)
        {
            if (!average.HasValue)
            {
                return Resources.PerformanceForm_NoGrades;
            }

            return average.Value >= ReportStatisticsHelper.MinimumPassingGrade
                ? Resources.PerformanceForm_Pass
                : Resources.PerformanceForm_Fail;
        }

        private void ConfigureGrid()
        {
            if (dgvPerformance.Columns.Count == 0)
            {
                return;
            }

            dgvPerformance.Columns["StudentId"].Visible = false;
            dgvPerformance.Columns["Student"].HeaderText = Resources.PerformanceForm_ColStudent;
            dgvPerformance.Columns["Student"].ReadOnly = true;
            dgvPerformance.Columns["Student"].Width = 300;
            dgvPerformance.Columns["Attendance"].HeaderText = Resources.PerformanceForm_ColAttendance;
            dgvPerformance.Columns["Attendance"].ReadOnly = true;
            dgvPerformance.Columns["Attendance"].Width = 110;
            dgvPerformance.Columns["Attendance"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPerformance.Columns["GradesCount"].HeaderText = Resources.PerformanceForm_ColGradesCount;
            dgvPerformance.Columns["GradesCount"].ReadOnly = true;
            dgvPerformance.Columns["GradesCount"].Width = 110;
            dgvPerformance.Columns["GradesCount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPerformance.Columns["Average"].HeaderText = Resources.PerformanceForm_ColAverage;
            dgvPerformance.Columns["Average"].ReadOnly = true;
            dgvPerformance.Columns["Average"].Width = 130;
            dgvPerformance.Columns["Average"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPerformance.Columns["Status"].HeaderText = Resources.PerformanceForm_ColStatus;
            dgvPerformance.Columns["Status"].ReadOnly = true;
            dgvPerformance.Columns["Status"].Width = 100;
            dgvPerformance.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvPerformance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPerformance.MultiSelect = false;
            dgvPerformance.AllowUserToAddRows = false;
            dgvPerformance.AllowUserToDeleteRows = false;
        }
        #endregion

        #region Eventos
        private void btnCourseSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtCourseSearch.Text.Trim();

            List<CourseBE> courses = string.IsNullOrEmpty(searchText)
                ? _courses
                : _courses.Where(c => c.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            BindCourses(courses);
        }

        private void txtCourseSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCourseSearch.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void btnConsult_Click(object sender, EventArgs e)
        {
            int courseId = GetSelectedCourseId();
            if (courseId == 0)
            {
                MessageBox.Show(
                    ErrorFormatter.WithCode(Resources.PerformanceForm_SelectCourse, ErrorCodesBLL.Validation.NoSelection),
                    Resources.PerformanceForm_ValidationTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            LoadPerformance(courseId);
        }

        private void tabReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReportChartHelper.Refresh(tableCharts);
        }
        #endregion
    }
}
