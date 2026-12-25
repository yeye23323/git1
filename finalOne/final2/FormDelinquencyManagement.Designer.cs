<<<<<<< HEAD
namespace test1
{
    partial class FormDelinquencyManagement
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel cardGrid;
        private System.Windows.Forms.Panel cardReminder;
        private System.Windows.Forms.Panel pnlTemplateRow;
        private System.Windows.Forms.Panel pnlNoticeLog;
        private System.Windows.Forms.Panel cardActions;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPolicyBanner;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbStageFilter;
        private System.Windows.Forms.Button btnViewCustomerId;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvCases;
        private System.Windows.Forms.Label lblSummaryBar;
        private System.Windows.Forms.Label lblCardHead;
        private System.Windows.Forms.Label lblContactStrip;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.ComboBox cmbTemplate;
        private System.Windows.Forms.Button btnCopyMessage;
        private System.Windows.Forms.Label lblCopyFeedback;
        private System.Windows.Forms.TextBox txtReminderMessage;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblVia;
        private System.Windows.Forms.ComboBox cmbDeliveryMethod;
        private System.Windows.Forms.Button btnFirstNotice;
        private System.Windows.Forms.Button btnFinalDemand;
        private System.Windows.Forms.Label lblActionHead;
        private System.Windows.Forms.TabControl tabActions;
        private System.Windows.Forms.TabPage tabRestructure;
        private System.Windows.Forms.TabPage tabPullOut;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.ComboBox cmbNewPlan;
        private System.Windows.Forms.Label lblPrincipal;
        private System.Windows.Forms.NumericUpDown nudRemainingPrincipal;
        private System.Windows.Forms.Label lblPrincipalHelp;
        private System.Windows.Forms.Label lblRestructurePreview;
        private System.Windows.Forms.Button btnRestructure;
        private System.Windows.Forms.Label lblRestructureTip;
        private System.Windows.Forms.Label lblPullOutEligibility;
        private System.Windows.Forms.Label lblRentalSummary;
        private System.Windows.Forms.Label lblSerial;
        private System.Windows.Forms.TextBox txtUnitSerial;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ComboBox cmbUnitCondition;
        private System.Windows.Forms.Label lblResale;
        private System.Windows.Forms.NumericUpDown nudResalePrice;
        private System.Windows.Forms.CheckBox chkVoluntarySurrender;
        private System.Windows.Forms.Button btnRepossess;
        private System.Windows.Forms.Label lblPullOutNote;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDelinquencyManagement));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPolicyBanner = new System.Windows.Forms.Label();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbStageFilter = new System.Windows.Forms.ComboBox();
            this.btnViewCustomerId = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.cardGrid = new System.Windows.Forms.Panel();
            this.dgvCases = new System.Windows.Forms.DataGridView();
            this.lblSummaryBar = new System.Windows.Forms.Label();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.cardReminder = new System.Windows.Forms.Panel();
            this.txtReminderMessage = new System.Windows.Forms.TextBox();
            this.pnlNoticeLog = new System.Windows.Forms.Panel();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblVia = new System.Windows.Forms.Label();
            this.cmbDeliveryMethod = new System.Windows.Forms.ComboBox();
            this.btnFirstNotice = new System.Windows.Forms.Button();
            this.btnFinalDemand = new System.Windows.Forms.Button();
            this.pnlTemplateRow = new System.Windows.Forms.Panel();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.cmbTemplate = new System.Windows.Forms.ComboBox();
            this.btnCopyMessage = new System.Windows.Forms.Button();
            this.lblCopyFeedback = new System.Windows.Forms.Label();
            this.lblContactStrip = new System.Windows.Forms.Label();
            this.lblCardHead = new System.Windows.Forms.Label();
            this.cardActions = new System.Windows.Forms.Panel();
            this.tabActions = new System.Windows.Forms.TabControl();
            this.tabRestructure = new System.Windows.Forms.TabPage();
            this.lblPlan = new System.Windows.Forms.Label();
            this.cmbNewPlan = new System.Windows.Forms.ComboBox();
            this.lblPrincipal = new System.Windows.Forms.Label();
            this.nudRemainingPrincipal = new System.Windows.Forms.NumericUpDown();
            this.lblPrincipalHelp = new System.Windows.Forms.Label();
            this.lblRestructurePreview = new System.Windows.Forms.Label();
            this.btnRestructure = new System.Windows.Forms.Button();
            this.lblRestructureTip = new System.Windows.Forms.Label();
            this.tabPullOut = new System.Windows.Forms.TabPage();
            this.lblPullOutEligibility = new System.Windows.Forms.Label();
            this.lblRentalSummary = new System.Windows.Forms.Label();
            this.lblSerial = new System.Windows.Forms.Label();
            this.txtUnitSerial = new System.Windows.Forms.TextBox();
            this.lblResale = new System.Windows.Forms.Label();
            this.nudResalePrice = new System.Windows.Forms.NumericUpDown();
            this.lblCondition = new System.Windows.Forms.Label();
            this.cmbUnitCondition = new System.Windows.Forms.ComboBox();
            this.chkVoluntarySurrender = new System.Windows.Forms.CheckBox();
            this.btnRepossess = new System.Windows.Forms.Button();
            this.lblPullOutNote = new System.Windows.Forms.Label();
            this.lblActionHead = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCases)).BeginInit();
            this.tlpBottom.SuspendLayout();
            this.cardReminder.SuspendLayout();
            this.pnlNoticeLog.SuspendLayout();
            this.pnlTemplateRow.SuspendLayout();
            this.cardActions.SuspendLayout();
            this.tabActions.SuspendLayout();
            this.tabRestructure.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRemainingPrincipal)).BeginInit();
            this.tabPullOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudResalePrice)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblPolicyBanner);
            this.pnlTop.Controls.Add(this.lblFilter);
            this.pnlTop.Controls.Add(this.cmbStageFilter);
            this.pnlTop.Controls.Add(this.btnViewCustomerId);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlTop.Size = new System.Drawing.Size(1204, 90);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(416, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Delinquency, Grace Period & AC Pull-Out Recovery";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblPolicyBanner
            // 
            this.lblPolicyBanner.ForeColor = System.Drawing.Color.DimGray;
            this.lblPolicyBanner.Location = new System.Drawing.Point(16, 36);
            this.lblPolicyBanner.Name = "lblPolicyBanner";
            this.lblPolicyBanner.Size = new System.Drawing.Size(760, 20);
            this.lblPolicyBanner.TabIndex = 1;
            this.lblPolicyBanner.UseMnemonic = false;
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(16, 60);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(76, 17);
            this.lblFilter.TabIndex = 2;
            this.lblFilter.Text = "Stage Filter:";
            // 
            // cmbStageFilter
            // 
            this.cmbStageFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStageFilter.FormattingEnabled = true;
            this.cmbStageFilter.Items.AddRange(new object[] {
            "All Delinquent / Overdue",
            "Grace Period (No Penalty Yet)",
            "Month 1 Overdue (Tier 1)",
            "Month 2 Overdue (Tier 2)",
            "Month 3+ Pull-Out Eligible"});
            this.cmbStageFilter.Location = new System.Drawing.Point(100, 57);
            this.cmbStageFilter.Name = "cmbStageFilter";
            this.cmbStageFilter.Size = new System.Drawing.Size(240, 23);
            this.cmbStageFilter.TabIndex = 3;
            this.cmbStageFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStageFilter_SelectedIndexChanged);
            // 
            // btnViewCustomerId
            // 
            this.btnViewCustomerId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewCustomerId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnViewCustomerId.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewCustomerId.FlatAppearance.BorderSize = 0;
            this.btnViewCustomerId.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewCustomerId.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewCustomerId.ForeColor = System.Drawing.Color.White;
            this.btnViewCustomerId.Location = new System.Drawing.Point(864, 26);
            this.btnViewCustomerId.Name = "btnViewCustomerId";
            this.btnViewCustomerId.Size = new System.Drawing.Size(165, 32);
            this.btnViewCustomerId.TabIndex = 4;
            this.btnViewCustomerId.Text = "🪪 View Customer ID";
            this.btnViewCustomerId.UseVisualStyleBackColor = false;
            this.btnViewCustomerId.Click += new System.EventHandler(this.btnViewCustomerId_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(242)))), ((int)(((byte)(252)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnRefresh.Location = new System.Drawing.Point(1039, 26);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(115, 32);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "🔄 Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.pnlBody.Controls.Add(this.tlpMain);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 90);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(12, 10, 12, 12);
            this.pnlBody.Size = new System.Drawing.Size(1204, 630);
            this.pnlBody.TabIndex = 1;
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.cardGrid, 0, 0);
            this.tlpMain.Controls.Add(this.lblSummaryBar, 0, 1);
            this.tlpMain.Controls.Add(this.tlpBottom, 0, 2);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(12, 10);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 3;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.tlpMain.Size = new System.Drawing.Size(1180, 608);
            this.tlpMain.TabIndex = 0;
            // 
            // cardGrid
            // 
            this.cardGrid.BackColor = System.Drawing.Color.White;
            this.cardGrid.Controls.Add(this.dgvCases);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(3, 3);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(8);
            this.cardGrid.Size = new System.Drawing.Size(1174, 241);
            this.cardGrid.TabIndex = 0;
            // 
            // dgvCases
            // 
            this.dgvCases.AllowUserToAddRows = false;
            this.dgvCases.AllowUserToDeleteRows = false;
            this.dgvCases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCases.BackgroundColor = System.Drawing.Color.White;
            this.dgvCases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCases.Location = new System.Drawing.Point(8, 8);
            this.dgvCases.MultiSelect = false;
            this.dgvCases.Name = "dgvCases";
            this.dgvCases.ReadOnly = true;
            this.dgvCases.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCases.Size = new System.Drawing.Size(1158, 225);
            this.dgvCases.TabIndex = 0;
            this.dgvCases.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvCases_CellFormatting);
            this.dgvCases.SelectionChanged += new System.EventHandler(this.Grid_SelectionChanged);
            // 
            // lblSummaryBar
            // 
            this.lblSummaryBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummaryBar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblSummaryBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblSummaryBar.Location = new System.Drawing.Point(3, 247);
            this.lblSummaryBar.Name = "lblSummaryBar";
            this.lblSummaryBar.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblSummaryBar.Size = new System.Drawing.Size(1174, 32);
            this.lblSummaryBar.TabIndex = 1;
            this.lblSummaryBar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpBottom
            // 
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.Controls.Add(this.cardReminder, 0, 0);
            this.tlpBottom.Controls.Add(this.cardActions, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Location = new System.Drawing.Point(3, 282);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(1174, 323);
            this.tlpBottom.TabIndex = 2;
            // 
            // cardReminder
            // 
            this.cardReminder.BackColor = System.Drawing.Color.White;
            this.cardReminder.Controls.Add(this.txtReminderMessage);
            this.cardReminder.Controls.Add(this.pnlNoticeLog);
            this.cardReminder.Controls.Add(this.pnlTemplateRow);
            this.cardReminder.Controls.Add(this.lblContactStrip);
            this.cardReminder.Controls.Add(this.lblCardHead);
            this.cardReminder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardReminder.Location = new System.Drawing.Point(0, 0);
            this.cardReminder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardReminder.Name = "cardReminder";
            this.cardReminder.Padding = new System.Windows.Forms.Padding(14);
            this.cardReminder.Size = new System.Drawing.Size(579, 323);
            this.cardReminder.TabIndex = 0;
            // 
            // txtReminderMessage
            // 
            this.txtReminderMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtReminderMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReminderMessage.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.txtReminderMessage.Location = new System.Drawing.Point(14, 94);
            this.txtReminderMessage.Multiline = true;
            this.txtReminderMessage.Name = "txtReminderMessage";
            this.txtReminderMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReminderMessage.Size = new System.Drawing.Size(551, 141);
            this.txtReminderMessage.TabIndex = 3;
            // 
            // pnlNoticeLog
            // 
            this.pnlNoticeLog.Controls.Add(this.lblNotes);
            this.pnlNoticeLog.Controls.Add(this.txtNotes);
            this.pnlNoticeLog.Controls.Add(this.lblVia);
            this.pnlNoticeLog.Controls.Add(this.cmbDeliveryMethod);
            this.pnlNoticeLog.Controls.Add(this.btnFirstNotice);
            this.pnlNoticeLog.Controls.Add(this.btnFinalDemand);
            this.pnlNoticeLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNoticeLog.Location = new System.Drawing.Point(14, 235);
            this.pnlNoticeLog.Name = "pnlNoticeLog";
            this.pnlNoticeLog.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlNoticeLog.Size = new System.Drawing.Size(551, 74);
            this.pnlNoticeLog.TabIndex = 4;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(0, 12);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(72, 17);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "Log Notes:";
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Location = new System.Drawing.Point(74, 9);
            this.txtNotes.MaxLength = 500;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(661, 24);
            this.txtNotes.TabIndex = 1;
            // 
            // lblVia
            // 
            this.lblVia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVia.AutoSize = true;
            this.lblVia.Location = new System.Drawing.Point(743, 12);
            this.lblVia.Name = "lblVia";
            this.lblVia.Size = new System.Drawing.Size(29, 17);
            this.lblVia.TabIndex = 2;
            this.lblVia.Text = "Via:";
            // 
            // cmbDeliveryMethod
            // 
            this.cmbDeliveryMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbDeliveryMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeliveryMethod.FormattingEnabled = true;
            this.cmbDeliveryMethod.Items.AddRange(new object[] {
            "SMS",
            "Email",
            "Phone Call",
            "In Person",
            "Registered Mail"});
            this.cmbDeliveryMethod.Location = new System.Drawing.Point(773, 9);
            this.cmbDeliveryMethod.Name = "cmbDeliveryMethod";
            this.cmbDeliveryMethod.Size = new System.Drawing.Size(128, 23);
            this.cmbDeliveryMethod.TabIndex = 3;
            // 
            // btnFirstNotice
            // 
            this.btnFirstNotice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(242)))), ((int)(((byte)(252)))));
            this.btnFirstNotice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFirstNotice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirstNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnFirstNotice.Location = new System.Drawing.Point(0, 40);
            this.btnFirstNotice.Name = "btnFirstNotice";
            this.btnFirstNotice.Size = new System.Drawing.Size(175, 30);
            this.btnFirstNotice.TabIndex = 4;
            this.btnFirstNotice.Text = "Log 1st Notice Sent";
            this.btnFirstNotice.UseVisualStyleBackColor = false;
            this.btnFirstNotice.Click += new System.EventHandler(this.btnFirstNotice_Click);
            // 
            // btnFinalDemand
            // 
            this.btnFinalDemand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnFinalDemand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFinalDemand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinalDemand.ForeColor = System.Drawing.Color.Firebrick;
            this.btnFinalDemand.Location = new System.Drawing.Point(185, 40);
            this.btnFinalDemand.Name = "btnFinalDemand";
            this.btnFinalDemand.Size = new System.Drawing.Size(195, 30);
            this.btnFinalDemand.TabIndex = 5;
            this.btnFinalDemand.Text = "Log Final Demand Sent";
            this.btnFinalDemand.UseVisualStyleBackColor = false;
            this.btnFinalDemand.Click += new System.EventHandler(this.btnFinalDemand_Click);
            // 
            // pnlTemplateRow
            // 
            this.pnlTemplateRow.Controls.Add(this.lblTemplate);
            this.pnlTemplateRow.Controls.Add(this.cmbTemplate);
            this.pnlTemplateRow.Controls.Add(this.btnCopyMessage);
            this.pnlTemplateRow.Controls.Add(this.lblCopyFeedback);
            this.pnlTemplateRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTemplateRow.Location = new System.Drawing.Point(14, 60);
            this.pnlTemplateRow.Name = "pnlTemplateRow";
            this.pnlTemplateRow.Size = new System.Drawing.Size(551, 34);
            this.pnlTemplateRow.TabIndex = 2;
            // 
            // lblTemplate
            // 
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.Location = new System.Drawing.Point(0, 7);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Size = new System.Drawing.Size(121, 17);
            this.lblTemplate.TabIndex = 0;
            this.lblTemplate.Text = "Message Template:";
            // 
            // cmbTemplate
            // 
            this.cmbTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemplate.FormattingEnabled = true;
            this.cmbTemplate.Items.AddRange(new object[] {
            "Auto-Match Account Stage",
            "Friendly Grace-Period Reminder (0% Penalty)",
            "1st Month Overdue Notice (+Penalty Applied)",
            "2nd Month Escalation / Demand Notice",
            "3rd Month Final Pull-Out / Unit Recovery Warning"});
            this.cmbTemplate.Location = new System.Drawing.Point(122, 4);
            this.cmbTemplate.Name = "cmbTemplate";
            this.cmbTemplate.Size = new System.Drawing.Size(285, 23);
            this.cmbTemplate.TabIndex = 1;
            this.cmbTemplate.SelectedIndexChanged += new System.EventHandler(this.cmbTemplate_SelectedIndexChanged);
            // 
            // btnCopyMessage
            // 
            this.btnCopyMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnCopyMessage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyMessage.FlatAppearance.BorderSize = 0;
            this.btnCopyMessage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyMessage.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnCopyMessage.ForeColor = System.Drawing.Color.White;
            this.btnCopyMessage.Location = new System.Drawing.Point(416, 2);
            this.btnCopyMessage.Name = "btnCopyMessage";
            this.btnCopyMessage.Size = new System.Drawing.Size(130, 28);
            this.btnCopyMessage.TabIndex = 2;
            this.btnCopyMessage.Text = "📋 Copy Message";
            this.btnCopyMessage.UseVisualStyleBackColor = false;
            this.btnCopyMessage.Click += new System.EventHandler(this.btnCopyMessage_Click);
            // 
            // lblCopyFeedback
            // 
            this.lblCopyFeedback.AutoSize = true;
            this.lblCopyFeedback.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCopyFeedback.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblCopyFeedback.Location = new System.Drawing.Point(552, 7);
            this.lblCopyFeedback.Name = "lblCopyFeedback";
            this.lblCopyFeedback.Size = new System.Drawing.Size(0, 15);
            this.lblCopyFeedback.TabIndex = 3;
            // 
            // lblContactStrip
            // 
            this.lblContactStrip.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblContactStrip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblContactStrip.Location = new System.Drawing.Point(14, 38);
            this.lblContactStrip.Name = "lblContactStrip";
            this.lblContactStrip.Size = new System.Drawing.Size(551, 22);
            this.lblContactStrip.TabIndex = 1;
            this.lblContactStrip.UseMnemonic = false;
            // 
            // lblCardHead
            // 
            this.lblCardHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardHead.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardHead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblCardHead.Location = new System.Drawing.Point(14, 14);
            this.lblCardHead.Name = "lblCardHead";
            this.lblCardHead.Size = new System.Drawing.Size(551, 24);
            this.lblCardHead.TabIndex = 0;
            this.lblCardHead.Text = "Customer Reminder Composer (Copy & Send) / Notice Log";
            this.lblCardHead.UseMnemonic = false;
            // 
            // cardActions
            // 
            this.cardActions.BackColor = System.Drawing.Color.White;
            this.cardActions.Controls.Add(this.tabActions);
            this.cardActions.Controls.Add(this.lblActionHead);
            this.cardActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardActions.Location = new System.Drawing.Point(595, 0);
            this.cardActions.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardActions.Name = "cardActions";
            this.cardActions.Padding = new System.Windows.Forms.Padding(14);
            this.cardActions.Size = new System.Drawing.Size(579, 323);
            this.cardActions.TabIndex = 1;
            // 
            // tabActions
            // 
            this.tabActions.Controls.Add(this.tabRestructure);
            this.tabActions.Controls.Add(this.tabPullOut);
            this.tabActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabActions.Location = new System.Drawing.Point(14, 40);
            this.tabActions.Name = "tabActions";
            this.tabActions.SelectedIndex = 0;
            this.tabActions.Size = new System.Drawing.Size(551, 269);
            this.tabActions.TabIndex = 1;
            // 
            // tabRestructure
            // 
            this.tabRestructure.BackColor = System.Drawing.Color.White;
            this.tabRestructure.Controls.Add(this.lblPlan);
            this.tabRestructure.Controls.Add(this.cmbNewPlan);
            this.tabRestructure.Controls.Add(this.lblPrincipal);
            this.tabRestructure.Controls.Add(this.nudRemainingPrincipal);
            this.tabRestructure.Controls.Add(this.lblPrincipalHelp);
            this.tabRestructure.Controls.Add(this.lblRestructurePreview);
            this.tabRestructure.Controls.Add(this.btnRestructure);
            this.tabRestructure.Controls.Add(this.lblRestructureTip);
            this.tabRestructure.Location = new System.Drawing.Point(4, 24);
            this.tabRestructure.Name = "tabRestructure";
            this.tabRestructure.Padding = new System.Windows.Forms.Padding(12);
            this.tabRestructure.Size = new System.Drawing.Size(543, 241);
            this.tabRestructure.TabIndex = 0;
            this.tabRestructure.Text = "Restructure Plan";
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(12, 16);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(123, 17);
            this.lblPlan.TabIndex = 0;
            this.lblPlan.Text = "New Payment Term:";
            // 
            // cmbNewPlan
            // 
            this.cmbNewPlan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewPlan.FormattingEnabled = true;
            this.cmbNewPlan.Location = new System.Drawing.Point(175, 13);
            this.cmbNewPlan.Name = "cmbNewPlan";
            this.cmbNewPlan.Size = new System.Drawing.Size(310, 23);
            this.cmbNewPlan.TabIndex = 1;
            this.cmbNewPlan.SelectedIndexChanged += new System.EventHandler(this.cmbNewPlan_SelectedIndexChanged);
            // 
            // lblPrincipal
            // 
            this.lblPrincipal.AutoSize = true;
            this.lblPrincipal.Location = new System.Drawing.Point(12, 54);
            this.lblPrincipal.Name = "lblPrincipal";
            this.lblPrincipal.Size = new System.Drawing.Size(145, 17);
            this.lblPrincipal.TabIndex = 2;
            this.lblPrincipal.Text = "Remaining Principal (₱):";
            // 
            // nudRemainingPrincipal
            // 
            this.nudRemainingPrincipal.DecimalPlaces = 2;
            this.nudRemainingPrincipal.Location = new System.Drawing.Point(175, 51);
            this.nudRemainingPrincipal.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudRemainingPrincipal.Name = "nudRemainingPrincipal";
            this.nudRemainingPrincipal.Size = new System.Drawing.Size(190, 24);
            this.nudRemainingPrincipal.TabIndex = 3;
            this.nudRemainingPrincipal.ThousandsSeparator = true;
            this.nudRemainingPrincipal.ValueChanged += new System.EventHandler(this.nudRemainingPrincipal_ValueChanged);
            // 
            // lblPrincipalHelp
            // 
            this.lblPrincipalHelp.ForeColor = System.Drawing.Color.DimGray;
            this.lblPrincipalHelp.Location = new System.Drawing.Point(12, 84);
            this.lblPrincipalHelp.Name = "lblPrincipalHelp";
            this.lblPrincipalHelp.Size = new System.Drawing.Size(495, 22);
            this.lblPrincipalHelp.TabIndex = 4;
            // 
            // lblRestructurePreview
            // 
            this.lblRestructurePreview.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblRestructurePreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblRestructurePreview.Location = new System.Drawing.Point(12, 114);
            this.lblRestructurePreview.Name = "lblRestructurePreview";
            this.lblRestructurePreview.Size = new System.Drawing.Size(510, 42);
            this.lblRestructurePreview.TabIndex = 5;
            // 
            // btnRestructure
            // 
            this.btnRestructure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnRestructure.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestructure.FlatAppearance.BorderSize = 0;
            this.btnRestructure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestructure.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRestructure.ForeColor = System.Drawing.Color.White;
            this.btnRestructure.Location = new System.Drawing.Point(12, 168);
            this.btnRestructure.Name = "btnRestructure";
            this.btnRestructure.Size = new System.Drawing.Size(300, 36);
            this.btnRestructure.TabIndex = 6;
            this.btnRestructure.Text = "Apply Restructure & Re-compute Schedule";
            this.btnRestructure.UseVisualStyleBackColor = false;
            this.btnRestructure.Click += new System.EventHandler(this.BtnRestructure_Click);
            // 
            // lblRestructureTip
            // 
            this.lblRestructureTip.ForeColor = System.Drawing.Color.DimGray;
            this.lblRestructureTip.Location = new System.Drawing.Point(12, 214);
            this.lblRestructureTip.Name = "lblRestructureTip";
            this.lblRestructureTip.Size = new System.Drawing.Size(500, 34);
            this.lblRestructureTip.TabIndex = 7;
            this.lblRestructureTip.Text = "Note: Enter reason / customer agreement under \'Log Notes\' on the left before rest" +
    "ructuring.";
            // 
            // tabPullOut
            // 
            this.tabPullOut.BackColor = System.Drawing.Color.White;
            this.tabPullOut.Controls.Add(this.lblPullOutEligibility);
            this.tabPullOut.Controls.Add(this.lblRentalSummary);
            this.tabPullOut.Controls.Add(this.lblSerial);
            this.tabPullOut.Controls.Add(this.txtUnitSerial);
            this.tabPullOut.Controls.Add(this.lblResale);
            this.tabPullOut.Controls.Add(this.nudResalePrice);
            this.tabPullOut.Controls.Add(this.lblCondition);
            this.tabPullOut.Controls.Add(this.cmbUnitCondition);
            this.tabPullOut.Controls.Add(this.chkVoluntarySurrender);
            this.tabPullOut.Controls.Add(this.btnRepossess);
            this.tabPullOut.Controls.Add(this.lblPullOutNote);
            this.tabPullOut.Location = new System.Drawing.Point(4, 24);
            this.tabPullOut.Name = "tabPullOut";
            this.tabPullOut.Padding = new System.Windows.Forms.Padding(12);
            this.tabPullOut.Size = new System.Drawing.Size(543, 241);
            this.tabPullOut.TabIndex = 1;
            this.tabPullOut.Text = "Physical AC Recovery";
            // 
            // lblPullOutEligibility
            // 
            this.lblPullOutEligibility.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblPullOutEligibility.Location = new System.Drawing.Point(12, 10);
            this.lblPullOutEligibility.Name = "lblPullOutEligibility";
            this.lblPullOutEligibility.Size = new System.Drawing.Size(520, 22);
            this.lblPullOutEligibility.TabIndex = 0;
            // 
            // lblRentalSummary
            // 
            this.lblRentalSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.lblRentalSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRentalSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblRentalSummary.Location = new System.Drawing.Point(12, 36);
            this.lblRentalSummary.Name = "lblRentalSummary";
            this.lblRentalSummary.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.lblRentalSummary.Size = new System.Drawing.Size(520, 50);
            this.lblRentalSummary.TabIndex = 1;
            // 
            // lblSerial
            // 
            this.lblSerial.AutoSize = true;
            this.lblSerial.Location = new System.Drawing.Point(12, 91);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Size = new System.Drawing.Size(121, 17);
            this.lblSerial.TabIndex = 2;
            this.lblSerial.Text = "Recovered Serial #:";
            // 
            // txtUnitSerial
            // 
            this.txtUnitSerial.Location = new System.Drawing.Point(145, 88);
            this.txtUnitSerial.Name = "txtUnitSerial";
            this.txtUnitSerial.Size = new System.Drawing.Size(175, 24);
            this.txtUnitSerial.TabIndex = 3;
            // 
            // lblResale
            // 
            this.lblResale.AutoSize = true;
            this.lblResale.Location = new System.Drawing.Point(332, 91);
            this.lblResale.Name = "lblResale";
            this.lblResale.Size = new System.Drawing.Size(101, 17);
            this.lblResale.TabIndex = 4;
            this.lblResale.Text = "Resale Price (₱):";
            // 
            // nudResalePrice
            // 
            this.nudResalePrice.DecimalPlaces = 2;
            this.nudResalePrice.Location = new System.Drawing.Point(442, 88);
            this.nudResalePrice.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudResalePrice.Name = "nudResalePrice";
            this.nudResalePrice.Size = new System.Drawing.Size(105, 24);
            this.nudResalePrice.TabIndex = 5;
            this.nudResalePrice.ThousandsSeparator = true;
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(12, 120);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(67, 17);
            this.lblCondition.TabIndex = 6;
            this.lblCondition.Text = "Condition:";
            // 
            // cmbUnitCondition
            // 
            this.cmbUnitCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnitCondition.FormattingEnabled = true;
            this.cmbUnitCondition.Items.AddRange(new object[] {
            "Repossessed / Second-Hand",
            "Repossessed / Needs Repair",
            "Repossessed / Refurbished"});
            this.cmbUnitCondition.Location = new System.Drawing.Point(145, 117);
            this.cmbUnitCondition.Name = "cmbUnitCondition";
            this.cmbUnitCondition.Size = new System.Drawing.Size(225, 23);
            this.cmbUnitCondition.TabIndex = 7;
            this.cmbUnitCondition.SelectedIndexChanged += new System.EventHandler(this.cmbUnitCondition_SelectedIndexChanged);
            // 
            // chkVoluntarySurrender
            // 
            this.chkVoluntarySurrender.AutoSize = true;
            this.chkVoluntarySurrender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.chkVoluntarySurrender.Location = new System.Drawing.Point(12, 152);
            this.chkVoluntarySurrender.Name = "chkVoluntarySurrender";
            this.chkVoluntarySurrender.Size = new System.Drawing.Size(384, 21);
            this.chkVoluntarySurrender.TabIndex = 8;
            this.chkVoluntarySurrender.Text = "Voluntary customer surrender / Admin early pull-out override";
            this.chkVoluntarySurrender.UseVisualStyleBackColor = true;
            this.chkVoluntarySurrender.CheckedChanged += new System.EventHandler(this.chkVoluntarySurrender_CheckedChanged);
            // 
            // btnRepossess
            // 
            this.btnRepossess.BackColor = System.Drawing.Color.Firebrick;
            this.btnRepossess.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRepossess.FlatAppearance.BorderSize = 0;
            this.btnRepossess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepossess.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnRepossess.ForeColor = System.Drawing.Color.White;
            this.btnRepossess.Location = new System.Drawing.Point(12, 184);
            this.btnRepossess.Name = "btnRepossess";
            this.btnRepossess.Size = new System.Drawing.Size(365, 36);
            this.btnRepossess.TabIndex = 9;
            this.btnRepossess.Text = "Confirm Physical Pull-Out and Inventory Return";
            this.btnRepossess.UseVisualStyleBackColor = false;
            this.btnRepossess.Click += new System.EventHandler(this.BtnRepossess_Click);
            // 
            // lblPullOutNote
            // 
            this.lblPullOutNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblPullOutNote.Location = new System.Drawing.Point(12, 226);
            this.lblPullOutNote.Name = "lblPullOutNote";
            this.lblPullOutNote.Size = new System.Drawing.Size(525, 34);
            this.lblPullOutNote.TabIndex = 10;
            this.lblPullOutNote.Text = resources.GetString("lblPullOutNote.Text");
            // 
            // lblActionHead
            // 
            this.lblActionHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActionHead.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblActionHead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblActionHead.Location = new System.Drawing.Point(14, 14);
            this.lblActionHead.Name = "lblActionHead";
            this.lblActionHead.Size = new System.Drawing.Size(551, 26);
            this.lblActionHead.TabIndex = 0;
            this.lblActionHead.Text = "Account Recovery Actions (Administrator)";
            this.lblActionHead.UseMnemonic = false;
            // 
            // FormDelinquencyManagement
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1204, 720);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.MinimumSize = new System.Drawing.Size(1020, 660);
            this.Name = "FormDelinquencyManagement";
            this.Text = "Delinquency, Grace Period & Unit Recovery";
            this.Load += new System.EventHandler(this.FormDelinquencyManagement_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCases)).EndInit();
            this.tlpBottom.ResumeLayout(false);
            this.cardReminder.ResumeLayout(false);
            this.cardReminder.PerformLayout();
            this.pnlNoticeLog.ResumeLayout(false);
            this.pnlNoticeLog.PerformLayout();
            this.pnlTemplateRow.ResumeLayout(false);
            this.pnlTemplateRow.PerformLayout();
            this.cardActions.ResumeLayout(false);
            this.tabActions.ResumeLayout(false);
            this.tabRestructure.ResumeLayout(false);
            this.tabRestructure.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRemainingPrincipal)).EndInit();
            this.tabPullOut.ResumeLayout(false);
            this.tabPullOut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudResalePrice)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
