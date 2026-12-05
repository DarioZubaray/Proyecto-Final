using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

using BE.Entities;
using BE.Properties;
using BLL.Helpers;
using BLL.Interfaces;
using BLL.Services;

namespace TrabajoFinal_DarioZubaray
{
    public partial class UserForm : Form
    {
        #region Propiedades
        private readonly IUserBLL _userBLL;
        private readonly IRoleBLL _roleBLL;
        private readonly UserBE _user;
        private readonly bool _isNewUser;
        #endregion

        #region Constructor
        public UserForm(string theme)
        {
            InitializeComponent();
            _userBLL = ServiceLocatorBLL.CreateUserBLL();
            _roleBLL = ServiceLocatorBLL.CreateRoleBLL();
            _isNewUser = true;
            _user = new UserBE();
            ApplyResources();
            LoadRoles();
            LoadUserData();
            ThemeHelper.ApplyTheme(this, theme ?? ThemeHelper.DefaultTheme);
        }

        public UserForm(UserBE user, string theme)
        {
            InitializeComponent();
            _userBLL = ServiceLocatorBLL.CreateUserBLL();
            _roleBLL = ServiceLocatorBLL.CreateRoleBLL();
            _isNewUser = false;
            _user = user;
            ApplyResources();
            LoadRoles();
            LoadUserData();
            ThemeHelper.ApplyTheme(this, theme ?? ThemeHelper.DefaultTheme);
        }
        #endregion

        #region Métodos
        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                MessageBox.Show(ErrorFormatter.WithCode(
                    Resources.UserForm_UserNameRequired,
                    ErrorCodesBLL.Validation.UsernameRequired));
                txtUserName.Focus();
                return false;
            }

            if (!_isNewUser
                && UserBLL.IsAdminName(_user.UserName)
                && !UserBLL.IsAdminName(txtUserName.Text.Trim()))
            {
                MessageBox.Show(ErrorFormatter.WithCode(
                    Resources.UserForm_UserNameAdminLocked,
                    ErrorCodesBLL.Validation.AdminUsernameLocked));
                txtUserName.Focus();
                return false;
            }

            if (_isNewUser && string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show(ErrorFormatter.WithCode(
                    Resources.UserForm_PasswordRequired,
                    ErrorCodesBLL.Validation.PasswordRequired));
                txtPassword.Focus();
                return false;
            }

            if (!_isNewUser && !_user.UserName.Equals(txtUserName.Text.Trim()) && _userBLL.IsUsernameTaken(txtUserName.Text.Trim()))
            {
                MessageBox.Show(ErrorFormatter.WithCode(
                    Resources.UserForm_UserNameTaken,
                    ErrorCodesBLL.Validation.UsernameTaken));
                txtUserName.Focus();
                return false;
            }

            if (_isNewUser && _userBLL.IsUsernameTaken(txtUserName.Text.Trim()))
            {
                MessageBox.Show(ErrorFormatter.WithCode(
                    Resources.UserForm_UserNameTaken,
                    ErrorCodesBLL.Validation.UsernameTaken));
                txtUserName.Focus();
                return false;
            }

            return true;
        }

        private void MapUserFromUI()
        {
            _user.UserName = txtUserName.Text.Trim();
            _user.IsBlocked = chkIsBlocked.Checked;
            _user.RoleId = (int)cbRole.SelectedValue;

            if (_isNewUser)
            {
                _user.PasswordHash = EncryptionBLL.HashPassword(txtPassword.Text);
                _user.RetriesCount = 0;
                _user.IsActive = true;
                _user.CreatedAt = DateTime.Now;
                _user.Language = "es";
                _user.Theme = "System";
            }

            _user.LastUpdate = DateTime.Now;
        }

        private bool SaveUser()
        {
            return _userBLL.Save(_user);
        }

        private void ApplyResources()
        {
            this.Text = _isNewUser ? Resources.UserForm_NewTitle : Resources.UserForm_EditTitle;
            lblUserName.Text = Resources.UserForm_UserNameLabel;
            lblPassword.Text = Resources.UserForm_PasswordLabel;
            lblIsBlocked.Text = Resources.UserForm_IsBlockedLabel;
            lblRole.Text = Resources.UserForm_RoleLabel;
            btnSave.Text = Resources.UserForm_Save;
            btnCancel.Text = Resources.UserForm_Cancel;
        }

        private void LoadRoles()
        {
            List<RoleBE> roles = _roleBLL.FindAll();

            cbRole.DataSource = roles.Select(r => new { r.Id, r.Name }).ToList();
            cbRole.DisplayMember = "Name";
            cbRole.ValueMember = "Id";
            cbRole.SelectedIndex = 0;
        }

        private void LoadUserData()
        {
            txtUserName.Text = _user.UserName;
            cbRole.SelectedValue = _user.RoleId;

            if (UserBLL.IsAdminName(_user.UserName))
            {
                txtUserName.ReadOnly = true;
                cbRole.Enabled = false;
                chkIsBlocked.Visible = false;
                lblIsBlocked.Visible = false;
                btnSave.Enabled = false;
            }

            if (_isNewUser)
            {
                txtPassword.Visible = true;
                lblPassword.Visible = true;
                lblIsBlocked.Visible = false;
                chkIsBlocked.Visible = false;
                cbRole.SelectedIndex = 0;
            }
            else
            {
                txtPassword.Visible = false;
                lblPassword.Visible = false;
                chkIsBlocked.Checked = _user.IsBlocked;
            }
        }
        #endregion

        #region Eventos
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            MapUserFromUI();

            if (SaveUser())
            {
                MessageBox.Show(Resources.UserForm_UserSaved);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        #endregion
    }
}
