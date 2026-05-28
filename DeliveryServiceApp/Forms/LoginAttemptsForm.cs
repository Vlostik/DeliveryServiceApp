using System;
using System.Windows.Forms;
using DeliveryServiceApp.Data;

namespace DeliveryServiceApp.Forms
{
    public partial class LoginAttemptsForm : Form
    {
        private UserRepository _repo;

        public LoginAttemptsForm()
        {
            InitializeComponent();
            _repo = new UserRepository();
            LoadAttempts();

            btnRefresh.Click += (s, e) => LoadAttempts();
        }

        private void LoadAttempts()
        {
            var list = _repo.GetAllLoginAttempts();
            dgvAttempts.DataSource = null;
            dgvAttempts.DataSource = list;
            if (dgvAttempts.Columns.Contains("Id"))
                dgvAttempts.Columns["Id"].Visible = false;
        }
    }
}