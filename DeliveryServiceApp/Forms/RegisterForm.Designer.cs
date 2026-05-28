namespace DeliveryServiceApp.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblLogin = new Label();
            txtLogin = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirm = new Label();
            txtConfirmPassword = new TextBox();
            btnCreate = new Button();
            btnCancel = new Button();
            tlpMain.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpMain.Controls.Add(lblFullName, 0, 0);
            tlpMain.Controls.Add(txtFullName, 1, 0);
            tlpMain.Controls.Add(lblLogin, 0, 1);
            tlpMain.Controls.Add(txtLogin, 1, 1);
            tlpMain.Controls.Add(lblPassword, 0, 2);
            tlpMain.Controls.Add(txtPassword, 1, 2);
            tlpMain.Controls.Add(lblConfirm, 0, 3);
            tlpMain.Controls.Add(txtConfirmPassword, 1, 3);
            tlpMain.Dock = DockStyle.Top;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(10);
            tlpMain.RowCount = 4;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpMain.Size = new Size(400, 180);
            tlpMain.TabIndex = 0;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Dock = DockStyle.Fill;
            lblFullName.Location = new Point(13, 10);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(127, 40);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "ФИО:";
            lblFullName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtFullName
            // 
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Location = new Point(146, 13);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(241, 23);
            txtFullName.TabIndex = 1;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Dock = DockStyle.Fill;
            lblLogin.Location = new Point(13, 50);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(127, 40);
            lblLogin.TabIndex = 2;
            lblLogin.Text = "Логин (мин. 4):";
            lblLogin.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtLogin
            // 
            txtLogin.Dock = DockStyle.Fill;
            txtLogin.Location = new Point(146, 53);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(241, 23);
            txtLogin.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Dock = DockStyle.Fill;
            lblPassword.Location = new Point(13, 90);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(127, 40);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Пароль (мин. 6):";
            lblPassword.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPassword
            // 
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Location = new Point(146, 93);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(241, 23);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Dock = DockStyle.Fill;
            lblConfirm.Location = new Point(13, 130);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(127, 40);
            lblConfirm.TabIndex = 6;
            lblConfirm.Text = "Подтверждение:";
            lblConfirm.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Dock = DockStyle.Fill;
            txtConfirmPassword.Location = new Point(146, 133);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(241, 23);
            txtConfirmPassword.TabIndex = 7;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.ForestGreen;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(120, 220);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(110, 35);
            btnCreate.TabIndex = 1;
            btnCreate.Text = "Зарегистрировать";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += BtnCreate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(250, 220);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 35);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Отмена";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 280);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(tlpMain);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Регистрация";
            tlpMain.ResumeLayout(false);
            tlpMain.PerformLayout();
            ResumeLayout(false);
        }
    }
}