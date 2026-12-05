
namespace TrabajoFinal_DarioZubaray
{
    partial class UserForm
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
            lblUserName = new System.Windows.Forms.Label();
            txtUserName = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            lblIsBlocked = new System.Windows.Forms.Label();
            chkIsBlocked = new System.Windows.Forms.CheckBox();
            lblRole = new System.Windows.Forms.Label();
            cbRole = new System.Windows.Forms.ComboBox();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new System.Drawing.Point(29, 29);
            lblUserName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new System.Drawing.Size(109, 15);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "Nombre de usuario";
            // 
            // txtUserName
            // 
            txtUserName.Location = new System.Drawing.Point(175, 25);
            txtUserName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new System.Drawing.Size(233, 23);
            txtUserName.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(29, 75);
            lblPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(67, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Contraseña";
            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(175, 72);
            txtPassword.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new System.Drawing.Size(233, 23);
            txtPassword.TabIndex = 3;
            // 
            // lblIsBlocked
            // 
            lblIsBlocked.AutoSize = true;
            lblIsBlocked.Location = new System.Drawing.Point(29, 118);
            lblIsBlocked.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblIsBlocked.Name = "lblIsBlocked";
            lblIsBlocked.Size = new System.Drawing.Size(131, 15);
            lblIsBlocked.TabIndex = 6;
            lblIsBlocked.Text = "Bloqueado por intentos";
            // 
            // chkIsBlocked
            // 
            chkIsBlocked.AutoSize = true;
            chkIsBlocked.Location = new System.Drawing.Point(175, 118);
            chkIsBlocked.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            chkIsBlocked.Name = "chkIsBlocked";
            chkIsBlocked.Size = new System.Drawing.Size(15, 14);
            chkIsBlocked.TabIndex = 7;
            chkIsBlocked.UseVisualStyleBackColor = true;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new System.Drawing.Point(29, 164);
            lblRole.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(24, 15);
            lblRole.TabIndex = 8;
            lblRole.Text = "Rol";
            // 
            // cbRole
            // 
            cbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbRole.FormattingEnabled = true;
            cbRole.Location = new System.Drawing.Point(175, 160);
            cbRole.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cbRole.Name = "cbRole";
            cbRole.Size = new System.Drawing.Size(233, 23);
            cbRole.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Location = new System.Drawing.Point(175, 208);
            btnSave.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(105, 35);
            btnSave.TabIndex = 10;
            btnSave.Text = "Guardar";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new System.Drawing.Point(303, 208);
            btnCancel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(105, 35);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(467, 270);
            Controls.Add(lblUserName);
            Controls.Add(txtUserName);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblIsBlocked);
            Controls.Add(chkIsBlocked);
            Controls.Add(lblRole);
            Controls.Add(cbRole);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Usuario";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblIsBlocked;
        private System.Windows.Forms.CheckBox chkIsBlocked;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cbRole;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
