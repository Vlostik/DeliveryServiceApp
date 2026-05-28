using System;
using System.Windows.Forms;
using DeliveryServiceApp.Data;
using DeliveryServiceApp.Models;
using System.Linq;

namespace DeliveryServiceApp.Forms
{
    public partial class ClientsForm : Form
    {
        private ClientRepository _repo;
        private User _currentUser;

        public ClientsForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _repo = new ClientRepository();
            LoadClients();
            ApplyPermissions();

            
            btnSearch.Click += (s, e) => LoadClients();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => { txtSearch.Clear(); LoadClients(); };
        }

        private void LoadClients()
        {
            var list = _repo.GetAll(txtSearch.Text);
            dgvClients.DataSource = null;
            dgvClients.DataSource = list;
            if (dgvClients.Columns.Contains("Id"))
                dgvClients.Columns["Id"].Visible = false;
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
            var editForm = new EditClientForm();
            if (editForm.ShowDialog() == DialogResult.OK)
                LoadClients();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow?.DataBoundItem is Client client)
            {
                var editForm = new EditClientForm(client);
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadClients();
            }
            else
                MessageBox.Show("Выберите клиента для редактирования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow?.DataBoundItem is Client client)
            { 
                var orderRepo = new OrderRepository();
                var orders = orderRepo.GetAll();
                bool hasOrders = orders.Any(o => o.ClientId == client.Id);
                if (hasOrders)
                {
                    MessageBox.Show("Невозможно удалить клиента, так как у него есть заказы. Сначала удалите заказы клиента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить клиента '{client.FullName}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _repo.Delete(client.Id);
                    LoadClients();
                }
            }
            else
                MessageBox.Show("Выберите клиента для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}