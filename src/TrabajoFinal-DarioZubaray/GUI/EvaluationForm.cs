using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

using BE.Entities;
using BE.Properties;
using BLL.Helpers;
using BLL.Interfaces;

namespace TrabajoFinal_DarioZubaray
{
    public partial class EvaluationForm : Form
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
        private readonly IEnrollmentBLL _enrollmentBLL;
        private readonly IEvaluationBLL _evaluationBLL;
        private List<CourseBE> _teacherCourses;
        #endregion

        #region Constructor
        public EvaluationForm(UserBE user)
        {
            InitializeComponent();
            _currentUser = user;
            _courseBLL = ServiceLocatorBLL.CreateCourseBLL();
            _enrollmentBLL = ServiceLocatorBLL.CreateEnrollmentBLL();
            _evaluationBLL = ServiceLocatorBLL.CreateEvaluationBLL();
            ApplyResources();
            LoadCourses();
            ThemeHelper.ApplyTheme(this, _currentUser.Theme ?? ThemeHelper.DefaultTheme);
        }
        #endregion

        #region Métodos
        private void ApplyResources()
        {
            this.Text = Resources.EvaluationForm_Title;
            lblCoursesTitle.Text = Resources.EvaluationForm_CoursesTitle;
            lblCourseSearch.Text = Resources.EvaluationForm_CourseSearchLabel;
            btnCourseSearch.Text = Resources.EvaluationForm_SearchButton;
            lblName.Text = Resources.EvaluationForm_NameLabel;
            lblDate.Text = Resources.EvaluationForm_DateLabel;
            btnLoadStudents.Text = Resources.EvaluationForm_LoadStudentsButton;
            btnSave.Text = Resources.EvaluationForm_SaveButton;
        }

        private void LoadCourses()
        {
            _teacherCourses = _courseBLL.FindByTeacherId(_currentUser.Id);
            BindCourses(_teacherCourses);

            if (_teacherCourses.Count == 0)
            {
                btnLoadStudents.Enabled = false;
                btnSave.Enabled = false;
                MessageBox.Show(Resources.EvaluationForm_NoCourses,
                    Resources.EvaluationForm_ValidationTitle,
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

        private void LoadStudents()
        {
            int courseId = GetSelectedCourseId();
            if (courseId == 0)
            {
                return;
            }

            dgvGrades.DataSource = null;
            dgvGrades.Columns.Clear();

            List<EnrollmentBE> enrollments = _enrollmentBLL.FindAll()
                .Where(i => i.CourseId == courseId && i.IsActive)
                .ToList();

            if (enrollments.Count == 0)
            {
                MessageBox.Show(Resources.EvaluationForm_NoStudents,
                    Resources.EvaluationForm_ValidationTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("StudentId", typeof(int));
            dt.Columns.Add("Student", typeof(string));
            dt.Columns.Add("Grade", typeof(string));

            foreach (EnrollmentBE enrollment in enrollments)
            {
                dt.Rows.Add(enrollment.StudentId, enrollment.StudentName, string.Empty);
            }

            dgvGrades.DataSource = dt;
            ConfigureGrid();
        }

        private void ConfigureGrid()
        {
            if (dgvGrades.Columns.Count == 0)
            {
                return;
            }

            dgvGrades.Columns["StudentId"].Visible = false;
            dgvGrades.Columns["Student"].HeaderText = Resources.EvaluationForm_ColStudent;
            dgvGrades.Columns["Student"].ReadOnly = true;
            dgvGrades.Columns["Student"].Width = 400;
            dgvGrades.Columns["Grade"].HeaderText = Resources.EvaluationForm_ColGrade;
            dgvGrades.Columns["Grade"].Width = 120;
        }

        private bool ValidateInputs()
        {
            if (GetSelectedCourseId() == 0)
            {
                MessageBox.Show(
                    Resources.AttendanceForm_SelectCourse,
                    Resources.EvaluationForm_ValidationTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    ErrorFormatter.WithCode(Resources.EvaluationForm_NameRequired, ErrorCodesBLL.Business.EvaluationNameRequired),
                    Resources.EvaluationForm_ValidationTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            CourseBE course = GetSelectedCourse();
            if (course != null &&
                (dtpDate.Value.Date < course.StartDate.Date ||
                 dtpDate.Value.Date > course.EndDate.Date))
            {
                MessageBox.Show(
                    ErrorFormatter.WithCode(Resources.EvaluationForm_DateOutOfRange, ErrorCodesBLL.Business.EvaluationDateOutOfRange),
                    Resources.EvaluationForm_ValidationTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                dtpDate.Focus();
                return false;
            }

            return true;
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

        private List<GradeBE> CollectGrades()
        {
            var grades = new List<GradeBE>();

            foreach (DataGridViewRow row in dgvGrades.Rows)
            {
                string cellValue = Convert.ToString(row.Cells["Grade"].Value);

                if (string.IsNullOrWhiteSpace(cellValue))
                {
                    continue;
                }

                if (!decimal.TryParse(cellValue, out decimal gradeValue) || gradeValue < 0 || gradeValue > 10)
                {
                    MessageBox.Show(
                        ErrorFormatter.WithCode(Resources.EvaluationForm_GradeOutOfRange, ErrorCodesBLL.Business.GradeOutOfRange),
                        Resources.EvaluationForm_ValidationTitle,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    dgvGrades.CurrentCell = row.Cells["Grade"];
                    return null;
                }

                grades.Add(new GradeBE
                {
                    StudentId = (int)row.Cells["StudentId"].Value,
                    Grade = gradeValue
                });
            }

            return grades;
        }

        private void ClearForm()
        {
            txtName.Text = string.Empty;
            dgvGrades.DataSource = null;
            dgvGrades.Columns.Clear();
        }
        #endregion

        #region Eventos
        private void dgvCourses_SelectionChanged(object sender, EventArgs e)
        {
            ClampDateToCourse();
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

        private void btnLoadStudents_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            if (dgvGrades.Rows.Count == 0)
            {
                MessageBox.Show(Resources.EvaluationForm_NoStudents,
                    Resources.EvaluationForm_ValidationTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            List<GradeBE> grades = CollectGrades();
            if (grades == null)
            {
                return;
            }

            var evaluation = new EvaluationBE
            {
                CourseId = GetSelectedCourseId(),
                Name = txtName.Text.Trim(),
                Date = dtpDate.Value.Date,
                CreatedBy = _currentUser.Id
            };

            try
            {
                if (_evaluationBLL.Save(evaluation, grades))
                {
                    MessageBox.Show(Resources.EvaluationForm_Saved, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, Resources.EvaluationForm_ValidationTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Resources.EvaluationForm_ValidationTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
