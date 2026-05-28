using System;
using System.Linq;
using System.Windows.Forms;
using DeliveryServiceApp.Data;
using DeliveryServiceApp.Models;

namespace DeliveryServiceApp.Forms
{
    public partial class UsersForm : Form
    {
        private UserRepository _repo;
        private User _selectedUser;

        public UsersForm()
        {
            InitializeComponent();
            _repo = new UserRepository();
            LoadUsers();
            LoadRoles();

            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            btnSave.Click += BtnSave_Click;
            btnRefresh.Click += (s, e) => LoadUsers();
        }

        private void LoadUsers()
        {
            var users = _repo.GetAllUsers();
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = users;
            if (dgvUsers.Columns.Contains("Id"))
                dgvUsers.Columns["Id"].Visible = false;
        }

        private void LoadRoles()
        {
            var roles = _repo.GetAllRoles();
            cboRole.DataSource = roles;
            cboRole.DisplayMember = "Name";
            cboRole.ValueMember = "Id";
        }

        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is User user)
            {
                _selectedUser = user;
                cboRole.SelectedValue = _repo.GetAllRoles().FirstOrDefault(r => r.Name == user.RoleName)?.Id ?? 0;
                chkActive.Checked = user.IsActive;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }
            int newRoleId = (int)cboRole.SelectedValue;
            _repo.UpdateUserRole(_selectedUser.Id, newRoleId);
            _repo.SetUserActive(_selectedUser.Id, chkActive.Checked);
            LoadUsers();
            MessageBox.Show("Изменения сохранены.");
        }
    }
}