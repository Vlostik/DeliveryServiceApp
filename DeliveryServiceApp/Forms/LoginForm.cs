using System;
using System.Windows.Forms;
using DeliveryServiceApp.Data;
using DeliveryServiceApp.Services;

namespace DeliveryServiceApp.Forms
{
    public partial class LoginForm : Form
    {
        private CaptchaService _captcha;
        private AuthService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _captcha = new CaptchaService();
            _authService = new AuthService(new UserRepository());
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            lblCaptcha.Text = _captcha.Generate();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_captcha.Validate(txtCaptcha.Text))
                {
                    lblCaptcha.Text = _captcha.Generate();
                    txtCaptcha.Clear();
                    MessageBox.Show("CAPTCHA введена неверно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = _authService.Login(txtLogin.Text.Trim(), txtPassword.Text);
                var mainForm = new MainForm(user);
                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                lblCaptcha.Text = _captcha.Generate();
                txtCaptcha.Clear();
                MessageBox.Show(ex.Message, "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var regForm = new RegisterForm();
            regForm.ShowDialog();
        }
    }
}