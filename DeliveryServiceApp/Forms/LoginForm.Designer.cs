namespace DeliveryServiceApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBoxLogin;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.GroupBox groupBoxCaptcha;
        private System.Windows.Forms.Label lblCaptcha;
        private System.Windows.Forms.TextBox txtCaptcha;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxLogin = new System.Windows.Forms.GroupBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.groupBoxCaptcha = new System.Windows.Forms.GroupBox();
            this.lblCaptcha = new System.Windows.Forms.Label();
            this.txtCaptcha = new System.Windows.Forms.TextBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.groupBoxLogin.SuspendLayout();
            this.groupBoxCaptcha.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();

            
            this.panelTop.BackColor = System.Drawing.Color.SteelBlue;
            this.panelTop.Controls.Add(this.pictureBoxLogo);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Size = new System.Drawing.Size(420, 80);
            this.panelTop.TabIndex = 0;

            this.pictureBoxLogo.BackColor = System.Drawing.Color.White;
            this.pictureBoxLogo.Location = new System.Drawing.Point(20, 15);
            this.pictureBoxLogo.Size = new System.Drawing.Size(50, 50);
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            this.pictureBoxLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(85, 25);
            this.lblTitle.Text = "Сервис доставки";

           
            this.groupBoxLogin.Controls.Add(this.lblLogin);
            this.groupBoxLogin.Controls.Add(this.txtLogin);
            this.groupBoxLogin.Controls.Add(this.lblPassword);
            this.groupBoxLogin.Controls.Add(this.txtPassword);
            this.groupBoxLogin.Location = new System.Drawing.Point(30, 100);
            this.groupBoxLogin.Size = new System.Drawing.Size(360, 120);
            this.groupBoxLogin.Text = "Авторизация";

            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(20, 30);
            this.lblLogin.Text = "Логин:";
            this.txtLogin.Location = new System.Drawing.Point(100, 27);
            this.txtLogin.Size = new System.Drawing.Size(230, 23);
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 65);
            this.lblPassword.Text = "Пароль:";
            this.txtPassword.Location = new System.Drawing.Point(100, 62);
            this.txtPassword.Size = new System.Drawing.Size(230, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            
            this.groupBoxCaptcha.Controls.Add(this.lblCaptcha);
            this.groupBoxCaptcha.Controls.Add(this.txtCaptcha);
            this.groupBoxCaptcha.Location = new System.Drawing.Point(30, 230);
            this.groupBoxCaptcha.Size = new System.Drawing.Size(360, 80);
            this.groupBoxCaptcha.Text = "Проверка";

            this.lblCaptcha.Font = new System.Drawing.Font("Courier New", 20F, System.Drawing.FontStyle.Bold);
            this.lblCaptcha.Location = new System.Drawing.Point(20, 25);
            this.lblCaptcha.Size = new System.Drawing.Size(150, 40);
            this.lblCaptcha.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCaptcha.BackColor = System.Drawing.Color.LightGray;
            this.lblCaptcha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCaptcha.Location = new System.Drawing.Point(190, 30);
            this.txtCaptcha.Size = new System.Drawing.Size(140, 23);
            this.txtCaptcha.PlaceholderText = "Введите код";

            
            this.flowButtons.Controls.Add(this.btnLogin);
            this.flowButtons.Controls.Add(this.btnRegister);
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowButtons.Location = new System.Drawing.Point(30, 330);
            this.flowButtons.Size = new System.Drawing.Size(360, 40);
            this.flowButtons.TabIndex = 3;

            this.btnLogin.Size = new System.Drawing.Size(100, 30);
            this.btnLogin.Text = "Войти";
            this.btnLogin.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Size = new System.Drawing.Size(100, 30);
            this.btnRegister.Text = "Регистрация";

            
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 400);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.groupBoxCaptcha);
            this.Controls.Add(this.groupBoxLogin);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Вход в систему доставки";

            
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.groupBoxLogin.ResumeLayout(false);
            this.groupBoxLogin.PerformLayout();
            this.groupBoxCaptcha.ResumeLayout(false);
            this.groupBoxCaptcha.PerformLayout();
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}