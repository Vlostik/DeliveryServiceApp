namespace DeliveryServiceApp.Forms
{
    partial class EditCourierForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtVehicle;
        private System.Windows.Forms.CheckBox chkAvailable;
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
            this.tlpFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtVehicle = new System.Windows.Forms.TextBox();
            this.chkAvailable = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tlpFields.SuspendLayout();
            this.SuspendLayout();

            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFields.Controls.Add(this.lblName, 0, 0);
            this.tlpFields.Controls.Add(this.txtFullName, 1, 0);
            this.tlpFields.Controls.Add(this.lblPhone, 0, 1);
            this.tlpFields.Controls.Add(this.txtPhone, 1, 1);
            this.tlpFields.Controls.Add(this.lblVehicle, 0, 2);
            this.tlpFields.Controls.Add(this.txtVehicle, 1, 2);
            this.tlpFields.Controls.Add(this.lblAvailable, 0, 3);
            this.tlpFields.Controls.Add(this.chkAvailable, 1, 3);
            this.tlpFields.Location = new System.Drawing.Point(20, 20);
            this.tlpFields.Name = "tlpFields";
            this.tlpFields.RowCount = 4;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpFields.Size = new System.Drawing.Size(340, 140);
            this.tlpFields.TabIndex = 0;

            this.lblName.Text = "ФИО:";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPhone.Text = "Телефон:";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblVehicle.Text = "Транспорт:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblAvailable.Text = "Доступен:";
            this.lblAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.chkAvailable.AutoSize = true;
            this.chkAvailable.Location = new System.Drawing.Point(103, 108);
            this.chkAvailable.Size = new System.Drawing.Size(15, 14);

            this.btnSave.Location = new System.Drawing.Point(150, 180);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "Сохранить";
            this.btnCancel.Location = new System.Drawing.Point(260, 180);
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.Text = "Отмена";

            this.ClientSize = new System.Drawing.Size(380, 240);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tlpFields);
            this.Text = "Курьер";
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}