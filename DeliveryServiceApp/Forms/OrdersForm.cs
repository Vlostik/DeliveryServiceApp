using System;
using System.Windows.Forms;
using DeliveryServiceApp.Data;
using DeliveryServiceApp.Models;

namespace DeliveryServiceApp.Forms
{
    public partial class OrdersForm : Form
    {
        private OrderRepository _repo;
        private User _currentUser;

        public OrdersForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _repo = new OrderRepository();
            LoadOrders();
            ApplyPermissions();

            btnSearch.Click += (s, e) => LoadOrders();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => { txtSearch.Clear(); LoadOrders(); };
            btnExport.Click += BtnExport_Click;
        }

        private void LoadOrders()
        {
            var list = _repo.GetAll(txtSearch.Text);
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = list;
            if (dgvOrders.Columns.Contains("Id")) dgvOrders.Columns["Id"].Visible = false;
            if (dgvOrders.Columns.Contains("ClientId")) dgvOrders.Columns["ClientId"].Visible = false;
            if (dgvOrders.Columns.Contains("CourierId")) dgvOrders.Columns["CourierId"].Visible = false;
            if (dgvOrders.Columns.Contains("StatusId")) dgvOrders.Columns["StatusId"].Visible = false;
        }

        private void ApplyPermissions()
        {
            bool canEdit = _currentUser.RoleName == "admin" || _currentUser.RoleName == "operator";
            btnAdd.Enabled = canEdit;
            btnEdit.Enabled = canEdit;
            btnDelete.Enabled = canEdit;
            if (_currentUser.RoleName == "user")
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var editForm = new EditOrderForm();
            if (editForm.ShowDialog() == DialogResult.OK)
                LoadOrders();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is Order order)
            {
                var editForm = new EditOrderForm(order);
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadOrders();
            }
            else
                MessageBox.Show("Выберите заказ.");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is Order order)
            {
                if (MessageBox.Show($"Удалить заказ №{order.Id}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _repo.Delete(order.Id);
                    LoadOrders();
                }
            }
            else
                MessageBox.Show("Выберите заказ.");
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportOrdersToCsv(_repo.GetAll());
        }
    }
}