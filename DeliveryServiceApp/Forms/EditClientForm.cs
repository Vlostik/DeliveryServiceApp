using System;
using System.Windows.Forms;
using DeliveryServiceApp.Models;
using DeliveryServiceApp.Data;

namespace DeliveryServiceApp.Forms
{
    public partial class EditClientForm : Form
    {
        private Client _client;
        private ClientRepository _repo;

        public EditClientForm(Client client = null)
        {
            InitializeComponent();
            _repo = new ClientRepository();
            _client = client ?? new Client();
            if (client != null) LoadData();
            this.Text = _client.Id == 0 ? "Добавление клиента" : "Редактирование клиента";

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
        }

        private void LoadData()
        {
            txtFullName.Text = _client.FullName;
            txtPhone.Text = _client.Phone;
            txtEmail.Text = _client.Email;
            txtAddress.Text = _client.Address;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Заполните ФИО, телефон и адрес.");
                return;
            }
            _client.FullName = txtFullName.Text.Trim();
            _client.Phone = txtPhone.Text.Trim();
            _client.Email = txtEmail.Text.Trim();
            _client.Address = txtAddress.Text.Trim();

            if (_client.Id == 0)
                _repo.Add(_client);
            else
                _repo.Update(_client);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}