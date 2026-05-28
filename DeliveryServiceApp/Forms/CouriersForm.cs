using System;
using System.Windows.Forms;
using DeliveryServiceApp.Data;
using DeliveryServiceApp.Models;

namespace DeliveryServiceApp.Forms
{
    public partial class CouriersForm : Form
    {
        private CourierRepository _repo;
        private User _currentUser;

        public CouriersForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _repo = new CourierRepository();
            LoadCouriers();
            ApplyPermissions();

            btnSearch.Click += (s, e) => LoadCouriers();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => { txtSearch.Clear(); LoadCouriers(); };
        }

        private void LoadCouriers()
        {
            var list = _repo.GetAll(txtSearch.Text);
            dgvCouriers.DataSource = null;
            dgvCouriers.DataSource = list;
            if (dgvCouriers.Columns.Contains("Id"))
                dgvCouriers.Columns["Id"].Visible = false;
        }

        private void ApplyPermissions()
        {
            bool canEdit = _currentUser.RoleName == "admin" || _currentUser.RoleName == "operator";
            btnAdd.Enabled = canEdit;
            btnEdit.Enabled = canEdit;
            btnDelete.Enabled = canEdit;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var editForm = new EditCourierForm();
            if (editForm.ShowDialog() == DialogResult.OK)
                LoadCouriers();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCouriers.CurrentRow?.DataBoundItem is Courier courier)
            {
                var editForm = new EditCourierForm(courier);
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadCouriers();
            }
            else
                MessageBox.Show("Выберите курьера.");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCouriers.CurrentRow?.DataBoundItem is Courier courier)
            {
                var orderRepo = new OrderRepository();
                var orders = orderRepo.GetAll();
                bool hasOrders = orders.Any(o => o.CourierId == courier.Id);
                if (hasOrders)
                {
                    MessageBox.Show("Невозможно удалить курьера, так как у него есть заказы. Сначала удалите заказы курьера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить курьера '{courier.FullName}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _repo.Delete(courier.Id);
                    LoadCouriers();
                }
            }
            else
                MessageBox.Show("Выберите курьера.");
        }
    }
}