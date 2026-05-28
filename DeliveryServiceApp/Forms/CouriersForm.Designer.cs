namespace DeliveryServiceApp.Forms
{
    partial class CouriersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ToolStrip toolStripMain;
        private System.Windows.Forms.ToolStripButton btnAdd;
        private System.Windows.Forms.ToolStripButton btnEdit;
        private System.Windows.Forms.ToolStripButton btnDelete;
        private System.Windows.Forms.ToolStripButton btnRefresh;
        private System.Windows.Forms.DataGridView dgvCouriers;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.toolStripMain = new System.Windows.Forms.ToolStrip();
            this.btnAdd = new System.Windows.Forms.ToolStripButton();
            this.btnEdit = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnRefresh = new System.Windows.Forms.ToolStripButton();
            this.dgvCouriers = new System.Windows.Forms.DataGridView();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.toolStripMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvCouriers).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

           
            this.toolStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.btnAdd, this.btnEdit, this.btnDelete, this.btnRefresh});
            this.toolStripMain.Location = new System.Drawing.Point(0, 0);
            this.toolStripMain.Size = new System.Drawing.Size(700, 25);
            this.toolStripMain.TabIndex = 0;
            this.btnAdd.Text = "Добавить";
            this.btnEdit.Text = "Изменить";
            this.btnDelete.Text = "Удалить";
            this.btnRefresh.Text = "Обновить";

           
            this.dgvCouriers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCouriers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCouriers.Location = new System.Drawing.Point(12, 35);
            this.dgvCouriers.Size = new System.Drawing.Size(676, 320);
            this.dgvCouriers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCouriers.ReadOnly = true;

            
            this.panelBottom.Controls.Add(this.txtSearch);
            this.panelBottom.Controls.Add(this.btnSearch);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 370);
            this.panelBottom.Size = new System.Drawing.Size(700, 50);
            this.panelBottom.TabIndex = 2;
            this.txtSearch.Location = new System.Drawing.Point(12, 12);
            this.txtSearch.Size = new System.Drawing.Size(300, 23);
            this.txtSearch.PlaceholderText = "Поиск по имени или телефону";
            this.btnSearch.Location = new System.Drawing.Point(320, 11);
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.Text = "Найти";

            
            this.ClientSize = new System.Drawing.Size(700, 420);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.dgvCouriers);
            this.Controls.Add(this.toolStripMain);
            this.Text = "Курьеры";
            this.toolStripMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgvCouriers).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}