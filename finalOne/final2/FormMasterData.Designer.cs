using System.Drawing;
using System.Windows.Forms;

namespace test1
{
    partial class FormMasterData
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLayout = new Panel();
            this.pnlCategoryNav = new Panel();
            this.lblNavHeader = new Label();
            this.pnlNavButtons = new FlowLayoutPanel();
            this.pnlPageHost = new Panel();

            this.pnlLayout.SuspendLayout();
            this.pnlCategoryNav.SuspendLayout();
            this.SuspendLayout();

            // pnlLayout
            this.pnlLayout.BackColor = Color.FromArgb(240, 244, 250);
            this.pnlLayout.Controls.Add(this.pnlPageHost);
            this.pnlLayout.Controls.Add(this.pnlCategoryNav);
            this.pnlLayout.Dock = DockStyle.Fill;
            this.pnlLayout.Padding = new Padding(14);

            // pnlCategoryNav
            this.pnlCategoryNav.BackColor = Color.White;
            this.pnlCategoryNav.Controls.Add(this.pnlNavButtons);
            this.pnlCategoryNav.Controls.Add(this.lblNavHeader);
            this.pnlCategoryNav.Dock = DockStyle.Left;
            this.pnlCategoryNav.Padding = new Padding(8);
            this.pnlCategoryNav.Width = 228;

            this.lblNavHeader.Dock = DockStyle.Top;
            this.lblNavHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblNavHeader.ForeColor = Color.FromArgb(28, 61, 115);
            this.lblNavHeader.Height = 32;
            this.lblNavHeader.Padding = new Padding(6, 4, 0, 0);
            this.lblNavHeader.Text = "Master Data Modules";

            this.pnlNavButtons.AutoScroll = true;
            this.pnlNavButtons.Dock = DockStyle.Fill;
            this.pnlNavButtons.FlowDirection = FlowDirection.TopDown;
            this.pnlNavButtons.WrapContents = false;

            // pnlPageHost
            this.pnlPageHost.BackColor = Color.FromArgb(240, 244, 250);
            this.pnlPageHost.Dock = DockStyle.Fill;
            this.pnlPageHost.Padding = new Padding(12, 0, 0, 0);

            // FormMasterData
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 244, 250);
            this.ClientSize = new Size(1240, 720);
            this.Controls.Add(this.pnlLayout);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Name = "FormMasterData";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Master Data Maintenance";
            this.Load += new System.EventHandler(this.FormMasterData_Load);

            this.pnlLayout.ResumeLayout(false);
            this.pnlCategoryNav.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Panel pnlLayout;
        private Panel pnlCategoryNav;
        private Label lblNavHeader;
        private FlowLayoutPanel pnlNavButtons;
        private Panel pnlPageHost;
    }
}
