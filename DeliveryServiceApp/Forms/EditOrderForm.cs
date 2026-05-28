using System;
using System.Linq;
using System.Windows.Forms;
using DeliveryServiceApp.Models;
using DeliveryServiceApp.Data;

namespace DeliveryServiceApp.Forms
{
    public partial class EditOrderForm : Form
    {
        private Order _order;
        private OrderRepository _orderRepo;
        private ClientRepository _clientRepo;
        private CourierRepository _courierRepo;
        private StatusRepository _statusRepo;

        public EditOrderForm(Order order = null)
        {
            InitializeComponent();
            _orderRepo = new OrderRepository();
            _clientRepo = new ClientRepository();
            _courierRepo = new CourierRepository();
            _statusRepo = new StatusRepository();
            _order = order ?? new Order { CreatedAt = DateTime.Now };
            LoadComboData();
            if (order != null) LoadData();
            this.Text = _order.Id == 0 ? "Создание заказа" : "Редактирование заказа";

            chkDelivered.CheckedChanged += ChkDelivered_CheckedChanged;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
        }

        private void LoadComboData()
        {
            cboClient.DataSource = _clientRepo.GetAll();
            cboClient.DisplayMember = "FullName";
            cboClient.ValueMember = "Id";

            cboCourier.DataSource = _courierRepo.GetAll();
            cboCourier.DisplayMember = "FullName";
            cboCourier.ValueMember = "Id";

            cboStatus.DataSource = _statusRepo.GetAll();
            cboStatus.DisplayMember = "Name";
            cboStatus.ValueMember = "Id";
        }

        private void LoadData()
        {
            cboClient.SelectedValue = _order.ClientId;
            cboCourier.SelectedValue = _order.CourierId;
            cboStatus.SelectedValue = _order.StatusId;
            txtAddress.Text = _order.DeliveryAddress;
            txtAmount.Text = _order.TotalAmount.ToString("F2");
            dtpCreated.Value = _order.CreatedAt;
            if (_order.DeliveredAt.HasValue)
            {
                chkDelivered.Checked = true;
                dtpDelivered.Value = _order.DeliveredAt.Value;
            }
            else
                chkDelivered.Checked = false;
        }

        private void ChkDelivered_CheckedChanged(object sender, EventArgs e)
        {
            dtpDelivered.Enabled = chkDelivered.Checked;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cboClient.SelectedItem == null || cboCourier.SelectedItem == null || cboStatus.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtAddress.Text) || !decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Заполните все поля корректно (сумма > 0).");
                return;
            }
            _order.ClientId = (int)cboClient.SelectedValue;
            _order.CourierId = (int)cboCourier.SelectedValue;
            _order.StatusId = (int)cboStatus.SelectedValue;
            _order.DeliveryAddress = txtAddress.Text.Trim();
            _order.TotalAmount = amount;
            _order.CreatedAt = dtpCreated.Value;
            _order.DeliveredAt = chkDelivered.Checked ? dtpDelivered.Value : (DateTime?)null;

            if (_order.Id == 0)
                _orderRepo.Add(_order);
            else
                _orderRepo.Update(_order);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}