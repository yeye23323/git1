using System.Drawing;
using System.Windows.Forms;

namespace test1
{
    partial class FormSystemSettings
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
            this.pnlScroll = new Panel();
            this.pnlCardsContainer = new Panel();

            this.cardInstallment = new Panel();
            this.lblCardInstallment = new Label();
            this.lblDpPercent = new Label();
            this.nudDpPercent = new NumericUpDown();
            this.lblDefaultTerm = new Label();
            this.cmbDefaultPlan = new ComboBox();

            this.cardPolicy = new Panel();
            this.lblCardPolicy = new Label();
            this.lblDefaultLowStock = new Label();
            this.nudDefaultLowStock = new NumericUpDown();

            this.cardCompany = new Panel();
            this.lblCardCompany = new Label();
            this.lblCompanyName = new Label();
            this.txtCompanyName = new TextBox();
            this.lblCompanyTagline = new Label();
            this.txtCompanyTagline = new TextBox();
            this.lblCompanyAddress = new Label();
            this.txtCompanyAddress = new TextBox();
            this.lblCompanyContact = new Label();
            this.txtCompanyContact = new TextBox();
            this.lblReceiptFooter = new Label();
            this.txtReceiptFooter = new TextBox();

            this.pnlBottom = new Panel();
            this.btnSaveSettings = new Button();
            this.btnReloadSettings = new Button();

