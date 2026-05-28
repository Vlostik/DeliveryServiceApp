using System;
using System.Windows.Forms;
using DeliveryServiceApp.Models;
using DeliveryServiceApp.Data;

namespace DeliveryServiceApp.Forms
{
    public partial class EditCourierForm : Form
    {
        private Courier _courier;
        private CourierRepository _repo;

        public EditCourierForm(Courier courier = null)
        {
            InitializeComponent();
            _repo = new CourierRepository();
            _courier = courier ?? new Courier();
            if (courier != null) LoadData();
            this.Text = _courier.Id == 0 ? "Добавление курьера" : "Редактирование курьера";

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
        }

        private void LoadData()
        {
            txtFullName.Text = _courier.FullName;
            txtPhone.Text = _courier.Phone;
            txtVehicle.Text = _courier.Vehicle;
            chkAvailable.Checked = _courier.IsAvailable;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Заполните ФИО и телефон.");
                return;
            }
            _courier.FullName = txtFullName.Text.Trim();
            _courier.Phone = txtPhone.Text.Trim();
            _courier.Vehicle = txtVehicle.Text.Trim();
            _courier.IsAvailable = chkAvailable.Checked;

            if (_courier.Id == 0)
                _repo.Add(_courier);
            else
                _repo.Update(_courier);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}