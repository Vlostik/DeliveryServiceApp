namespace DeliveryServiceApp.Forms
{
    partial class EditOrderForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox cboClient;
        private System.Windows.Forms.ComboBox cboCourier;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.DateTimePicker dtpCreated;
        private System.Windows.Forms.CheckBox chkDelivered;
        private System.Windows.Forms.DateTimePicker dtpDelivered;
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
            this.cboClient = new System.Windows.Forms.ComboBox();
            this.cboCourier = new System.Windows.Forms.ComboBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.dtpCreated = new System.Windows.Forms.DateTimePicker();
            this.chkDelivered = new System.Windows.Forms.CheckBox();
            this.dtpDelivered = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

           
            this.cboClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClient.Location = new System.Drawing.Point(120, 17);
            this.cboClient.Size = new System.Drawing.Size(220, 23);
            
            this.cboCourier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCourier.Location = new System.Drawing.Point(120, 52);
            this.cboCourier.Size = new System.Drawing.Size(220, 23);
            
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Location = new System.Drawing.Point(120, 87);
            this.cboStatus.Size = new System.Drawing.Size(220, 23);
            
            this.txtAddress.Location = new System.Drawing.Point(120, 122);
            this.txtAddress.Size = new System.Drawing.Size(220, 60);
            this.txtAddress.Multiline = true;
            
            this.txtAmount.Location = new System.Drawing.Point(120, 192);
            this.txtAmount.Size = new System.Drawing.Size(120, 23);
            
            this.dtpCreated.Location = new System.Drawing.Point(120, 227);
            this.dtpCreated.Size = new System.Drawing.Size(140, 23);
            this.dtpCreated.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            
            this.chkDelivered.AutoSize = true;
            this.chkDelivered.Location = new System.Drawing.Point(20, 262);
            this.chkDelivered.Text = "Установить дату доставки";
            
            this.dtpDelivered.Enabled = false;
            this.dtpDelivered.Location = new System.Drawing.Point(200, 259);
            this.dtpDelivered.Size = new System.Drawing.Size(140, 23);
            this.dtpDelivered.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            
            this.btnSave.Location = new System.Drawing.Point(120, 302);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "Сохранить";
            
            this.btnCancel.Location = new System.Drawing.Point(240, 302);
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.Text = "Отмена";

            
            Label lblClient = new Label() { Text = "Клиент:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            Label lblCourier = new Label() { Text = "Курьер:", Location = new System.Drawing.Point(20, 55), AutoSize = true };
            Label lblStatus = new Label() { Text = "Статус:", Location = new System.Drawing.Point(20, 90), AutoSize = true };
            Label lblAddress = new Label() { Text = "Адрес доставки:", Location = new System.Drawing.Point(20, 125), AutoSize = true };
            Label lblAmount = new Label() { Text = "Сумма (₽):", Location = new System.Drawing.Point(20, 195), AutoSize = true };
            Label lblCreated = new Label() { Text = "Дата создания:", Location = new System.Drawing.Point(20, 230), AutoSize = true };

            this.Controls.Add(lblClient);
            this.Controls.Add(lblCourier);
            this.Controls.Add(lblStatus);
            this.Controls.Add(lblAddress);
            this.Controls.Add(lblAmount);
            this.Controls.Add(lblCreated);
            this.Controls.Add(this.cboClient);
            this.Controls.Add(this.cboCourier);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.dtpCreated);
            this.Controls.Add(this.chkDelivered);
            this.Controls.Add(this.dtpDelivered);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ClientSize = new System.Drawing.Size(380, 360);
            this.Text = "Редактирование заказа";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}