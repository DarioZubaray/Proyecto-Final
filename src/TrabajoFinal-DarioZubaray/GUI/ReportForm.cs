using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using BE.DTOs;
using BE.Entities;
using BE.Properties;
using BLL.Helpers;
using BLL.Interfaces;

namespace TrabajoFinal_DarioZubaray
{
    public partial class ReportForm : Form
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
        private bool _reportGenerated;
        #endregion

        #region Constructor
        public ReportForm(UserBE user)
        {
            InitializeComponent();
            _currentUser = user;
            _courseBLL = ServiceLocatorBLL.CreateCourseBLL();
            _reportBLL = ServiceLocatorBLL.CreateReportBLL();
            ApplyResources();
            LoadTypes();
            LoadCourses();
            ThemeHelper.ApplyTheme(this, _currentUser.Theme ?? ThemeHelper.DefaultTheme);
            ShowChartMessage(Resources.Chart_GenerateFirst);
        }
        #endregion

        #region Métodos
        private void ApplyResources()
        {
            this.Text = Resources.ReportForm_Title;
            lblCoursesTitle.Text = Resources.ReportForm_CoursesTitle;
            lblCourseSearch.Text = Resources.ReportForm_CourseSearchLabel;
            btnCourseSearch.Text = Resources.ReportForm_SearchButton;
            lblType.Text = Resources.ReportForm_TypeLabel;
            btnGenerate.Text = Resources.ReportForm_GenerateButton;
            btnExport.Text = Resources.ReportForm_ExportButton;
            tabData.Text = Resources.Chart_TabData;
            tabCharts.Text = Resources.Chart_TabCharts;
        }

