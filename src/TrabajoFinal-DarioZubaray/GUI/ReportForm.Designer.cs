
namespace TrabajoFinal_DarioZubaray
{
    partial class ReportForm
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblType = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.tabReports = new System.Windows.Forms.TabControl();
            this.tabData = new System.Windows.Forms.TabPage();
            this.tabCharts = new System.Windows.Forms.TabPage();
            this.tableCharts = new System.Windows.Forms.TableLayoutPanel();
            this.lblChartsNoData = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnExport = new System.Windows.Forms.Button();
            this.panelCourses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.panelSearchCourses.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.tabReports.SuspendLayout();
            this.tabData.SuspendLayout();
            this.tabCharts.SuspendLayout();
            this.tableCharts.SuspendLayout();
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
            this.lblCoursesTitle.Text = "Cursos";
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
            //
            // panelTop
            //
            this.panelTop.Controls.Add(this.lblType);
            this.panelTop.Controls.Add(this.cboType);
            this.panelTop.Controls.Add(this.btnGenerate);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 190);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(850, 46);
            this.panelTop.TabIndex = 1;
            //
            // lblType
            //
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(12, 15);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(80, 13);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Tipo de informe:";
            //
            // cboType
            //
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Location = new System.Drawing.Point(100, 12);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(180, 21);
            this.cboType.TabIndex = 1;
            //
            // btnGenerate
            //
            this.btnGenerate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerate.Location = new System.Drawing.Point(728, 11);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(110, 23);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Generar";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // dgvReport
            //
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(0, 0);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(842, 288);
            this.dgvReport.TabIndex = 2;
            //
            // tabReports
            //
            this.tabReports.Controls.Add(this.tabData);
            this.tabReports.Controls.Add(this.tabCharts);
            this.tabReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReports.Location = new System.Drawing.Point(0, 236);
            this.tabReports.Name = "tabReports";
            this.tabReports.SelectedIndex = 0;
            this.tabReports.Size = new System.Drawing.Size(850, 314);
            this.tabReports.TabIndex = 2;
            this.tabReports.SelectedIndexChanged += new System.EventHandler(this.tabReports_SelectedIndexChanged);
            //
            // tabData
            //
            this.tabData.Controls.Add(this.dgvReport);
            this.tabData.Location = new System.Drawing.Point(4, 22);
            this.tabData.Name = "tabData";
            this.tabData.Padding = new System.Windows.Forms.Padding(3);
            this.tabData.Size = new System.Drawing.Size(842, 288);
            this.tabData.TabIndex = 0;
            this.tabData.Text = "Datos";
            //
            // tabCharts
            //
            this.tabCharts.Controls.Add(this.tableCharts);
            this.tabCharts.Controls.Add(this.lblChartsNoData);
            this.tabCharts.Location = new System.Drawing.Point(4, 22);
            this.tabCharts.Name = "tabCharts";
            this.tabCharts.Padding = new System.Windows.Forms.Padding(3);
            this.tabCharts.Size = new System.Drawing.Size(842, 288);
            this.tabCharts.TabIndex = 1;
            this.tabCharts.Text = "Gráficos";
            //
            // tableCharts
            //
            this.tableCharts.ColumnCount = 2;
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableCharts.Location = new System.Drawing.Point(3, 3);
            this.tableCharts.Name = "tableCharts";
            this.tableCharts.RowCount = 2;
            this.tableCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tableCharts.Size = new System.Drawing.Size(836, 282);
            this.tableCharts.TabIndex = 0;
            //
            // lblChartsNoData
            //
            this.lblChartsNoData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChartsNoData.Location = new System.Drawing.Point(3, 3);
            this.lblChartsNoData.Name = "lblChartsNoData";
            this.lblChartsNoData.Size = new System.Drawing.Size(836, 282);
            this.lblChartsNoData.TabIndex = 1;
            this.lblChartsNoData.Text = "Sin gráficos disponibles";
            this.lblChartsNoData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblChartsNoData.Visible = false;
            //
            // panelBottom
            //
            this.panelBottom.Controls.Add(this.btnExport);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 550);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(850, 50);
            this.panelBottom.TabIndex = 3;
            //
            // btnExport
            //
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Location = new System.Drawing.Point(730, 12);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(110, 23);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Exportar";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // ReportForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 600);
            this.Controls.Add(this.tabReports);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelCourses);
            this.Name = "ReportForm";
            this.Text = "Informes Personalizados";
            this.panelCourses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            this.panelSearchCourses.ResumeLayout(false);
            this.panelSearchCourses.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.tabReports.ResumeLayout(false);
            this.tabData.ResumeLayout(false);
            this.tabCharts.ResumeLayout(false);
            this.tableCharts.ResumeLayout(false);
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
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.TabControl tabReports;
        private System.Windows.Forms.TabPage tabData;
        private System.Windows.Forms.TabPage tabCharts;
        private System.Windows.Forms.TableLayoutPanel tableCharts;
        private System.Windows.Forms.Label lblChartsNoData;
    }
}