            this.pnlScroll.SuspendLayout();
            this.pnlCardsContainer.SuspendLayout();
            this.cardInstallment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDpPercent)).BeginInit();
            this.cardPolicy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultLowStock)).BeginInit();
            this.cardCompany.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // pnlBottom
            this.pnlBottom.BackColor = Color.White;
            this.pnlBottom.Size = new Size(1040, 64);
            this.pnlBottom.Dock = DockStyle.Bottom;
            FlowLayoutPanel flpBottomActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0, 13, 20, 10),
                BackColor = Color.White
            };
            this.pnlBottom.Controls.Add(flpBottomActions);

            this.btnSaveSettings.BackColor = Color.FromArgb(28, 61, 115);
            this.btnSaveSettings.FlatAppearance.BorderSize = 0;
            this.btnSaveSettings.FlatStyle = FlatStyle.Flat;
            this.btnSaveSettings.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.btnSaveSettings.ForeColor = Color.White;
            this.btnSaveSettings.Size = new Size(175, 36);
            this.btnSaveSettings.Margin = new Padding(10, 0, 0, 0);
            this.btnSaveSettings.Text = "Apply Changes";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);

            this.btnReloadSettings.Size = new Size(115, 36);
            this.btnReloadSettings.Margin = new Padding(0);
            this.btnReloadSettings.Text = "Reload";
            this.btnReloadSettings.UseVisualStyleBackColor = true;
            this.btnReloadSettings.Click += new System.EventHandler(this.btnReloadSettings_Click);

            flpBottomActions.Controls.Add(this.btnSaveSettings);
            flpBottomActions.Controls.Add(this.btnReloadSettings);

            // pnlScroll
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.BackColor = Color.FromArgb(240, 244, 250);
            this.pnlScroll.Controls.Add(this.pnlCardsContainer);
            this.pnlScroll.Dock = DockStyle.Fill;
            this.pnlScroll.Padding = new Padding(20);

            this.pnlCardsContainer.AutoSize = true;
            Panel spacer1 = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = Color.Transparent };
            Panel spacer2 = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = Color.Transparent };
            this.pnlCardsContainer.Controls.Add(this.cardCompany);
            this.pnlCardsContainer.Controls.Add(spacer2);
            this.pnlCardsContainer.Controls.Add(this.cardPolicy);
            this.pnlCardsContainer.Controls.Add(spacer1);
            this.pnlCardsContainer.Controls.Add(this.cardInstallment);
            this.pnlCardsContainer.Dock = DockStyle.Top;

            // Card 1: Installment & Sale Defaults
            this.cardInstallment.BackColor = Color.White;
            this.cardInstallment.Controls.Add(this.cmbDefaultPlan);
            this.cardInstallment.Controls.Add(this.lblDefaultTerm);
            this.cardInstallment.Controls.Add(this.nudDpPercent);
            this.cardInstallment.Controls.Add(this.lblDpPercent);
            this.cardInstallment.Controls.Add(this.lblCardInstallment);
            this.cardInstallment.Dock = DockStyle.Top;
            this.cardInstallment.Height = 132;
            this.cardInstallment.Padding = new Padding(16);

            this.lblCardInstallment.AutoSize = true;
            this.lblCardInstallment.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblCardInstallment.ForeColor = Color.FromArgb(28, 61, 115);
            this.lblCardInstallment.Location = new Point(16, 12);
            this.lblCardInstallment.UseMnemonic = false;
            this.lblCardInstallment.Text = "Installment Sale Defaults";

            this.lblDpPercent.AutoSize = true;
            this.lblDpPercent.Location = new Point(18, 48);
            this.lblDpPercent.Text = "Default Down Payment (%):";

            this.nudDpPercent.DecimalPlaces = 2;
            this.nudDpPercent.Location = new Point(215, 45);
            this.nudDpPercent.Maximum = 100;
            this.nudDpPercent.Size = new Size(130, 25);

            this.lblDefaultTerm.AutoSize = true;
            this.lblDefaultTerm.Location = new Point(18, 86);
            this.lblDefaultTerm.Text = "Default Installment Plan:";

            this.cmbDefaultPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDefaultPlan.Location = new Point(215, 83);
            this.cmbDefaultPlan.Size = new Size(275, 25);

            // Card 2: Default Inventory Threshold
            this.cardPolicy.BackColor = Color.White;
            this.cardPolicy.Controls.Add(this.nudDefaultLowStock);
            this.cardPolicy.Controls.Add(this.lblDefaultLowStock);
            this.cardPolicy.Controls.Add(this.lblCardPolicy);
            this.cardPolicy.Dock = DockStyle.Top;
            this.cardPolicy.Height = 100;
            this.cardPolicy.Margin = new Padding(0, 14, 0, 0);

            this.lblCardPolicy.AutoSize = true;
            this.lblCardPolicy.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblCardPolicy.ForeColor = Color.FromArgb(28, 61, 115);
            this.lblCardPolicy.Location = new Point(16, 12);
            this.lblCardPolicy.UseMnemonic = false;
            this.lblCardPolicy.Text = "Default Low-Stock Threshold";

            this.lblDefaultLowStock.AutoSize = true;
            this.lblDefaultLowStock.Location = new Point(18, 52);
            this.lblDefaultLowStock.Text = "Default Low-Stock Threshold (units):";

            this.nudDefaultLowStock.Location = new Point(285, 49);
            this.nudDefaultLowStock.Maximum = 1000;
            this.nudDefaultLowStock.Minimum = 0;
            this.nudDefaultLowStock.Size = new Size(150, 25);

            // Card 3: Company & Receipt Info
            this.cardCompany.BackColor = Color.White;
            this.cardCompany.Controls.Add(this.txtReceiptFooter);
            this.cardCompany.Controls.Add(this.lblReceiptFooter);
            this.cardCompany.Controls.Add(this.txtCompanyContact);
            this.cardCompany.Controls.Add(this.lblCompanyContact);
            this.cardCompany.Controls.Add(this.txtCompanyAddress);
            this.cardCompany.Controls.Add(this.lblCompanyAddress);
            this.cardCompany.Controls.Add(this.txtCompanyTagline);
            this.cardCompany.Controls.Add(this.lblCompanyTagline);
            this.cardCompany.Controls.Add(this.txtCompanyName);
            this.cardCompany.Controls.Add(this.lblCompanyName);
            this.cardCompany.Controls.Add(this.lblCardCompany);
            this.cardCompany.Dock = DockStyle.Top;
            this.cardCompany.Height = 250;

            this.lblCardCompany.AutoSize = true;
            this.lblCardCompany.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblCardCompany.ForeColor = Color.FromArgb(28, 61, 115);
            this.lblCardCompany.Location = new Point(16, 12);
            this.lblCardCompany.UseMnemonic = false;
            this.lblCardCompany.Text = "Company & Official Receipt Information";

            this.lblCompanyName.AutoSize = true;
            this.lblCompanyName.Location = new Point(18, 48);
            this.lblCompanyName.Text = "Company Name:";

            this.txtCompanyName.Location = new Point(215, 45);
            this.txtCompanyName.Size = new Size(320, 25);

            this.lblCompanyTagline.AutoSize = true;
            this.lblCompanyTagline.Location = new Point(560, 48);
            this.lblCompanyTagline.Text = "Tagline / Subtitle:";

            this.txtCompanyTagline.Location = new Point(700, 45);
            this.txtCompanyTagline.Size = new Size(280, 25);

            this.lblCompanyAddress.AutoSize = true;
            this.lblCompanyAddress.Location = new Point(18, 86);
            this.lblCompanyAddress.Text = "Business Address:";

            this.txtCompanyAddress.Location = new Point(215, 83);
            this.txtCompanyAddress.Size = new Size(765, 25);

            this.lblCompanyContact.AutoSize = true;
            this.lblCompanyContact.Location = new Point(18, 124);
            this.lblCompanyContact.Text = "Contact Number(s):";

            this.txtCompanyContact.Location = new Point(215, 121);
            this.txtCompanyContact.Size = new Size(320, 25);

            this.lblReceiptFooter.AutoSize = true;
            this.lblReceiptFooter.Location = new Point(18, 162);
            this.lblReceiptFooter.Text = "Receipt Footer Note:";

            this.txtReceiptFooter.Location = new Point(215, 159);
            this.txtReceiptFooter.Multiline = true;
            this.txtReceiptFooter.Size = new Size(765, 62);

            // FormSystemSettings
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 244, 250);
            this.ClientSize = new Size(1040, 680);
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.pnlBottom);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Name = "FormSystemSettings";
            this.Text = "System & Installment Settings";
            this.Load += new System.EventHandler(this.FormSystemSettings_Load);

            this.pnlScroll.ResumeLayout(false);
            this.pnlScroll.PerformLayout();
            this.pnlCardsContainer.ResumeLayout(false);
            this.cardInstallment.ResumeLayout(false);
            this.cardInstallment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDpPercent)).EndInit();
            this.cardInstallment.ResumeLayout(false);
            this.cardInstallment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDpPercent)).EndInit();
            this.cardPolicy.ResumeLayout(false);
            this.cardPolicy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultLowStock)).EndInit();
            this.cardCompany.ResumeLayout(false);
            this.cardCompany.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Panel pnlScroll;
        private Panel pnlCardsContainer;
        private Panel cardInstallment;
        private Label lblCardInstallment;
        private Label lblDpPercent;
        private NumericUpDown nudDpPercent;
        private Label lblDefaultTerm;
        private ComboBox cmbDefaultPlan;

        private Panel cardPolicy;
        private Label lblCardPolicy;
        private Label lblDefaultLowStock;
        private NumericUpDown nudDefaultLowStock;

        private Panel cardCompany;
        private Label lblCardCompany;
        private Label lblCompanyName;
        private TextBox txtCompanyName;
        private Label lblCompanyTagline;
        private TextBox txtCompanyTagline;
        private Label lblCompanyAddress;
        private TextBox txtCompanyAddress;
        private Label lblCompanyContact;
        private TextBox txtCompanyContact;
        private Label lblReceiptFooter;
        private TextBox txtReceiptFooter;

        private Panel pnlBottom;
        private Button btnSaveSettings;
        private Button btnReloadSettings;
    }
}
