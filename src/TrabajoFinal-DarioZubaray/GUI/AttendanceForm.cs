using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

using BE.Entities;
using BE.Properties;
using BLL.Helpers;
using BLL.Interfaces;

namespace TrabajoFinal_DarioZubaray
{
    public partial class AttendanceForm : Form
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
        private List<CourseBE> _teacherCourses;
        #endregion

        #region Constructores
        public AttendanceForm(UserBE user)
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
            this.Text = Resources.AttendanceForm_Title;
            lblCoursesTitle.Text = Resources.AttendanceForm_CoursesTitle;
            lblCourseSearch.Text = Resources.AttendanceForm_CourseSearchLabel;
            btnCourseSearch.Text = Resources.AttendanceForm_SearchButton;
            lblDate.Text = Resources.AttendanceForm_DateLabel;
            btnSearch.Text = Resources.AttendanceForm_LoadStudentsButton;
            btnSave.Text = Resources.AttendanceForm_SaveButton;
            UpdateCourseInfoLabels();
        }

        private void LoadCourses()
        {
            _teacherCourses = _courseBLL.FindByTeacherId(_currentUser.Id);
            BindCourses(_teacherCourses);

            if (_teacherCourses.Count == 0)
            {
                btnSearch.Enabled = false;
                btnSave.Enabled = false;
                MessageBox.Show(Resources.AttendanceForm_NoCourses,
                    Resources.AttendanceForm_ValidationTitle,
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
            return _teacherCourses.FirstOrDefault(c => c.Id == courseId);
        }

        private int GetSelectedCourseId()
        {
            CourseBE course = GetSelectedCourse();
            return course == null ? 0 : course.Id;
        }

        private void UpdateCourseInfoLabels()
        {
            CourseBE course = GetSelectedCourse();
            if (course == null)
            {
                lblPeriod.Text = "";
                lblClassroom.Text = "";
                lblSchedule.Text = "";
                return;
            }

            lblPeriod.Text = Resources.AttendanceForm_PeriodPrefix
                + course.StartDate.ToString("dd/MM/yyyy")
                + " – "
                + course.EndDate.ToString("dd/MM/yyyy");

            lblClassroom.Text = string.IsNullOrWhiteSpace(course.ClassroomName)
                ? ""
                : Resources.AttendanceForm_ClassroomPrefix + course.ClassroomName;

            lblSchedule.Text = BuildScheduleText(course);
        }

        private static string BuildScheduleText(CourseBE course)
        {
            if (!course.DayOfWeek.HasValue)
            {
                return "";
            }

            int value = course.DayOfWeek.Value;
            DayOfWeek day = value == 7 ? DayOfWeek.Sunday : (DayOfWeek)value;
            string dayName = CultureInfo.CurrentUICulture.DateTimeFormat.GetDayName(day);

            if (course.StartTime.HasValue && course.EndTime.HasValue)
            {
                return Resources.AttendanceForm_SchedulePrefix
                    + dayName
                    + " "
                    + course.StartTime.Value.ToString(@"hh\:mm")
                    + " - "
                    + course.EndTime.Value.ToString(@"hh\:mm");
            }

            return Resources.AttendanceForm_SchedulePrefix + dayName;
        }

        private void ClampDateToCourse()
        {
            CourseBE course = GetSelectedCourse();
            if (course == null)
            {
                return;
            }

            DateTime min = course.StartDate.Date;
            DateTime max = course.EndDate.Date;

            if (min > max)
            {
                return;
            }

            dtpDate.MinDate = new DateTime(1753, 1, 1);
            dtpDate.MaxDate = new DateTime(9998, 12, 31);

            if (dtpDate.Value.Date < min)
            {
                dtpDate.Value = min;
            }
            else if (dtpDate.Value.Date > max)
            {
                dtpDate.Value = max;
            }

            dtpDate.MinDate = min;
            dtpDate.MaxDate = max;
        }

        private bool IsDateWithinCoursePeriod(DateTime date)
        {
            CourseBE course = GetSelectedCourse();
            if (course == null)
            {
                return true;
            }

            if (date.Date < course.StartDate.Date || date.Date > course.EndDate.Date)
            {
                MessageBox.Show(
                    ErrorFormatter.WithCode(
                        Resources.AttendanceForm_DateOutOfRange,
                        ErrorCodesBLL.Business.AttendanceDateOutOfRange),
                    Resources.AttendanceForm_ValidationTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                dtpDate.Focus();
                return false;
            }

            return true;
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
            dgvAttendance.Columns["IsPresent"].ReadOnly = false;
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
        private void dgvCourses_SelectionChanged(object sender, EventArgs e)
        {
            ClampDateToCourse();
            UpdateCourseInfoLabels();
        }

        private void btnCourseSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtCourseSearch.Text.Trim();

            List<CourseBE> courses = string.IsNullOrEmpty(searchText)
                ? _teacherCourses
                : _teacherCourses.Where(c => c.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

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
            int courseId = GetSelectedCourseId();
            if (courseId == 0)
            {
                MessageBox.Show(Resources.AttendanceForm_SelectCourse,
                    Resources.AttendanceForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_attendanceBLL.IsTeacherOfCourse(courseId, _currentUser.Id))
            {
                MessageBox.Show(Resources.AttendanceForm_Unauthorized,
                    Resources.AttendanceForm_ErrorTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadStudents();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int courseId = GetSelectedCourseId();
                if (courseId == 0)
                {
                    MessageBox.Show(Resources.AttendanceForm_SelectCourse,
                        Resources.AttendanceForm_ValidationTitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvAttendance.Rows.Count == 0)
                {
                    MessageBox.Show(Resources.AttendanceForm_NoStudents,
                        Resources.AttendanceForm_ValidationTitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime date = dtpDate.Value.Date;

                if (!IsDateWithinCoursePeriod(date))
                {
                    return;
                }

                if (!_attendanceBLL.IsTeacherOfCourse(courseId, _currentUser.Id))
                {
                    MessageBox.Show(Resources.AttendanceForm_Unauthorized,
                        Resources.AttendanceForm_ErrorTitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                List<AttendanceBE> records = new List<AttendanceBE>();

                foreach (DataGridViewRow row in dgvAttendance.Rows)
                {
                    if (row.Cells["StudentId"].Value == null)
                    {
                        continue;
                    }

                    int studentId = Convert.ToInt32(row.Cells["StudentId"].Value);
                    bool isPresent = Convert.ToBoolean(row.Cells["IsPresent"].Value);

                    records.Add(new AttendanceBE
                    {
                        CourseId = courseId,
                        StudentId = studentId,
                        Date = date,
                        IsPresent = isPresent
                    });
                }

                _attendanceBLL.RegisterAttendanceBulk(courseId, date, records);

                MessageBox.Show(Resources.AttendanceForm_SaveSuccess,
                    Resources.AttendanceForm_Title,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Resources.AttendanceForm_SaveError, ex.Message),
                    Resources.AttendanceForm_ErrorTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