        private void LoadTypes()
        {
            cboType.Items.Clear();
            cboType.Items.Add(Resources.ReportForm_TypeAttendance);
            cboType.Items.Add(Resources.ReportForm_TypeGrades);
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadCourses()
        {
            _courses = _courseBLL.FindAll().Where(c => c.IsActive).ToList();
            BindCourses(_courses);

            if (_courses.Count == 0)
            {
                btnGenerate.Enabled = false;
                btnExport.Enabled = false;
                MessageBox.Show(Resources.ReportForm_NoCourses,
                    Resources.ReportForm_ValidationTitle,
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

        private bool ValidateInputs()
        {
            if (cboType.SelectedIndex < 0)
            {
                MessageBox.Show(
                    ErrorFormatter.WithCode(Resources.ReportForm_SelectType, ErrorCodesBLL.Validation.NoSelection),
                    Resources.ReportForm_ValidationTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (GetSelectedCourseId() == 0)
            {
                MessageBox.Show(
                    ErrorFormatter.WithCode(Resources.ReportForm_SelectCourse, ErrorCodesBLL.Validation.NoSelection),
                    Resources.ReportForm_ValidationTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void GenerateReport()
        {
            if (!ValidateInputs())
            {
                return;
            }

            int courseId = GetSelectedCourseId();

            if (cboType.SelectedIndex == 0)
            {
                LoadAttendanceReport(courseId);
            }
            else
            {
                LoadGradesReport(courseId);
            }
        }

        private void LoadAttendanceReport(int courseId)
        {
            List<AttendanceReportLineBE> lines = _reportBLL.GetAttendanceReport(courseId);

            dgvReport.DataSource = null;
            dgvReport.Columns.Clear();
            _reportGenerated = false;

            if (lines.Count == 0)
            {
                ShowChartMessage(Resources.Chart_GenerateFirst);
                MessageBox.Show(Resources.ReportForm_NoData,
                    Resources.ReportForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("StudentId", typeof(int));
            dt.Columns.Add("Student", typeof(string));
            dt.Columns.Add("Plans", typeof(int));
            dt.Columns.Add("Present", typeof(int));
            dt.Columns.Add("Attendance", typeof(string));

            foreach (AttendanceReportLineBE line in lines)
            {
                dt.Rows.Add(
                    line.StudentId,
                    line.StudentName,
                    line.TotalPlans,
                    line.PresentPlans,
                    line.AttendancePercent.HasValue ? line.AttendancePercent.Value.ToString() : "—");
            }

            dgvReport.DataSource = dt;

            dgvReport.Columns["StudentId"].Visible = false;
            dgvReport.Columns["Student"].HeaderText = Resources.ReportForm_ColStudent;
            dgvReport.Columns["Student"].ReadOnly = true;
            dgvReport.Columns["Student"].Width = 280;
            dgvReport.Columns["Plans"].HeaderText = Resources.ReportForm_ColPlans;
            dgvReport.Columns["Plans"].ReadOnly = true;
            dgvReport.Columns["Plans"].Width = 90;
            dgvReport.Columns["Present"].HeaderText = Resources.ReportForm_ColPresent;
            dgvReport.Columns["Present"].ReadOnly = true;
            dgvReport.Columns["Present"].Width = 90;
            dgvReport.Columns["Attendance"].HeaderText = Resources.ReportForm_ColAttendancePercent;
            dgvReport.Columns["Attendance"].ReadOnly = true;
            dgvReport.Columns["Attendance"].Width = 110;
            ConfigureGrid();
            _reportGenerated = true;
            ShowChartMessage(Resources.Chart_NotAvailable);
        }

        private void LoadGradesReport(int courseId)
        {
            List<GradeReportLineBE> lines = _reportBLL.GetGradesReport(courseId);

            dgvReport.DataSource = null;
            dgvReport.Columns.Clear();
            _reportGenerated = false;

            if (lines.Count == 0)
            {
                ShowChartMessage(Resources.Chart_GenerateFirst);
                MessageBox.Show(Resources.ReportForm_NoData,
                    Resources.ReportForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("StudentId", typeof(int));
            dt.Columns.Add("Student", typeof(string));
            dt.Columns.Add("Evaluations", typeof(int));
            dt.Columns.Add("GradesCount", typeof(int));
            dt.Columns.Add("Average", typeof(string));

            foreach (GradeReportLineBE line in lines)
            {
                dt.Rows.Add(
                    line.StudentId,
                    line.StudentName,
                    line.EvaluationsCount,
                    line.GradesCount,
                    line.Average.HasValue ? line.Average.Value.ToString("0.##") : "—");
            }

            dgvReport.DataSource = dt;

            dgvReport.Columns["StudentId"].Visible = false;
            dgvReport.Columns["Student"].HeaderText = Resources.ReportForm_ColStudent;
            dgvReport.Columns["Student"].ReadOnly = true;
            dgvReport.Columns["Student"].Width = 280;
            dgvReport.Columns["Evaluations"].HeaderText = Resources.ReportForm_ColEvaluations;
            dgvReport.Columns["Evaluations"].ReadOnly = true;
            dgvReport.Columns["Evaluations"].Width = 100;
            dgvReport.Columns["GradesCount"].HeaderText = Resources.ReportForm_ColGradesCount;
            dgvReport.Columns["GradesCount"].ReadOnly = true;
            dgvReport.Columns["GradesCount"].Width = 110;
            dgvReport.Columns["Average"].HeaderText = Resources.ReportForm_ColAverage;
            dgvReport.Columns["Average"].ReadOnly = true;
            dgvReport.Columns["Average"].Width = 130;
            ConfigureGrid();
            _reportGenerated = true;
            RenderCharts(lines);
        }

        private void RenderCharts(List<GradeReportLineBE> lines)
        {
            List<ReportChartHelper.StudentAverage> students = lines
                .Select(l => new ReportChartHelper.StudentAverage
                {
                    StudentName = l.StudentName,
                    Average = l.Average
                })
                .ToList();

            if (!ReportChartHelper.HasGradeData(students))
            {
                ShowChartMessage(Resources.Chart_NoGrades);
                return;
            }

            List<StudentPerformanceBE> performance = lines
                .Select(l => new StudentPerformanceBE
                {
                    StudentId = l.StudentId,
                    StudentName = l.StudentName,
                    Average = l.Average
                })
                .ToList();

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

        private void ConfigureGrid()
        {
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.MultiSelect = false;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        private void ExportReport()
        {
            if (!_reportGenerated || dgvReport.Rows.Count == 0)
            {
                MessageBox.Show(Resources.ReportForm_ExportBeforeGenerate,
                    Resources.ReportForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV (*.csv)|*.csv";
                dialog.DefaultExt = "csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                StringBuilder content = new StringBuilder();
                List<string> headers = new List<string>();

                foreach (DataGridViewColumn column in dgvReport.Columns)
                {
                    if (column.Visible)
                    {
                        headers.Add(column.HeaderText);
                    }
                }

                content.AppendLine(string.Join(";", headers));

                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    List<string> values = new List<string>();

                    foreach (DataGridViewColumn column in dgvReport.Columns)
                    {
                        if (column.Visible)
                        {
                            string cellValue = Convert.ToString(row.Cells[column.Name].Value) ?? string.Empty;
                            values.Add(cellValue.Replace('.', ','));
                        }
                    }

                    content.AppendLine(string.Join(";", values));
                }

                File.WriteAllText(dialog.FileName, content.ToString(), Encoding.UTF8);

                MessageBox.Show(Resources.ReportForm_Exported, this.Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportReport();
        }

        private void tabReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReportChartHelper.Refresh(tableCharts);
        }
        #endregion
    }
}
