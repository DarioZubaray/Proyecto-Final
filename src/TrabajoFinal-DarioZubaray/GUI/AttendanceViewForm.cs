using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

using BE.Entities;
using BE.Properties;
using BLL.Helpers;
using BLL.Interfaces;

namespace TrabajoFinal_DarioZubaray
{
    public partial class AttendanceViewForm : Form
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
        private readonly IAttendanceBLL _attendanceBLL;
        private readonly ICourseBLL _courseBLL;
        private readonly IEnrollmentBLL _enrollmentBLL;
        private List<CourseBE> _courses = new List<CourseBE>();
        #endregion

        #region Constructor
        public AttendanceViewForm(UserBE user)
        {
            InitializeComponent();
            _currentUser = user;
            _attendanceBLL = ServiceLocatorBLL.CreateAttendanceBLL();
            _courseBLL = ServiceLocatorBLL.CreateCourseBLL();
            _enrollmentBLL = ServiceLocatorBLL.CreateEnrollmentBLL();
            ApplyResources();
            ThemeHelper.ApplyTheme(this, _currentUser.Theme ?? ThemeHelper.DefaultTheme);
            LoadCourses();
        }
        #endregion

        #region Métodos
        private void ApplyResources()
        {
            this.Text = Resources.AttendanceViewForm_Title;
            lblCoursesTitle.Text = Resources.AttendanceViewForm_CoursesTitle;
            lblCourseSearch.Text = Resources.AttendanceViewForm_CourseSearchLabel;
            btnCourseSearch.Text = Resources.AttendanceForm_SearchButton;
            lblDate.Text = Resources.AttendanceForm_DateLabel;
            btnSearch.Text = Resources.AttendanceForm_LoadStudentsButton;
        }

        private void LoadCourses()
        {
            _courses = _courseBLL.FindAll().Where(c => c.IsActive).ToList();
            BindCourses(_courses);

            if (_courses.Count == 0)
            {
                btnSearch.Enabled = false;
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

        private void LoadStudents()
        {
            int courseId = GetSelectedCourseId();
            if (courseId == 0)
            {
                return;
            }

            DateTime date = dtpDate.Value.Date;

            dgvAttendance.DataSource = null;
            dgvAttendance.Columns.Clear();

            List<EnrollmentBE> enrollments = _enrollmentBLL.FindAll()
                .Where(i => i.CourseId == courseId && i.IsActive)
                .ToList();

            if (enrollments.Count == 0)
            {
                MessageBox.Show(Resources.AttendanceForm_NoStudents,
                    Resources.AttendanceForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<AttendanceBE> existingAttendance = _attendanceBLL.FindByCourseIdAndDate(courseId, date);
            Dictionary<int, bool> attendanceMap = existingAttendance.ToDictionary(a => a.StudentId, a => a.IsPresent);

            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("StudentId", typeof(int));
            dt.Columns.Add("Student", typeof(string));
            dt.Columns.Add("IsPresent", typeof(bool));

            foreach (var enrollment in enrollments)
            {
                bool isPresent = attendanceMap.ContainsKey(enrollment.StudentId) && attendanceMap[enrollment.StudentId];
                dt.Rows.Add(enrollment.StudentId, enrollment.StudentName, isPresent);
            }

            dgvAttendance.DataSource = dt;
            ConfigureGrid();
        }

        private void ConfigureGrid()
        {
            if (dgvAttendance.Columns.Count == 0)
            {
                return;
            }

            dgvAttendance.Columns["StudentId"].Visible = false;
            dgvAttendance.Columns["Student"].HeaderText = Resources.AttendanceForm_ColStudent;
            dgvAttendance.Columns["Student"].ReadOnly = true;
            dgvAttendance.Columns["Student"].Width = 400;

            dgvAttendance.Columns["IsPresent"].HeaderText = Resources.AttendanceForm_ColPresent;
            dgvAttendance.Columns["IsPresent"].ReadOnly = true;
            dgvAttendance.Columns["IsPresent"].Width = 100;
            dgvAttendance.Columns["IsPresent"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAttendance.Columns["IsPresent"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendance.MultiSelect = false;
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.AllowUserToDeleteRows = false;
            dgvAttendance.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }
        #endregion

        #region Eventos
        private void btnCourseSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtCourseSearch.Text.Trim();

            List<CourseBE> courses = string.IsNullOrEmpty(searchText)
                ? _courses
                : _courseBLL.FindByName(searchText).Where(c => c.IsActive).ToList();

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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (GetSelectedCourseId() == 0)
            {
                MessageBox.Show(Resources.AttendanceForm_SelectCourse,
                    Resources.AttendanceForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadStudents();
        }
        #endregion
    }
}