=======
namespace test1
{
    partial class FormDelinquencyManagement
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel cardGrid;
        private System.Windows.Forms.Panel cardReminder;
        private System.Windows.Forms.Panel pnlTemplateRow;
        private System.Windows.Forms.Panel pnlNoticeLog;
        private System.Windows.Forms.Panel cardActions;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPolicyBanner;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbStageFilter;
        private System.Windows.Forms.Button btnViewCustomerId;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvCases;
        private System.Windows.Forms.Label lblSummaryBar;
        private System.Windows.Forms.Label lblCardHead;
        private System.Windows.Forms.Label lblContactStrip;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.ComboBox cmbTemplate;
        private System.Windows.Forms.Button btnCopyMessage;
        private System.Windows.Forms.Label lblCopyFeedback;
        private System.Windows.Forms.TextBox txtReminderMessage;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblVia;
        private System.Windows.Forms.ComboBox cmbDeliveryMethod;
        private System.Windows.Forms.Button btnFirstNotice;
        private System.Windows.Forms.Button btnFinalDemand;
        private System.Windows.Forms.Label lblActionHead;
        private System.Windows.Forms.TabControl tabActions;
        private System.Windows.Forms.TabPage tabRestructure;
        private System.Windows.Forms.TabPage tabPullOut;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.ComboBox cmbNewPlan;
        private System.Windows.Forms.Label lblPrincipal;
        private System.Windows.Forms.NumericUpDown nudRemainingPrincipal;
        private System.Windows.Forms.Label lblPrincipalHelp;
        private System.Windows.Forms.Label lblRestructurePreview;
        private System.Windows.Forms.Button btnRestructure;
        private System.Windows.Forms.Label lblRestructureTip;
        private System.Windows.Forms.Label lblPullOutEligibility;
        private System.Windows.Forms.Label lblRentalSummary;
        private System.Windows.Forms.Label lblSerial;
        private System.Windows.Forms.TextBox txtUnitSerial;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ComboBox cmbUnitCondition;
        private System.Windows.Forms.Label lblResale;
        private System.Windows.Forms.NumericUpDown nudResalePrice;
        private System.Windows.Forms.CheckBox chkVoluntarySurrender;
        private System.Windows.Forms.Button btnRepossess;
        private System.Windows.Forms.Label lblPullOutNote;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDelinquencyManagement));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPolicyBanner = new System.Windows.Forms.Label();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbStageFilter = new System.Windows.Forms.ComboBox();
            this.btnViewCustomerId = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.cardGrid = new System.Windows.Forms.Panel();
            this.dgvCases = new System.Windows.Forms.DataGridView();
            this.lblSummaryBar = new System.Windows.Forms.Label();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.cardReminder = new System.Windows.Forms.Panel();
            this.txtReminderMessage = new System.Windows.Forms.TextBox();
            this.pnlNoticeLog = new System.Windows.Forms.Panel();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblVia = new System.Windows.Forms.Label();
            this.cmbDeliveryMethod = new System.Windows.Forms.ComboBox();
            this.btnFirstNotice = new System.Windows.Forms.Button();
            this.btnFinalDemand = new System.Windows.Forms.Button();
            this.pnlTemplateRow = new System.Windows.Forms.Panel();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.cmbTemplate = new System.Windows.Forms.ComboBox();
            this.btnCopyMessage = new System.Windows.Forms.Button();
            this.lblCopyFeedback = new System.Windows.Forms.Label();
            this.lblContactStrip = new System.Windows.Forms.Label();
            this.lblCardHead = new System.Windows.Forms.Label();
            this.cardActions = new System.Windows.Forms.Panel();
            this.tabActions = new System.Windows.Forms.TabControl();
            this.tabRestructure = new System.Windows.Forms.TabPage();
            this.lblPlan = new System.Windows.Forms.Label();
            this.cmbNewPlan = new System.Windows.Forms.ComboBox();
            this.lblPrincipal = new System.Windows.Forms.Label();
            this.nudRemainingPrincipal = new System.Windows.Forms.NumericUpDown();
            this.lblPrincipalHelp = new System.Windows.Forms.Label();
            this.lblRestructurePreview = new System.Windows.Forms.Label();
            this.btnRestructure = new System.Windows.Forms.Button();
            this.lblRestructureTip = new System.Windows.Forms.Label();
            this.tabPullOut = new System.Windows.Forms.TabPage();
            this.lblPullOutEligibility = new System.Windows.Forms.Label();
            this.lblRentalSummary = new System.Windows.Forms.Label();
            this.lblSerial = new System.Windows.Forms.Label();
            this.txtUnitSerial = new System.Windows.Forms.TextBox();
            this.lblResale = new System.Windows.Forms.Label();
            this.nudResalePrice = new System.Windows.Forms.NumericUpDown();
            this.lblCondition = new System.Windows.Forms.Label();
            this.cmbUnitCondition = new System.Windows.Forms.ComboBox();
            this.chkVoluntarySurrender = new System.Windows.Forms.CheckBox();
            this.btnRepossess = new System.Windows.Forms.Button();
            this.lblPullOutNote = new System.Windows.Forms.Label();
            this.lblActionHead = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCases)).BeginInit();
            this.tlpBottom.SuspendLayout();
            this.cardReminder.SuspendLayout();
            this.pnlNoticeLog.SuspendLayout();
            this.pnlTemplateRow.SuspendLayout();
            this.cardActions.SuspendLayout();
            this.tabActions.SuspendLayout();
            this.tabRestructure.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRemainingPrincipal)).BeginInit();
            this.tabPullOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudResalePrice)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblPolicyBanner);
            this.pnlTop.Controls.Add(this.lblFilter);
            this.pnlTop.Controls.Add(this.cmbStageFilter);
            this.pnlTop.Controls.Add(this.btnViewCustomerId);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlTop.Size = new System.Drawing.Size(1204, 90);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(416, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Delinquency, Grace Period & AC Pull-Out Recovery";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblPolicyBanner
            // 
            this.lblPolicyBanner.ForeColor = System.Drawing.Color.DimGray;
            this.lblPolicyBanner.Location = new System.Drawing.Point(16, 36);
            this.lblPolicyBanner.Name = "lblPolicyBanner";
            this.lblPolicyBanner.Size = new System.Drawing.Size(760, 20);
            this.lblPolicyBanner.TabIndex = 1;
            this.lblPolicyBanner.UseMnemonic = false;
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(16, 60);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(76, 17);
            this.lblFilter.TabIndex = 2;
            this.lblFilter.Text = "Stage Filter:";
            // 
            // cmbStageFilter
            // 
            this.cmbStageFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStageFilter.FormattingEnabled = true;
            this.cmbStageFilter.Items.AddRange(new object[] {
            "All Delinquent / Overdue",
            "Grace Period (No Penalty Yet)",
            "Month 1 Overdue (Tier 1)",
            "Month 2 Overdue (Tier 2)",
            "Month 3+ Pull-Out Eligible"});
            this.cmbStageFilter.Location = new System.Drawing.Point(100, 57);
            this.cmbStageFilter.Name = "cmbStageFilter";
            this.cmbStageFilter.Size = new System.Drawing.Size(240, 23);
            this.cmbStageFilter.TabIndex = 3;
            this.cmbStageFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStageFilter_SelectedIndexChanged);
            // 
            // btnViewCustomerId
            // 
            this.btnViewCustomerId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewCustomerId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnViewCustomerId.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewCustomerId.FlatAppearance.BorderSize = 0;
            this.btnViewCustomerId.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewCustomerId.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewCustomerId.ForeColor = System.Drawing.Color.White;
            this.btnViewCustomerId.Location = new System.Drawing.Point(864, 26);
            this.btnViewCustomerId.Name = "btnViewCustomerId";
            this.btnViewCustomerId.Size = new System.Drawing.Size(165, 32);
            this.btnViewCustomerId.TabIndex = 4;
            this.btnViewCustomerId.Text = "🪪 View Customer ID";
            this.btnViewCustomerId.UseVisualStyleBackColor = false;
            this.btnViewCustomerId.Click += new System.EventHandler(this.btnViewCustomerId_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(242)))), ((int)(((byte)(252)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnRefresh.Location = new System.Drawing.Point(1039, 26);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(115, 32);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "🔄 Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.pnlBody.Controls.Add(this.tlpMain);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 90);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(12, 10, 12, 12);
            this.pnlBody.Size = new System.Drawing.Size(1204, 630);
            this.pnlBody.TabIndex = 1;
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.cardGrid, 0, 0);
            this.tlpMain.Controls.Add(this.lblSummaryBar, 0, 1);
            this.tlpMain.Controls.Add(this.tlpBottom, 0, 2);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(12, 10);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 3;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.tlpMain.Size = new System.Drawing.Size(1180, 608);
            this.tlpMain.TabIndex = 0;
            // 
            // cardGrid
            // 
            this.cardGrid.BackColor = System.Drawing.Color.White;
            this.cardGrid.Controls.Add(this.dgvCases);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(3, 3);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(8);
            this.cardGrid.Size = new System.Drawing.Size(1174, 241);
            this.cardGrid.TabIndex = 0;
            // 
            // dgvCases
            // 
            this.dgvCases.AllowUserToAddRows = false;
            this.dgvCases.AllowUserToDeleteRows = false;
            this.dgvCases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCases.BackgroundColor = System.Drawing.Color.White;
            this.dgvCases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCases.Location = new System.Drawing.Point(8, 8);
            this.dgvCases.MultiSelect = false;
            this.dgvCases.Name = "dgvCases";
            this.dgvCases.ReadOnly = true;
            this.dgvCases.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCases.Size = new System.Drawing.Size(1158, 225);
            this.dgvCases.TabIndex = 0;
            this.dgvCases.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvCases_CellFormatting);
            this.dgvCases.SelectionChanged += new System.EventHandler(this.Grid_SelectionChanged);
            // 
            // lblSummaryBar
            // 
            this.lblSummaryBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummaryBar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblSummaryBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblSummaryBar.Location = new System.Drawing.Point(3, 247);
            this.lblSummaryBar.Name = "lblSummaryBar";
            this.lblSummaryBar.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblSummaryBar.Size = new System.Drawing.Size(1174, 32);
            this.lblSummaryBar.TabIndex = 1;
            this.lblSummaryBar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpBottom
            // 
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.Controls.Add(this.cardReminder, 0, 0);
            this.tlpBottom.Controls.Add(this.cardActions, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Location = new System.Drawing.Point(3, 282);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(1174, 323);
            this.tlpBottom.TabIndex = 2;
            // 
            // cardReminder
            // 
            this.cardReminder.BackColor = System.Drawing.Color.White;
            this.cardReminder.Controls.Add(this.txtReminderMessage);
            this.cardReminder.Controls.Add(this.pnlNoticeLog);
            this.cardReminder.Controls.Add(this.pnlTemplateRow);
            this.cardReminder.Controls.Add(this.lblContactStrip);
            this.cardReminder.Controls.Add(this.lblCardHead);
            this.cardReminder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardReminder.Location = new System.Drawing.Point(0, 0);
            this.cardReminder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardReminder.Name = "cardReminder";
            this.cardReminder.Padding = new System.Windows.Forms.Padding(14);
            this.cardReminder.Size = new System.Drawing.Size(579, 323);
            this.cardReminder.TabIndex = 0;
            // 
            // txtReminderMessage
            // 
            this.txtReminderMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtReminderMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReminderMessage.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.txtReminderMessage.Location = new System.Drawing.Point(14, 94);
            this.txtReminderMessage.Multiline = true;
            this.txtReminderMessage.Name = "txtReminderMessage";
            this.txtReminderMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReminderMessage.Size = new System.Drawing.Size(551, 141);
            this.txtReminderMessage.TabIndex = 3;
            // 
            // pnlNoticeLog
            // 
            this.pnlNoticeLog.Controls.Add(this.lblNotes);
            this.pnlNoticeLog.Controls.Add(this.txtNotes);
            this.pnlNoticeLog.Controls.Add(this.lblVia);
            this.pnlNoticeLog.Controls.Add(this.cmbDeliveryMethod);
            this.pnlNoticeLog.Controls.Add(this.btnFirstNotice);
            this.pnlNoticeLog.Controls.Add(this.btnFinalDemand);
            this.pnlNoticeLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNoticeLog.Location = new System.Drawing.Point(14, 235);
            this.pnlNoticeLog.Name = "pnlNoticeLog";
            this.pnlNoticeLog.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlNoticeLog.Size = new System.Drawing.Size(551, 74);
            this.pnlNoticeLog.TabIndex = 4;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(0, 12);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(72, 17);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "Log Notes:";
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Location = new System.Drawing.Point(74, 9);
            this.txtNotes.MaxLength = 500;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(661, 24);
            this.txtNotes.TabIndex = 1;
            // 
            // lblVia
            // 
            this.lblVia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVia.AutoSize = true;
            this.lblVia.Location = new System.Drawing.Point(743, 12);
            this.lblVia.Name = "lblVia";
            this.lblVia.Size = new System.Drawing.Size(29, 17);
            this.lblVia.TabIndex = 2;
            this.lblVia.Text = "Via:";
            // 
            // cmbDeliveryMethod
            // 
            this.cmbDeliveryMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbDeliveryMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeliveryMethod.FormattingEnabled = true;
            this.cmbDeliveryMethod.Items.AddRange(new object[] {
            "SMS",
            "Email",
            "Phone Call",
            "In Person",
            "Registered Mail"});
            this.cmbDeliveryMethod.Location = new System.Drawing.Point(773, 9);
            this.cmbDeliveryMethod.Name = "cmbDeliveryMethod";
            this.cmbDeliveryMethod.Size = new System.Drawing.Size(128, 23);
            this.cmbDeliveryMethod.TabIndex = 3;
            // 
            // btnFirstNotice
            // 
            this.btnFirstNotice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(242)))), ((int)(((byte)(252)))));
            this.btnFirstNotice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFirstNotice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirstNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnFirstNotice.Location = new System.Drawing.Point(0, 40);
            this.btnFirstNotice.Name = "btnFirstNotice";
            this.btnFirstNotice.Size = new System.Drawing.Size(175, 30);
            this.btnFirstNotice.TabIndex = 4;
            this.btnFirstNotice.Text = "Log 1st Notice Sent";
            this.btnFirstNotice.UseVisualStyleBackColor = false;
            this.btnFirstNotice.Click += new System.EventHandler(this.btnFirstNotice_Click);
            // 
            // btnFinalDemand
            // 
            this.btnFinalDemand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnFinalDemand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFinalDemand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinalDemand.ForeColor = System.Drawing.Color.Firebrick;
            this.btnFinalDemand.Location = new System.Drawing.Point(185, 40);
            this.btnFinalDemand.Name = "btnFinalDemand";
            this.btnFinalDemand.Size = new System.Drawing.Size(195, 30);
            this.btnFinalDemand.TabIndex = 5;
            this.btnFinalDemand.Text = "Log Final Demand Sent";
            this.btnFinalDemand.UseVisualStyleBackColor = false;
            this.btnFinalDemand.Click += new System.EventHandler(this.btnFinalDemand_Click);
            // 
            // pnlTemplateRow
            // 
            this.pnlTemplateRow.Controls.Add(this.lblTemplate);
            this.pnlTemplateRow.Controls.Add(this.cmbTemplate);
            this.pnlTemplateRow.Controls.Add(this.btnCopyMessage);
            this.pnlTemplateRow.Controls.Add(this.lblCopyFeedback);
            this.pnlTemplateRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTemplateRow.Location = new System.Drawing.Point(14, 60);
            this.pnlTemplateRow.Name = "pnlTemplateRow";
            this.pnlTemplateRow.Size = new System.Drawing.Size(551, 34);
            this.pnlTemplateRow.TabIndex = 2;
            // 
            // lblTemplate
            // 
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.Location = new System.Drawing.Point(0, 7);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Size = new System.Drawing.Size(121, 17);
            this.lblTemplate.TabIndex = 0;
            this.lblTemplate.Text = "Message Template:";
            // 
            // cmbTemplate
            // 
            this.cmbTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemplate.FormattingEnabled = true;
            this.cmbTemplate.Items.AddRange(new object[] {
            "Auto-Match Account Stage",
            "Friendly Grace-Period Reminder (0% Penalty)",
            "1st Month Overdue Notice (+Penalty Applied)",
            "2nd Month Escalation / Demand Notice",
            "3rd Month Final Pull-Out / Unit Recovery Warning"});
            this.cmbTemplate.Location = new System.Drawing.Point(122, 4);
            this.cmbTemplate.Name = "cmbTemplate";
            this.cmbTemplate.Size = new System.Drawing.Size(285, 23);
            this.cmbTemplate.TabIndex = 1;
            this.cmbTemplate.SelectedIndexChanged += new System.EventHandler(this.cmbTemplate_SelectedIndexChanged);
            // 
            // btnCopyMessage
            // 
            this.btnCopyMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnCopyMessage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyMessage.FlatAppearance.BorderSize = 0;
            this.btnCopyMessage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyMessage.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnCopyMessage.ForeColor = System.Drawing.Color.White;
            this.btnCopyMessage.Location = new System.Drawing.Point(416, 2);
            this.btnCopyMessage.Name = "btnCopyMessage";
            this.btnCopyMessage.Size = new System.Drawing.Size(130, 28);
            this.btnCopyMessage.TabIndex = 2;
            this.btnCopyMessage.Text = "📋 Copy Message";
            this.btnCopyMessage.UseVisualStyleBackColor = false;
            this.btnCopyMessage.Click += new System.EventHandler(this.btnCopyMessage_Click);
            // 
            // lblCopyFeedback
            // 
            this.lblCopyFeedback.AutoSize = true;
            this.lblCopyFeedback.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCopyFeedback.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblCopyFeedback.Location = new System.Drawing.Point(552, 7);
            this.lblCopyFeedback.Name = "lblCopyFeedback";
            this.lblCopyFeedback.Size = new System.Drawing.Size(0, 15);
            this.lblCopyFeedback.TabIndex = 3;
            // 
            // lblContactStrip
            // 
            this.lblContactStrip.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblContactStrip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblContactStrip.Location = new System.Drawing.Point(14, 38);
            this.lblContactStrip.Name = "lblContactStrip";
            this.lblContactStrip.Size = new System.Drawing.Size(551, 22);
            this.lblContactStrip.TabIndex = 1;
            this.lblContactStrip.UseMnemonic = false;
            // 
            // lblCardHead
            // 
            this.lblCardHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardHead.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardHead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblCardHead.Location = new System.Drawing.Point(14, 14);
            this.lblCardHead.Name = "lblCardHead";
            this.lblCardHead.Size = new System.Drawing.Size(551, 24);
            this.lblCardHead.TabIndex = 0;
            this.lblCardHead.Text = "Customer Reminder Composer (Copy & Send) / Notice Log";
            this.lblCardHead.UseMnemonic = false;
            // 
            // cardActions
            // 
            this.cardActions.BackColor = System.Drawing.Color.White;
            this.cardActions.Controls.Add(this.tabActions);
            this.cardActions.Controls.Add(this.lblActionHead);
            this.cardActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardActions.Location = new System.Drawing.Point(595, 0);
            this.cardActions.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardActions.Name = "cardActions";
            this.cardActions.Padding = new System.Windows.Forms.Padding(14);
            this.cardActions.Size = new System.Drawing.Size(579, 323);
            this.cardActions.TabIndex = 1;
            // 
            // tabActions
            // 
            this.tabActions.Controls.Add(this.tabRestructure);
            this.tabActions.Controls.Add(this.tabPullOut);
            this.tabActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabActions.Location = new System.Drawing.Point(14, 40);
            this.tabActions.Name = "tabActions";
            this.tabActions.SelectedIndex = 0;
            this.tabActions.Size = new System.Drawing.Size(551, 269);
            this.tabActions.TabIndex = 1;
            // 
            // tabRestructure
            // 
            this.tabRestructure.BackColor = System.Drawing.Color.White;
            this.tabRestructure.Controls.Add(this.lblPlan);
            this.tabRestructure.Controls.Add(this.cmbNewPlan);
            this.tabRestructure.Controls.Add(this.lblPrincipal);
            this.tabRestructure.Controls.Add(this.nudRemainingPrincipal);
            this.tabRestructure.Controls.Add(this.lblPrincipalHelp);
            this.tabRestructure.Controls.Add(this.lblRestructurePreview);
            this.tabRestructure.Controls.Add(this.btnRestructure);
            this.tabRestructure.Controls.Add(this.lblRestructureTip);
            this.tabRestructure.Location = new System.Drawing.Point(4, 24);
            this.tabRestructure.Name = "tabRestructure";
            this.tabRestructure.Padding = new System.Windows.Forms.Padding(12);
            this.tabRestructure.Size = new System.Drawing.Size(543, 241);
            this.tabRestructure.TabIndex = 0;
            this.tabRestructure.Text = "Restructure Plan";
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(12, 16);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(123, 17);
            this.lblPlan.TabIndex = 0;
            this.lblPlan.Text = "New Payment Term:";
            // 
            // cmbNewPlan
            // 
            this.cmbNewPlan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewPlan.FormattingEnabled = true;
            this.cmbNewPlan.Location = new System.Drawing.Point(175, 13);
            this.cmbNewPlan.Name = "cmbNewPlan";
            this.cmbNewPlan.Size = new System.Drawing.Size(310, 23);
            this.cmbNewPlan.TabIndex = 1;
            this.cmbNewPlan.SelectedIndexChanged += new System.EventHandler(this.cmbNewPlan_SelectedIndexChanged);
            // 
            // lblPrincipal
            // 
            this.lblPrincipal.AutoSize = true;
            this.lblPrincipal.Location = new System.Drawing.Point(12, 54);
            this.lblPrincipal.Name = "lblPrincipal";
            this.lblPrincipal.Size = new System.Drawing.Size(145, 17);
            this.lblPrincipal.TabIndex = 2;
            this.lblPrincipal.Text = "Remaining Principal (₱):";
            // 
            // nudRemainingPrincipal
            // 
            this.nudRemainingPrincipal.DecimalPlaces = 2;
            this.nudRemainingPrincipal.Location = new System.Drawing.Point(175, 51);
            this.nudRemainingPrincipal.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudRemainingPrincipal.Name = "nudRemainingPrincipal";
            this.nudRemainingPrincipal.Size = new System.Drawing.Size(190, 24);
            this.nudRemainingPrincipal.TabIndex = 3;
            this.nudRemainingPrincipal.ThousandsSeparator = true;
            this.nudRemainingPrincipal.ValueChanged += new System.EventHandler(this.nudRemainingPrincipal_ValueChanged);
            // 
            // lblPrincipalHelp
            // 
            this.lblPrincipalHelp.ForeColor = System.Drawing.Color.DimGray;
            this.lblPrincipalHelp.Location = new System.Drawing.Point(12, 84);
            this.lblPrincipalHelp.Name = "lblPrincipalHelp";
            this.lblPrincipalHelp.Size = new System.Drawing.Size(495, 22);
            this.lblPrincipalHelp.TabIndex = 4;
            // 
            // lblRestructurePreview
            // 
            this.lblRestructurePreview.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblRestructurePreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblRestructurePreview.Location = new System.Drawing.Point(12, 114);
            this.lblRestructurePreview.Name = "lblRestructurePreview";
            this.lblRestructurePreview.Size = new System.Drawing.Size(510, 42);
            this.lblRestructurePreview.TabIndex = 5;
            // 
            // btnRestructure
            // 
            this.btnRestructure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnRestructure.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestructure.FlatAppearance.BorderSize = 0;
            this.btnRestructure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestructure.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRestructure.ForeColor = System.Drawing.Color.White;
            this.btnRestructure.Location = new System.Drawing.Point(12, 168);
            this.btnRestructure.Name = "btnRestructure";
            this.btnRestructure.Size = new System.Drawing.Size(300, 36);
            this.btnRestructure.TabIndex = 6;
            this.btnRestructure.Text = "Apply Restructure & Re-compute Schedule";
            this.btnRestructure.UseVisualStyleBackColor = false;
            this.btnRestructure.Click += new System.EventHandler(this.BtnRestructure_Click);
            // 
            // lblRestructureTip
            // 
            this.lblRestructureTip.ForeColor = System.Drawing.Color.DimGray;
            this.lblRestructureTip.Location = new System.Drawing.Point(12, 214);
            this.lblRestructureTip.Name = "lblRestructureTip";
            this.lblRestructureTip.Size = new System.Drawing.Size(500, 34);
            this.lblRestructureTip.TabIndex = 7;
            this.lblRestructureTip.Text = "Note: Enter reason / customer agreement under \'Log Notes\' on the left before rest" +
    "ructuring.";
            // 
            // tabPullOut
            // 
            this.tabPullOut.BackColor = System.Drawing.Color.White;
            this.tabPullOut.Controls.Add(this.lblPullOutEligibility);
            this.tabPullOut.Controls.Add(this.lblRentalSummary);
            this.tabPullOut.Controls.Add(this.lblSerial);
            this.tabPullOut.Controls.Add(this.txtUnitSerial);
            this.tabPullOut.Controls.Add(this.lblResale);
            this.tabPullOut.Controls.Add(this.nudResalePrice);
            this.tabPullOut.Controls.Add(this.lblCondition);
            this.tabPullOut.Controls.Add(this.cmbUnitCondition);
            this.tabPullOut.Controls.Add(this.chkVoluntarySurrender);
            this.tabPullOut.Controls.Add(this.btnRepossess);
            this.tabPullOut.Controls.Add(this.lblPullOutNote);
            this.tabPullOut.Location = new System.Drawing.Point(4, 24);
            this.tabPullOut.Name = "tabPullOut";
            this.tabPullOut.Padding = new System.Windows.Forms.Padding(12);
            this.tabPullOut.Size = new System.Drawing.Size(543, 241);
            this.tabPullOut.TabIndex = 1;
            this.tabPullOut.Text = "Physical AC Recovery";
            // 
            // lblPullOutEligibility
            // 
            this.lblPullOutEligibility.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblPullOutEligibility.Location = new System.Drawing.Point(12, 10);
            this.lblPullOutEligibility.Name = "lblPullOutEligibility";
            this.lblPullOutEligibility.Size = new System.Drawing.Size(520, 22);
            this.lblPullOutEligibility.TabIndex = 0;
            // 
            // lblRentalSummary
            // 
            this.lblRentalSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.lblRentalSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRentalSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblRentalSummary.Location = new System.Drawing.Point(12, 36);
            this.lblRentalSummary.Name = "lblRentalSummary";
            this.lblRentalSummary.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.lblRentalSummary.Size = new System.Drawing.Size(520, 50);
            this.lblRentalSummary.TabIndex = 1;
            // 
            // lblSerial
            // 
            this.lblSerial.AutoSize = true;
            this.lblSerial.Location = new System.Drawing.Point(12, 91);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Size = new System.Drawing.Size(121, 17);
            this.lblSerial.TabIndex = 2;
            this.lblSerial.Text = "Recovered Serial #:";
            // 
            // txtUnitSerial
            // 
            this.txtUnitSerial.Location = new System.Drawing.Point(145, 88);
            this.txtUnitSerial.Name = "txtUnitSerial";
            this.txtUnitSerial.Size = new System.Drawing.Size(175, 24);
            this.txtUnitSerial.TabIndex = 3;
            // 
            // lblResale
            // 
            this.lblResale.AutoSize = true;
            this.lblResale.Location = new System.Drawing.Point(332, 91);
            this.lblResale.Name = "lblResale";
            this.lblResale.Size = new System.Drawing.Size(101, 17);
            this.lblResale.TabIndex = 4;
            this.lblResale.Text = "Resale Price (₱):";
            // 
            // nudResalePrice
            // 
            this.nudResalePrice.DecimalPlaces = 2;
            this.nudResalePrice.Location = new System.Drawing.Point(442, 88);
            this.nudResalePrice.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudResalePrice.Name = "nudResalePrice";
            this.nudResalePrice.Size = new System.Drawing.Size(105, 24);
            this.nudResalePrice.TabIndex = 5;
            this.nudResalePrice.ThousandsSeparator = true;
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(12, 120);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(67, 17);
            this.lblCondition.TabIndex = 6;
            this.lblCondition.Text = "Condition:";
            // 
            // cmbUnitCondition
            // 
            this.cmbUnitCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnitCondition.FormattingEnabled = true;
            this.cmbUnitCondition.Items.AddRange(new object[] {
            "Repossessed / Second-Hand",
            "Repossessed / Needs Repair",
            "Repossessed / Refurbished"});
            this.cmbUnitCondition.Location = new System.Drawing.Point(145, 117);
            this.cmbUnitCondition.Name = "cmbUnitCondition";
            this.cmbUnitCondition.Size = new System.Drawing.Size(225, 23);
            this.cmbUnitCondition.TabIndex = 7;
            this.cmbUnitCondition.SelectedIndexChanged += new System.EventHandler(this.cmbUnitCondition_SelectedIndexChanged);
            // 
            // chkVoluntarySurrender
            // 
            this.chkVoluntarySurrender.AutoSize = true;
            this.chkVoluntarySurrender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.chkVoluntarySurrender.Location = new System.Drawing.Point(12, 152);
            this.chkVoluntarySurrender.Name = "chkVoluntarySurrender";
            this.chkVoluntarySurrender.Size = new System.Drawing.Size(384, 21);
            this.chkVoluntarySurrender.TabIndex = 8;
            this.chkVoluntarySurrender.Text = "Voluntary customer surrender / Admin early pull-out override";
            this.chkVoluntarySurrender.UseVisualStyleBackColor = true;
            this.chkVoluntarySurrender.CheckedChanged += new System.EventHandler(this.chkVoluntarySurrender_CheckedChanged);
            // 
            // btnRepossess
            // 
            this.btnRepossess.BackColor = System.Drawing.Color.Firebrick;
            this.btnRepossess.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRepossess.FlatAppearance.BorderSize = 0;
            this.btnRepossess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepossess.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnRepossess.ForeColor = System.Drawing.Color.White;
            this.btnRepossess.Location = new System.Drawing.Point(12, 184);
            this.btnRepossess.Name = "btnRepossess";
            this.btnRepossess.Size = new System.Drawing.Size(365, 36);
            this.btnRepossess.TabIndex = 9;
            this.btnRepossess.Text = "Confirm Physical Pull-Out and Inventory Return";
            this.btnRepossess.UseVisualStyleBackColor = false;
            this.btnRepossess.Click += new System.EventHandler(this.BtnRepossess_Click);
            // 
            // lblPullOutNote
            // 
            this.lblPullOutNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblPullOutNote.Location = new System.Drawing.Point(12, 226);
            this.lblPullOutNote.Name = "lblPullOutNote";
            this.lblPullOutNote.Size = new System.Drawing.Size(525, 34);
            this.lblPullOutNote.TabIndex = 10;
            this.lblPullOutNote.Text = resources.GetString("lblPullOutNote.Text");
            // 
            // lblActionHead
            // 
            this.lblActionHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActionHead.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblActionHead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblActionHead.Location = new System.Drawing.Point(14, 14);
            this.lblActionHead.Name = "lblActionHead";
            this.lblActionHead.Size = new System.Drawing.Size(551, 26);
            this.lblActionHead.TabIndex = 0;
            this.lblActionHead.Text = "Account Recovery Actions (Administrator)";
            this.lblActionHead.UseMnemonic = false;
            // 
            // FormDelinquencyManagement
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1204, 720);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.MinimumSize = new System.Drawing.Size(1020, 660);
            this.Name = "FormDelinquencyManagement";
            this.Text = "Delinquency, Grace Period & Unit Recovery";
            this.Load += new System.EventHandler(this.FormDelinquencyManagement_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCases)).EndInit();
            this.tlpBottom.ResumeLayout(false);
            this.cardReminder.ResumeLayout(false);
            this.cardReminder.PerformLayout();
            this.pnlNoticeLog.ResumeLayout(false);
            this.pnlNoticeLog.PerformLayout();
            this.pnlTemplateRow.ResumeLayout(false);
            this.pnlTemplateRow.PerformLayout();
            this.cardActions.ResumeLayout(false);
            this.tabActions.ResumeLayout(false);
            this.tabRestructure.ResumeLayout(false);
            this.tabRestructure.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRemainingPrincipal)).EndInit();
            this.tabPullOut.ResumeLayout(false);
            this.tabPullOut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudResalePrice)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
