namespace DeliveryServiceApp.Forms
{
    partial class EditClientForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpMain;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();

            this.grpMain.Controls.Add(this.txtFullName);
            this.grpMain.Controls.Add(this.txtPhone);
            this.grpMain.Controls.Add(this.txtEmail);
            this.grpMain.Controls.Add(this.txtAddress);
            this.grpMain.Location = new System.Drawing.Point(20, 20);
            this.grpMain.Size = new System.Drawing.Size(360, 200);
            this.grpMain.Text = "Информация о клиенте";

            this.txtFullName.Location = new System.Drawing.Point(20, 30);
            this.txtFullName.Size = new System.Drawing.Size(320, 23);
            this.txtFullName.PlaceholderText = "ФИО *";

            this.txtPhone.Location = new System.Drawing.Point(20, 65);
            this.txtPhone.Size = new System.Drawing.Size(320, 23);
            this.txtPhone.PlaceholderText = "Телефон *";

            this.txtEmail.Location = new System.Drawing.Point(20, 100);
            this.txtEmail.Size = new System.Drawing.Size(320, 23);
            this.txtEmail.PlaceholderText = "Email (необязательно)";

            this.txtAddress.Location = new System.Drawing.Point(20, 135);
            this.txtAddress.Size = new System.Drawing.Size(320, 50);
            this.txtAddress.Multiline = true;
            this.txtAddress.PlaceholderText = "Адрес *";

            this.flowButtons.Controls.Add(this.btnSave);
            this.flowButtons.Controls.Add(this.btnCancel);
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowButtons.Location = new System.Drawing.Point(20, 235);
            this.flowButtons.Size = new System.Drawing.Size(360, 40);
            this.flowButtons.TabIndex = 1;

            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "Сохранить";
            this.btnSave.BackColor = System.Drawing.Color.LightBlue;

          
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.Text = "Отмена";

            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.grpMain);
            this.Text = "Клиент";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}