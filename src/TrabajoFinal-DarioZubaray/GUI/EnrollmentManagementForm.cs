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
    public partial class EnrollmentManagementForm : Form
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
        private readonly IEnrollmentBLL _enrollmentBLL;
        private readonly ICourseBLL _courseBLL;
        private readonly IStudentBLL _studentBLL;
        #endregion

        #region Constructores
        public EnrollmentManagementForm(UserBE user)
        {
            InitializeComponent();
            _currentUser = user;
            _enrollmentBLL = ServiceLocatorBLL.CreateEnrollmentBLL();
            _courseBLL = ServiceLocatorBLL.CreateCourseBLL();
            _studentBLL = ServiceLocatorBLL.CreateStudentBLL();
            ApplyResources();
            LoadStudents();
            LoadCourses();
            LoadEnrollments();
            ThemeHelper.ApplyTheme(this, _currentUser.Theme ?? ThemeHelper.DefaultTheme);
        }
        #endregion

        #region Métodos
        private void ApplyResources()
        {
            this.Text = Resources.EnrollmentManagementForm_Title;
            lblStudentsTitle.Text = Resources.EnrollmentManagementForm_StudentsTitle;
            lblCoursesTitle.Text = Resources.EnrollmentManagementForm_CoursesTitle;
            lblSelectionHint.Text = Resources.EnrollmentManagementForm_SelectionHint;
            lblStudentSearch.Text = Resources.EnrollmentManagementForm_StudentSearchLabel;
            lblCourseSearch.Text = Resources.EnrollmentManagementForm_CourseSearchLabel;
            lblEnrollmentSearch.Text = Resources.EnrollmentManagementForm_EnrollmentSearchLabel;
            btnStudentSearch.Text = Resources.EnrollmentManagementForm_SearchButton;
            btnCourseSearch.Text = Resources.EnrollmentManagementForm_SearchButton;
            btnEnrollmentSearch.Text = Resources.EnrollmentManagementForm_SearchButton;
            btnEnroll.Text = Resources.EnrollmentManagementForm_EnrollButton;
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

        private void LoadStudents()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = _studentBLL.FindAllActive();
            ConfigureStudentsGrid();
        }

        private void ConfigureStudentsGrid()
        {
            if (dgvStudents.Columns.Count == 0)
            {
                return;
            }

            dgvStudents.Columns["Document"].HeaderText = Resources.StudentManagementForm_ColDocument;
            dgvStudents.Columns["FullName"].HeaderText = Resources.EnrollmentManagementForm_ColStudent;
            dgvStudents.Columns["Email"].HeaderText = Resources.StudentManagementForm_ColEmail;

            foreach (string columnName in new[] { "Id", "FirstName", "LastName", "Phone", "IsActive", "CreatedAt", "LastUpdate", "FullNameWithDocument" })
            {
                if (dgvStudents.Columns.Contains(columnName))
                {
                    dgvStudents.Columns[columnName].Visible = false;
                }
            }

            dgvStudents.Columns["Document"].DisplayIndex = 0;
            dgvStudents.Columns["FullName"].DisplayIndex = 1;
            dgvStudents.Columns["Email"].DisplayIndex = 2;

            foreach (DataGridViewColumn column in dgvStudents.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.MultiSelect = false;
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
        }

        private void LoadCourses()
        {
            BindCourses(_courseBLL.FindAll());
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
                Classroom = c.ClassroomName ?? Resources.EnrollmentForm_NoAssignment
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
            dgvCourses.Columns["Day"].HeaderText = Resources.EnrollmentManagementForm_ColDay;
            dgvCourses.Columns["StartTime"].HeaderText = Resources.EnrollmentManagementForm_ColStartTime;
            dgvCourses.Columns["EndTime"].HeaderText = Resources.EnrollmentManagementForm_ColEndTime;
            dgvCourses.Columns["Classroom"].HeaderText = Resources.EnrollmentManagementForm_ColClassroom;

            foreach (DataGridViewColumn column in dgvCourses.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.MultiSelect = false;
            dgvCourses.ReadOnly = true;
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
        }

        private void LoadEnrollments()
        {
            BindEnrollments(_enrollmentBLL.FindAll());
        }

        private void BindEnrollments(List<EnrollmentBE> enrollments)
        {
            var inscripcionesGrid = enrollments.Select(i => new
            {
                Alumno = i.StudentName,
                Curso = i.CourseName,
                DiaSemana = GetDayOfWeekName(i.DayOfWeek),
                HoraInicio = i.StartTime.HasValue ? i.StartTime.Value.ToString(@"hh\:mm") : "-",
                HoraFin = i.EndTime.HasValue ? i.EndTime.Value.ToString(@"hh\:mm") : "-",
                Aula = i.ClassroomName ?? Resources.EnrollmentForm_NoAssignment,
                Fecha = i.CreatedAt.ToString("dd/MM/yyyy HH:mm")
            }).ToList();

            dgvEnrollments.DataSource = null;
            dgvEnrollments.DataSource = inscripcionesGrid;
            ConfigureEnrollmentsGrid();
        }

        private void ConfigureEnrollmentsGrid()
        {
            if (dgvEnrollments.Columns.Count == 0)
            {
                return;
            }

            dgvEnrollments.Columns["Alumno"].HeaderText = Resources.EnrollmentManagementForm_ColStudent;
            dgvEnrollments.Columns["Curso"].HeaderText = Resources.EnrollmentManagementForm_ColCourse;
            dgvEnrollments.Columns["DiaSemana"].HeaderText = Resources.EnrollmentManagementForm_ColDay;
            dgvEnrollments.Columns["HoraInicio"].HeaderText = Resources.EnrollmentManagementForm_ColStartTime;
            dgvEnrollments.Columns["HoraFin"].HeaderText = Resources.EnrollmentManagementForm_ColEndTime;
            dgvEnrollments.Columns["Aula"].HeaderText = Resources.EnrollmentManagementForm_ColClassroom;
            dgvEnrollments.Columns["Fecha"].HeaderText = Resources.EnrollmentManagementForm_ColEnrollDate;

            dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollments.MultiSelect = false;
            dgvEnrollments.ReadOnly = true;
            dgvEnrollments.AllowUserToAddRows = false;
            dgvEnrollments.AllowUserToDeleteRows = false;
        }

        private StudentBE GetSelectedStudent()
        {
            if (dgvStudents.CurrentRow == null)
            {
                return null;
            }

            return dgvStudents.CurrentRow.DataBoundItem as StudentBE;
        }

        private int GetSelectedCourseId()
        {
            if (dgvCourses.CurrentRow == null || dgvCourses.CurrentRow.Cells["Id"].Value == null)
            {
                return 0;
            }

            return Convert.ToInt32(dgvCourses.CurrentRow.Cells["Id"].Value);
        }

        private string GetSelectedCourseName()
        {
            if (dgvCourses.CurrentRow == null || dgvCourses.CurrentRow.Cells["Name"].Value == null)
            {
                return string.Empty;
            }

            return Convert.ToString(dgvCourses.CurrentRow.Cells["Name"].Value);
        }
        #endregion

        #region Eventos
        private void btnStudentSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtStudentSearch.Text.Trim();

            List<StudentBE> students = string.IsNullOrEmpty(searchText)
                ? _studentBLL.FindAllActive()
                : _studentBLL.FindByName(searchText).Where(s => s.IsActive).ToList();

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;
            ConfigureStudentsGrid();
        }

        private void txtStudentSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnStudentSearch.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void btnCourseSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtCourseSearch.Text.Trim();

            List<CourseBE> courses = string.IsNullOrEmpty(searchText)
                ? _courseBLL.FindAll()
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

        private void btnEnrollmentSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtEnrollmentSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                LoadEnrollments();
                return;
            }

            var filtered = _enrollmentBLL.FindAll()
                .Where(i => i.StudentName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                         || i.CourseName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            BindEnrollments(filtered);
        }

        private void txtEnrollmentSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnEnrollmentSearch.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            StudentBE student = GetSelectedStudent();
            if (student == null)
            {
                MessageBox.Show(
                    Resources.EnrollmentManagementForm_SelectStudent,
                    Resources.EnrollmentForm_InfoTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int courseId = GetSelectedCourseId();
            if (courseId == 0)
            {
                MessageBox.Show(
                    Resources.AttendanceForm_SelectCourse,
                    Resources.EnrollmentForm_InfoTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string courseName = GetSelectedCourseName();

            DialogResult confirm = MessageBox.Show(
                string.Format(Resources.EnrollmentManagementForm_ConfirmEnrollMessage, student.FullNameWithDocument, courseName),
                Resources.EnrollmentForm_ConfirmEnrollTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _enrollmentBLL.Enroll(courseId, student.Id);

                MessageBox.Show(
                    Resources.EnrollmentForm_EnrollSuccess,
                    Resources.EnrollmentForm_SuccessTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEnrollments();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, Resources.EnrollmentForm_ValidationTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(Resources.EnrollmentForm_EnrollError, ex.Message),
                    Resources.EnrollmentForm_ErrorTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
