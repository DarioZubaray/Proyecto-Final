
namespace TrabajoFinal_DarioZubaray
{
    partial class EnrollmentManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTop = new System.Windows.Forms.Panel();
            tlpSelectors = new System.Windows.Forms.TableLayoutPanel();
            panelStudents = new System.Windows.Forms.Panel();
            dgvStudents = new System.Windows.Forms.DataGridView();
            panelSearchStudents = new System.Windows.Forms.Panel();
            lblStudentSearch = new System.Windows.Forms.Label();
            txtStudentSearch = new System.Windows.Forms.TextBox();
            btnStudentSearch = new System.Windows.Forms.Button();
            lblStudentsTitle = new System.Windows.Forms.Label();
            panelCourses = new System.Windows.Forms.Panel();
            dgvCourses = new System.Windows.Forms.DataGridView();
            panelSearchCourses = new System.Windows.Forms.Panel();
            lblCourseSearch = new System.Windows.Forms.Label();
            txtCourseSearch = new System.Windows.Forms.TextBox();
            btnCourseSearch = new System.Windows.Forms.Button();
            lblCoursesTitle = new System.Windows.Forms.Label();
            panelEnroll = new System.Windows.Forms.Panel();
            lblSelectionHint = new System.Windows.Forms.Label();
            btnEnroll = new System.Windows.Forms.Button();
            dgvEnrollments = new System.Windows.Forms.DataGridView();
            panelSearchEnrollments = new System.Windows.Forms.Panel();
            lblEnrollmentSearch = new System.Windows.Forms.Label();
            txtEnrollmentSearch = new System.Windows.Forms.TextBox();
            btnEnrollmentSearch = new System.Windows.Forms.Button();
            panelTop.SuspendLayout();
            tlpSelectors.SuspendLayout();
            panelStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            panelSearchStudents.SuspendLayout();
            panelCourses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            panelSearchCourses.SuspendLayout();
            panelEnroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).BeginInit();
            panelSearchEnrollments.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(tlpSelectors);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(1167, 305);
            panelTop.TabIndex = 0;
            // 
            // tlpSelectors
            // 
            tlpSelectors.ColumnCount = 2;
            tlpSelectors.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpSelectors.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpSelectors.Controls.Add(panelStudents, 0, 0);
            tlpSelectors.Controls.Add(panelCourses, 1, 0);
            tlpSelectors.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpSelectors.Location = new System.Drawing.Point(0, 0);
            tlpSelectors.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tlpSelectors.Name = "tlpSelectors";
            tlpSelectors.RowCount = 1;
            tlpSelectors.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSelectors.Size = new System.Drawing.Size(1167, 305);
            tlpSelectors.TabIndex = 0;
            // 
            // panelStudents
            // 
            panelStudents.Controls.Add(dgvStudents);
            panelStudents.Controls.Add(panelSearchStudents);
            panelStudents.Controls.Add(lblStudentsTitle);
            panelStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            panelStudents.Location = new System.Drawing.Point(5, 5);
            panelStudents.Margin = new System.Windows.Forms.Padding(5, 5, 2, 5);
            panelStudents.Name = "panelStudents";
            panelStudents.Size = new System.Drawing.Size(576, 295);
            panelStudents.TabIndex = 0;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvStudents.Location = new System.Drawing.Point(0, 67);
            dgvStudents.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new System.Drawing.Size(576, 228);
            dgvStudents.TabIndex = 2;
            // 
            // panelSearchStudents
            // 
            panelSearchStudents.Controls.Add(lblStudentSearch);
            panelSearchStudents.Controls.Add(txtStudentSearch);
            panelSearchStudents.Controls.Add(btnStudentSearch);
            panelSearchStudents.Dock = System.Windows.Forms.DockStyle.Top;
            panelSearchStudents.Location = new System.Drawing.Point(0, 28);
            panelSearchStudents.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panelSearchStudents.Name = "panelSearchStudents";
            panelSearchStudents.Size = new System.Drawing.Size(576, 39);
            panelSearchStudents.TabIndex = 1;
            // 
            // lblStudentSearch
            // 
            lblStudentSearch.AutoSize = true;
            lblStudentSearch.Location = new System.Drawing.Point(9, 12);
            lblStudentSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblStudentSearch.Name = "lblStudentSearch";
            lblStudentSearch.Size = new System.Drawing.Size(89, 15);
            lblStudentSearch.TabIndex = 0;
            lblStudentSearch.Text = "Buscar alumno:";
            // 
            // txtStudentSearch
            // 
            txtStudentSearch.Location = new System.Drawing.Point(128, 8);
            txtStudentSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtStudentSearch.Name = "txtStudentSearch";
            txtStudentSearch.Size = new System.Drawing.Size(233, 23);
            txtStudentSearch.TabIndex = 1;
            txtStudentSearch.KeyDown += txtStudentSearch_KeyDown;
            // 
            // btnStudentSearch
            // 
            btnStudentSearch.Location = new System.Drawing.Point(369, 7);
            btnStudentSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStudentSearch.Name = "btnStudentSearch";
            btnStudentSearch.Size = new System.Drawing.Size(88, 27);
            btnStudentSearch.TabIndex = 2;
            btnStudentSearch.Text = "Buscar";
            btnStudentSearch.UseVisualStyleBackColor = true;
            btnStudentSearch.Click += btnStudentSearch_Click;
            // 
            // lblStudentsTitle
            // 
            lblStudentsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblStudentsTitle.Location = new System.Drawing.Point(0, 0);
            lblStudentsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblStudentsTitle.Name = "lblStudentsTitle";
            lblStudentsTitle.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            lblStudentsTitle.Size = new System.Drawing.Size(576, 28);
            lblStudentsTitle.TabIndex = 0;
            lblStudentsTitle.Text = "Alumnos";
            lblStudentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelCourses
            // 
            panelCourses.Controls.Add(dgvCourses);
            panelCourses.Controls.Add(panelSearchCourses);
            panelCourses.Controls.Add(lblCoursesTitle);
            panelCourses.Dock = System.Windows.Forms.DockStyle.Fill;
            panelCourses.Location = new System.Drawing.Point(585, 5);
            panelCourses.Margin = new System.Windows.Forms.Padding(2, 5, 5, 5);
            panelCourses.Name = "panelCourses";
            panelCourses.Size = new System.Drawing.Size(577, 295);
            panelCourses.TabIndex = 1;
            // 
            // dgvCourses
            // 
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvCourses.Location = new System.Drawing.Point(0, 67);
            dgvCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.ReadOnly = true;
            dgvCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.Size = new System.Drawing.Size(577, 228);
            dgvCourses.TabIndex = 2;
            // 
            // panelSearchCourses
            // 
            panelSearchCourses.Controls.Add(lblCourseSearch);
            panelSearchCourses.Controls.Add(txtCourseSearch);
            panelSearchCourses.Controls.Add(btnCourseSearch);
            panelSearchCourses.Dock = System.Windows.Forms.DockStyle.Top;
            panelSearchCourses.Location = new System.Drawing.Point(0, 28);
            panelSearchCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panelSearchCourses.Name = "panelSearchCourses";
            panelSearchCourses.Size = new System.Drawing.Size(577, 39);
            panelSearchCourses.TabIndex = 1;
            // 
            // lblCourseSearch
            // 
            lblCourseSearch.AutoSize = true;
            lblCourseSearch.Location = new System.Drawing.Point(9, 12);
            lblCourseSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblCourseSearch.Name = "lblCourseSearch";
            lblCourseSearch.Size = new System.Drawing.Size(77, 15);
            lblCourseSearch.TabIndex = 0;
            lblCourseSearch.Text = "Buscar curso:";
            // 
            // txtCourseSearch
            // 
            txtCourseSearch.Location = new System.Drawing.Point(128, 8);
            txtCourseSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtCourseSearch.Name = "txtCourseSearch";
            txtCourseSearch.Size = new System.Drawing.Size(233, 23);
            txtCourseSearch.TabIndex = 1;
            txtCourseSearch.KeyDown += txtCourseSearch_KeyDown;
            // 
            // btnCourseSearch
            // 
            btnCourseSearch.Location = new System.Drawing.Point(369, 7);
            btnCourseSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCourseSearch.Name = "btnCourseSearch";
            btnCourseSearch.Size = new System.Drawing.Size(88, 27);
            btnCourseSearch.TabIndex = 2;
            btnCourseSearch.Text = "Buscar";
            btnCourseSearch.UseVisualStyleBackColor = true;
            btnCourseSearch.Click += btnCourseSearch_Click;
            // 
            // lblCoursesTitle
            // 
            lblCoursesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblCoursesTitle.Location = new System.Drawing.Point(0, 0);
            lblCoursesTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblCoursesTitle.Name = "lblCoursesTitle";
            lblCoursesTitle.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            lblCoursesTitle.Size = new System.Drawing.Size(577, 28);
            lblCoursesTitle.TabIndex = 0;
            lblCoursesTitle.Text = "Cursos";
            lblCoursesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelEnroll
            // 
            panelEnroll.Controls.Add(lblSelectionHint);
            panelEnroll.Controls.Add(btnEnroll);
            panelEnroll.Dock = System.Windows.Forms.DockStyle.Top;
            panelEnroll.Location = new System.Drawing.Point(0, 305);
            panelEnroll.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panelEnroll.Name = "panelEnroll";
            panelEnroll.Size = new System.Drawing.Size(1167, 46);
            panelEnroll.TabIndex = 1;
            // 
            // lblSelectionHint
            // 
            lblSelectionHint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSelectionHint.Location = new System.Drawing.Point(14, 14);
            lblSelectionHint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSelectionHint.Name = "lblSelectionHint";
            lblSelectionHint.Size = new System.Drawing.Size(484, 18);
            lblSelectionHint.TabIndex = 0;
            lblSelectionHint.Text = "Seleccione un alumno y un curso:";
            // 
            // btnEnroll
            // 
            btnEnroll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnEnroll.Location = new System.Drawing.Point(506, 8);
            btnEnroll.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new System.Drawing.Size(152, 27);
            btnEnroll.TabIndex = 1;
            btnEnroll.Text = "Inscribir alumno";
            btnEnroll.UseVisualStyleBackColor = true;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // dgvEnrollments
            // 
            dgvEnrollments.AllowUserToAddRows = false;
            dgvEnrollments.AllowUserToDeleteRows = false;
            dgvEnrollments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEnrollments.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvEnrollments.Location = new System.Drawing.Point(0, 390);
            dgvEnrollments.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvEnrollments.Name = "dgvEnrollments";
            dgvEnrollments.ReadOnly = true;
            dgvEnrollments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollments.Size = new System.Drawing.Size(1167, 325);
            dgvEnrollments.TabIndex = 2;
            // 
            // panelSearchEnrollments
            // 
            panelSearchEnrollments.Controls.Add(lblEnrollmentSearch);
            panelSearchEnrollments.Controls.Add(txtEnrollmentSearch);
            panelSearchEnrollments.Controls.Add(btnEnrollmentSearch);
            panelSearchEnrollments.Dock = System.Windows.Forms.DockStyle.Top;
            panelSearchEnrollments.Location = new System.Drawing.Point(0, 351);
            panelSearchEnrollments.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panelSearchEnrollments.Name = "panelSearchEnrollments";
            panelSearchEnrollments.Size = new System.Drawing.Size(1167, 39);
            panelSearchEnrollments.TabIndex = 3;
            // 
            // lblEnrollmentSearch
            // 
            lblEnrollmentSearch.AutoSize = true;
            lblEnrollmentSearch.Location = new System.Drawing.Point(14, 12);
            lblEnrollmentSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblEnrollmentSearch.Name = "lblEnrollmentSearch";
            lblEnrollmentSearch.Size = new System.Drawing.Size(106, 15);
            lblEnrollmentSearch.TabIndex = 0;
            lblEnrollmentSearch.Text = "Buscar inscripción:";
            // 
            // txtEnrollmentSearch
            // 
            txtEnrollmentSearch.Location = new System.Drawing.Point(163, 8);
            txtEnrollmentSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtEnrollmentSearch.Name = "txtEnrollmentSearch";
            txtEnrollmentSearch.Size = new System.Drawing.Size(279, 23);
            txtEnrollmentSearch.TabIndex = 1;
            txtEnrollmentSearch.KeyDown += txtEnrollmentSearch_KeyDown;
            // 
            // btnEnrollmentSearch
            // 
            btnEnrollmentSearch.Location = new System.Drawing.Point(450, 7);
            btnEnrollmentSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEnrollmentSearch.Name = "btnEnrollmentSearch";
            btnEnrollmentSearch.Size = new System.Drawing.Size(88, 27);
            btnEnrollmentSearch.TabIndex = 2;
            btnEnrollmentSearch.Text = "Buscar";
            btnEnrollmentSearch.UseVisualStyleBackColor = true;
            btnEnrollmentSearch.Click += btnEnrollmentSearch_Click;
            // 
            // EnrollmentManagementForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1167, 715);
            Controls.Add(dgvEnrollments);
            Controls.Add(panelSearchEnrollments);
            Controls.Add(panelEnroll);
            Controls.Add(panelTop);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "EnrollmentManagementForm";
            Text = "Gestión de Inscripciones";
            panelTop.ResumeLayout(false);
            tlpSelectors.ResumeLayout(false);
            panelStudents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            panelSearchStudents.ResumeLayout(false);
            panelSearchStudents.PerformLayout();
            panelCourses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            panelSearchCourses.ResumeLayout(false);
            panelSearchCourses.PerformLayout();
            panelEnroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).EndInit();
            panelSearchEnrollments.ResumeLayout(false);
            panelSearchEnrollments.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TableLayoutPanel tlpSelectors;
        private System.Windows.Forms.Panel panelStudents;
        private System.Windows.Forms.Label lblStudentsTitle;
        private System.Windows.Forms.Panel panelSearchStudents;
        private System.Windows.Forms.Label lblStudentSearch;
        private System.Windows.Forms.TextBox txtStudentSearch;
        private System.Windows.Forms.Button btnStudentSearch;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Panel panelCourses;
        private System.Windows.Forms.Label lblCoursesTitle;
        private System.Windows.Forms.Panel panelSearchCourses;
        private System.Windows.Forms.Label lblCourseSearch;
        private System.Windows.Forms.TextBox txtCourseSearch;
        private System.Windows.Forms.Button btnCourseSearch;
        private System.Windows.Forms.DataGridView dgvCourses;
        private System.Windows.Forms.Panel panelEnroll;
        private System.Windows.Forms.Label lblSelectionHint;
        private System.Windows.Forms.Button btnEnroll;
        private System.Windows.Forms.DataGridView dgvEnrollments;
        private System.Windows.Forms.Panel panelSearchEnrollments;
        private System.Windows.Forms.Label lblEnrollmentSearch;
        private System.Windows.Forms.TextBox txtEnrollmentSearch;
        private System.Windows.Forms.Button btnEnrollmentSearch;
    }
}
