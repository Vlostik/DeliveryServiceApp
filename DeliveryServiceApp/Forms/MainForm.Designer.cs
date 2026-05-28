namespace DeliveryServiceApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton clientsButton;
        private System.Windows.Forms.ToolStripButton couriersButton;
        private System.Windows.Forms.ToolStripButton ordersButton;
        private System.Windows.Forms.ToolStripButton usersButton;
        private System.Windows.Forms.ToolStripButton attemptsButton;
        private System.Windows.Forms.ToolStripSeparator sep;
        private System.Windows.Forms.ToolStripButton exitButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.clientsButton = new System.Windows.Forms.ToolStripButton();
            this.couriersButton = new System.Windows.Forms.ToolStripButton();
            this.ordersButton = new System.Windows.Forms.ToolStripButton();
            this.usersButton = new System.Windows.Forms.ToolStripButton();
            this.attemptsButton = new System.Windows.Forms.ToolStripButton();
            this.sep = new System.Windows.Forms.ToolStripSeparator();
            this.exitButton = new System.Windows.Forms.ToolStripButton();
            this.statusStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.SuspendLayout();

            
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.statusLabel });
            this.statusStrip.Location = new System.Drawing.Point(0, 428);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(800, 22);
            this.statusStrip.TabIndex = 0;
            this.statusLabel.Text = "Готов";

            
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.clientsButton, this.couriersButton, this.ordersButton,
                this.usersButton, this.attemptsButton, this.sep, this.exitButton});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(800, 25);
            this.toolStrip.TabIndex = 1;

            this.clientsButton.Text = "Клиенты";
            this.clientsButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.couriersButton.Text = "Курьеры";
            this.ordersButton.Text = "Заказы";
            this.usersButton.Text = "Пользователи";
            this.attemptsButton.Text = "Журнал входов";
            this.exitButton.Text = "Выход";

           
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.statusStrip);
            this.IsMdiContainer = true;
            this.Text = "Сервис доставки";

            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}