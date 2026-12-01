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
    public partial class UserManagementForm : Form
    {
        #region Propiedades
        private readonly UserBE _currentUser;
        private readonly IUserBLL _userBLL;
        #endregion

        #region Constructores
        public UserManagementForm(UserBE user)
        {
            InitializeComponent();
            _currentUser = user;
            _userBLL = ServiceLocatorBLL.CreateUserBLL();
            ApplyResources();
            LoadUsers();
            ThemeHelper.ApplyTheme(this, _currentUser.Theme ?? ThemeHelper.DefaultTheme);
        }
        #endregion

        #region Métodos
        private void ApplyResources()
        {
            this.Text = Resources.UserManagement_Title;
            btnNew.Text = Resources.UserManagement_New;
            btnEdit.Text = Resources.UserManagement_Edit;
            btnDelete.Text = Resources.UserManagement_Delete;
            btnSearch.Text = Resources.UserManagement_Search;
            lblSearch.Text = Resources.UserManagement_SearchLabel;
            chkShowInactive.Text = Resources.UserManagement_ShowInactive;
        }

        private void LoadUsers()
        {
            string searchText = txtSearch.Text.Trim();
            List<UserBE> users = string.IsNullOrEmpty(searchText)
                ? _userBLL.FindAll()
                : _userBLL.FindByUserName(searchText);

            if (!chkShowInactive.Checked)
            {
                users = users.Where(u => u.IsActive).ToList();
            }

            dgvUsers.DataSource = null;
            dgvUsers.DataSource = users;
            ConfigureGrid();
        }

        private void ConfigureGrid()
        {
            if (dgvUsers.Columns.Count == 0)
            {
                return;
            }

            dgvUsers.Columns["Id"].HeaderText = "ID";
            dgvUsers.Columns["UserName"].HeaderText = Resources.UserForm_UserNameLabel;
            dgvUsers.Columns["Status"].HeaderText = Resources.UserManagement_StatusColumn;
            dgvUsers.Columns["RoleId"].HeaderText = Resources.UserForm_RoleLabel;
            dgvUsers.Columns["LastUpdate"].HeaderText = "Última Actualización";

            dgvUsers.Columns["PasswordHash"].Visible = false;
            dgvUsers.Columns["IsActive"].Visible = false;
            dgvUsers.Columns["IsBlocked"].Visible = false;
            dgvUsers.Columns["RetriesCount"].Visible = false;
            dgvUsers.Columns["CreatedAt"].Visible = false;
            dgvUsers.Columns["Language"].Visible = false;
            dgvUsers.Columns["Theme"].Visible = false;

            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
        }

        private UserBE GetSelectedUser()
        {
            if (dgvUsers.CurrentRow == null)
            {
                return null;
            }

            return dgvUsers.CurrentRow.DataBoundItem as UserBE;
        }
        #endregion

        #region Eventos
        private void btnNew_Click(object sender, EventArgs e)
        {
            string theme = _currentUser.Theme ?? ThemeHelper.DefaultTheme;
            using (var form = new UserForm(theme))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var user = GetSelectedUser();
            if (user == null)
            {
                MessageBox.Show(ErrorFormatter.WithCode(
                    Resources.UserManagement_SelectUser,
                    ErrorCodesBLL.Validation.NoSelection));
                return;
            }

            string theme = _currentUser.Theme ?? ThemeHelper.DefaultTheme;
            using (var form = new UserForm(user, theme))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var user = GetSelectedUser();
            if (user == null)
            {
                MessageBox.Show(ErrorFormatter.WithCode(
                    Resources.UserManagement_SelectUser,
                    ErrorCodesBLL.Validation.NoSelection));
                return;
            }

            if (UserBLL.IsAdminName(user.UserName))
            {
                MessageBox.Show(ErrorFormatter.WithCode(
                    Resources.UserManagement_DeleteDenied,
                    ErrorCodesBLL.Business.AdminProtected));
                return;
            }

            string message = string.Format(Resources.UserManagement_DeleteConfirm, user.UserName);
            DialogResult result = MessageBox.Show(message, Resources.Common_Confirm, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool deleted = _userBLL.Delete(user);
                if (deleted)
                {
                    MessageBox.Show(Resources.UserManagement_DeleteSuccess);
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show(ErrorFormatter.WithCode(
                        Resources.UserManagement_DeleteDenied,
                        ErrorCodesBLL.Business.AdminProtected));
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void chkShowInactive_CheckedChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void dgvUsersRoleCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUsers.Columns[e.ColumnIndex].Name == "RoleId" && e.Value != null)
            {
                if (int.TryParse(e.Value.ToString(), out int roleId))
                {
                    switch (roleId)
                    {
                        case 1:
                            e.Value = "ADMIN";
                            break;
                        case 2:
                            e.Value = "COOR";
                            break;
                        case 3:
                            e.Value = "PROF";
                            break;
                        case 4:
                            e.Value = "DIR";
                            break;
                        default:
                            e.Value = "UNKOWN";
                            break;
                    }
                    e.FormattingApplied = true;
                }
            }
        }
        #endregion
    }
}
