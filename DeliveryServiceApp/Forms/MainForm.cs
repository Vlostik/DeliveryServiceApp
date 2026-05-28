using System;
using System.Windows.Forms;
using DeliveryServiceApp.Models;

namespace DeliveryServiceApp.Forms
{
    public partial class MainForm : Form
    {
        private User _currentUser;

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            ApplyRolePermissions();
            this.Text = $"Сервис доставки - {_currentUser.FullName} ({_currentUser.RoleName})";
            statusLabel.Text = $"Пользователь: {_currentUser.Login}";

            
            clientsButton.Click += (s, e) => new ClientsForm(_currentUser).ShowDialog();
            couriersButton.Click += (s, e) => new CouriersForm(_currentUser).ShowDialog();
            ordersButton.Click += (s, e) => new OrdersForm(_currentUser).ShowDialog();
            usersButton.Click += (s, e) => new UsersForm().ShowDialog();
            attemptsButton.Click += (s, e) => new LoginAttemptsForm().ShowDialog();
            exitButton.Click += (s, e) => Application.Exit();
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = _currentUser.RoleName == "admin";
            bool isOperator = _currentUser.RoleName == "operator";
            bool isUser = _currentUser.RoleName == "user";

            clientsButton.Visible = isAdmin || isOperator;
            couriersButton.Visible = isAdmin || isOperator;
            ordersButton.Visible = isAdmin || isOperator || isUser;
            usersButton.Visible = isAdmin;
            attemptsButton.Visible = isAdmin;
        }
    }
}