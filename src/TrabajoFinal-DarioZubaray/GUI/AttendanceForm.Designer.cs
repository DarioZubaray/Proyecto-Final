
namespace TrabajoFinal_DarioZubaray
{
    partial class AttendanceForm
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
            this.panelCourses = new System.Windows.Forms.Panel();
            this.dgvCourses = new System.Windows.Forms.DataGridView();
            this.panelSearchCourses = new System.Windows.Forms.Panel();
            this.lblCourseSearch = new System.Windows.Forms.Label();
            this.txtCourseSearch = new System.Windows.Forms.TextBox();
            this.btnCourseSearch = new System.Windows.Forms.Button();
            this.lblCoursesTitle = new System.Windows.Forms.Label();
            this.panelOptions = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblClassroom = new System.Windows.Forms.Label();
            this.lblSchedule = new System.Windows.Forms.Label();
            this.dgvAttendance = new System.Windows.Forms.DataGridView();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelCourses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.panelSearchCourses.SuspendLayout();
            this.panelOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // panelCourses
            //
            this.panelCourses.Controls.Add(this.dgvCourses);
            this.panelCourses.Controls.Add(this.panelSearchCourses);
            this.panelCourses.Controls.Add(this.lblCoursesTitle);
            this.panelCourses.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCourses.Location = new System.Drawing.Point(0, 0);
            this.panelCourses.Name = "panelCourses";
            this.panelCourses.Size = new System.Drawing.Size(850, 190);
            this.panelCourses.TabIndex = 0;
            //
            // lblCoursesTitle
            //
            this.lblCoursesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCoursesTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCoursesTitle.Name = "lblCoursesTitle";
            this.lblCoursesTitle.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblCoursesTitle.Size = new System.Drawing.Size(850, 24);
            this.lblCoursesTitle.TabIndex = 0;
            this.lblCoursesTitle.Text = "Mis cursos";
            this.lblCoursesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelSearchCourses
            //
            this.panelSearchCourses.Controls.Add(this.lblCourseSearch);
            this.panelSearchCourses.Controls.Add(this.txtCourseSearch);
            this.panelSearchCourses.Controls.Add(this.btnCourseSearch);
            this.panelSearchCourses.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearchCourses.Location = new System.Drawing.Point(0, 24);
            this.panelSearchCourses.Name = "panelSearchCourses";
            this.panelSearchCourses.Size = new System.Drawing.Size(850, 34);
            this.panelSearchCourses.TabIndex = 1;
            //
            // lblCourseSearch
            //
            this.lblCourseSearch.AutoSize = true;
            this.lblCourseSearch.Location = new System.Drawing.Point(8, 10);
            this.lblCourseSearch.Name = "lblCourseSearch";
            this.lblCourseSearch.Size = new System.Drawing.Size(80, 13);
            this.lblCourseSearch.TabIndex = 0;
            this.lblCourseSearch.Text = "Buscar curso:";
            //
            // txtCourseSearch
            //
            this.txtCourseSearch.Location = new System.Drawing.Point(110, 7);
            this.txtCourseSearch.Name = "txtCourseSearch";
            this.txtCourseSearch.Size = new System.Drawing.Size(200, 20);
            this.txtCourseSearch.TabIndex = 1;
            this.txtCourseSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCourseSearch_KeyDown);
            //
            // btnCourseSearch
            //
            this.btnCourseSearch.Location = new System.Drawing.Point(316, 6);
            this.btnCourseSearch.Name = "btnCourseSearch";
            this.btnCourseSearch.Size = new System.Drawing.Size(75, 23);
            this.btnCourseSearch.TabIndex = 2;
            this.btnCourseSearch.Text = "Buscar";
            this.btnCourseSearch.UseVisualStyleBackColor = true;
            this.btnCourseSearch.Click += new System.EventHandler(this.btnCourseSearch_Click);
            //
            // dgvCourses
            //
            this.dgvCourses.AllowUserToAddRows = false;
            this.dgvCourses.AllowUserToDeleteRows = false;
            this.dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCourses.Location = new System.Drawing.Point(0, 58);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.ReadOnly = true;
            this.dgvCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCourses.Size = new System.Drawing.Size(850, 132);
            this.dgvCourses.TabIndex = 2;
            this.dgvCourses.SelectionChanged += new System.EventHandler(this.dgvCourses_SelectionChanged);
            //
            // panelOptions
            //
            this.panelOptions.Controls.Add(this.lblDate);
            this.panelOptions.Controls.Add(this.dtpDate);
            this.panelOptions.Controls.Add(this.btnSearch);
            this.panelOptions.Controls.Add(this.lblPeriod);
            this.panelOptions.Controls.Add(this.lblClassroom);
            this.panelOptions.Controls.Add(this.lblSchedule);
            this.panelOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOptions.Location = new System.Drawing.Point(0, 190);
            this.panelOptions.Name = "panelOptions";
            this.panelOptions.Size = new System.Drawing.Size(850, 56);
            this.panelOptions.TabIndex = 1;
            //
            // lblDate
            //
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 15);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(40, 13);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Fecha:";
            //
            // dtpDate
            //
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(57, 12);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(120, 20);
            this.dtpDate.TabIndex = 1;
            //
            // btnSearch
            //
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.Location = new System.Drawing.Point(718, 11);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 23);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Cargar alumnos";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // lblPeriod
            //
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(12, 41);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(40, 13);
            this.lblPeriod.TabIndex = 3;
            this.lblPeriod.Text = "";
            //
            // lblClassroom
            //
            this.lblClassroom.AutoSize = true;
            this.lblClassroom.Location = new System.Drawing.Point(300, 41);
            this.lblClassroom.Name = "lblClassroom";
            this.lblClassroom.Size = new System.Drawing.Size(40, 13);
            this.lblClassroom.TabIndex = 4;
            this.lblClassroom.Text = "";
            //
            // lblSchedule
            //
            this.lblSchedule.AutoSize = true;
            this.lblSchedule.Location = new System.Drawing.Point(560, 41);
            this.lblSchedule.Name = "lblSchedule";
            this.lblSchedule.Size = new System.Drawing.Size(40, 13);
            this.lblSchedule.TabIndex = 5;
            this.lblSchedule.Text = "";
            //
            // dgvAttendance
            //
            this.dgvAttendance.AllowUserToAddRows = false;
            this.dgvAttendance.AllowUserToDeleteRows = false;
            this.dgvAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAttendance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAttendance.Location = new System.Drawing.Point(0, 246);
            this.dgvAttendance.Name = "dgvAttendance";
            this.dgvAttendance.Size = new System.Drawing.Size(850, 304);
            this.dgvAttendance.TabIndex = 2;
            //
            // panelBottom
            //
            this.panelBottom.Controls.Add(this.btnSave);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 550);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(850, 50);
            this.panelBottom.TabIndex = 3;
            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(730, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Guardar Asistencia";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // AttendanceForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 600);
            this.Controls.Add(this.dgvAttendance);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelOptions);
            this.Controls.Add(this.panelCourses);
            this.Name = "AttendanceForm";
            this.Text = "Registrar Asistencia";
            this.panelCourses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            this.panelSearchCourses.ResumeLayout(false);
            this.panelSearchCourses.PerformLayout();
            this.panelOptions.ResumeLayout(false);
            this.panelOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelCourses;
        private System.Windows.Forms.Label lblCoursesTitle;
        private System.Windows.Forms.Panel panelSearchCourses;
        private System.Windows.Forms.Label lblCourseSearch;
        private System.Windows.Forms.TextBox txtCourseSearch;
        private System.Windows.Forms.Button btnCourseSearch;
        private System.Windows.Forms.DataGridView dgvCourses;
        private System.Windows.Forms.Panel panelOptions;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblClassroom;
        private System.Windows.Forms.Label lblSchedule;
        private System.Windows.Forms.DataGridView dgvAttendance;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnSave;
    }
}
