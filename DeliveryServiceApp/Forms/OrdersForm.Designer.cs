namespace DeliveryServiceApp.Forms
{
    partial class OrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.panelRight = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)this.dgvOrders).BeginInit();
            this.panelRight.SuspendLayout();
            this.SuspendLayout();

            
            this.dgvOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.Location = new System.Drawing.Point(12, 50);
            this.dgvOrders.Size = new System.Drawing.Size(550, 350);
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.ReadOnly = true;

            this.txtSearch.Location = new System.Drawing.Point(12, 15);
            this.txtSearch.Size = new System.Drawing.Size(300, 23);
            this.txtSearch.PlaceholderText = "Поиск по клиенту или адресу";
            this.btnSearch.Location = new System.Drawing.Point(320, 14);
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.Text = "Найти";

            
            this.panelRight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelRight.Controls.Add(this.btnAdd);
            this.panelRight.Controls.Add(this.btnEdit);
            this.panelRight.Controls.Add(this.btnDelete);
            this.panelRight.Controls.Add(this.btnRefresh);
            this.panelRight.Controls.Add(this.btnExport);
            this.panelRight.Location = new System.Drawing.Point(580, 12);
            this.panelRight.Size = new System.Drawing.Size(100, 388);
            this.panelRight.TabIndex = 1;

            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAdd.Size = new System.Drawing.Size(100, 40);
            this.btnAdd.Text = "Добавить";
            this.btnEdit.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEdit.Size = new System.Drawing.Size(100, 40);
            this.btnEdit.Text = "Изменить";
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDelete.Size = new System.Drawing.Size(100, 40);
            this.btnDelete.Text = "Удалить";
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRefresh.Size = new System.Drawing.Size(100, 40);
            this.btnRefresh.Text = "Обновить";
            this.btnExport.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExport.Size = new System.Drawing.Size(100, 40);
            this.btnExport.Text = "Экспорт CSV";

            
            this.ClientSize = new System.Drawing.Size(700, 420);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgvOrders);
            this.Text = "Заказы";
            ((System.ComponentModel.ISupportInitialize)this.dgvOrders).EndInit();
            this.panelRight.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}