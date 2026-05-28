namespace DeliveryServiceApp.Forms
{
    partial class LoginAttemptsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAttempts;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblHeader;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvAttempts = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)this.dgvAttempts).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(12, 9);
            this.lblHeader.Size = new System.Drawing.Size(220, 21);
            this.lblHeader.Text = "История попыток входа";

            this.dgvAttempts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAttempts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAttempts.Location = new System.Drawing.Point(12, 40);
            this.dgvAttempts.Size = new System.Drawing.Size(660, 350);
            this.dgvAttempts.ReadOnly = true;

            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(680, 12);
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.Text = "Обновить";

            this.ClientSize = new System.Drawing.Size(800, 400);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvAttempts);
            this.Controls.Add(this.lblHeader);
            this.Text = "Журнал входов";
            ((System.ComponentModel.ISupportInitialize)this.dgvAttempts).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}