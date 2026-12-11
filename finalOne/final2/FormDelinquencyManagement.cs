using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace test1
{
    public sealed partial class FormDelinquencyManagement : Form
    {

        private LatePaymentPolicy currentPolicy = new LatePaymentPolicy();
        private int selectedContractId;
        private int selectedCustomerId;
        private bool loading;
        private bool needsVerifiedPrincipal;
        private decimal currentPenaltyBalance;
        private decimal currentBalanceDue;
        private decimal currentPaidSoFar;

        public FormDelinquencyManagement()
        {
            InitializeComponent();
        }

        private void FormDelinquencyManagement_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;

            UiStyleHelper.ApplyCardBorder(pnlTop);
            UiStyleHelper.ApplyCardBorder(cardGrid);
            UiStyleHelper.ApplyCardBorder(cardReminder);
            UiStyleHelper.ApplyCardBorder(cardActions);
            UiStyleHelper.StyleDataGridView(dgvCases);
            LoadPlans();
            LoadCases();
            UpdateActionAvailability();
        }

        private void cmbStageFilter_SelectedIndexChanged(object sender, EventArgs e) => ApplyStageFilter();
        private void btnViewCustomerId_Click(object sender, EventArgs e) => CustomerIdPhotoHelper.ShowCustomerIdByCustomerId(this, selectedCustomerId);
        private void btnRefresh_Click(object sender, EventArgs e) => LoadCases();
        private void cmbTemplate_SelectedIndexChanged(object sender, EventArgs e) => GenerateReminderMessage();
        private void btnCopyMessage_Click(object sender, EventArgs e) => CopyReminderToClipboard();
        private void btnFirstNotice_Click(object sender, EventArgs e) => RecordNotice("First Notice");
        private void btnFinalDemand_Click(object sender, EventArgs e) => RecordNotice("Final Demand");
        private void cmbNewPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRestructurePreview();
            UpdateActionAvailability();
        }
        private void nudRemainingPrincipal_ValueChanged(object sender, EventArgs e) => UpdateRestructurePreview();
        private void cmbUnitCondition_SelectedIndexChanged(object sender, EventArgs e) => UpdateActionAvailability();
        private void chkVoluntarySurrender_CheckedChanged(object sender, EventArgs e) => UpdateActionAvailability();

        private void BuildLayout()
        {
            // Top bar
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 90;
            pnlTop.BackColor = Color.White;
            pnlTop.Padding = new Padding(16, 10, 16, 10);
            UiStyleHelper.ApplyCardBorder(pnlTop);

            lblTitle.Text = "Delinquency, Grace Period & AC Pull-Out Recovery";
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = UiStyleHelper.BrandBlue;
            lblTitle.Location = new Point(16, 8);
            lblTitle.AutoSize = true;
            lblTitle.UseMnemonic = false;

            lblPolicyBanner.Location = new Point(16, 36);
            lblPolicyBanner.Size = new Size(760, 20);
            lblPolicyBanner.ForeColor = Color.DimGray;
            lblPolicyBanner.UseMnemonic = false;

            Label lblFilter = new Label { Text = "Stage Filter:", Location = new Point(16, 60), AutoSize = true };
            cmbStageFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStageFilter.Items.AddRange(new object[]
            {
                "All Delinquent / Overdue",
                "Grace Period (No Penalty Yet)",
                "Month 1 Overdue (Tier 1)",
                "Month 2 Overdue (Tier 2)",
                "Month 3+ Pull-Out Eligible"
            });
            cmbStageFilter.SelectedIndex = 0;
            cmbStageFilter.Location = new Point(100, 57);
            cmbStageFilter.Width = 240;
            cmbStageFilter.SelectedIndexChanged += (s, e) => ApplyStageFilter();

            btnViewCustomerId.Text = "🪪 View Customer ID";
            btnViewCustomerId.Size = new Size(165, 32);
            btnViewCustomerId.Location = new Point(880, 26);
            btnViewCustomerId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewCustomerId.BackColor = UiStyleHelper.BrandBlue;
            btnViewCustomerId.ForeColor = Color.White;
            btnViewCustomerId.FlatStyle = FlatStyle.Flat;
            btnViewCustomerId.FlatAppearance.BorderSize = 0;
            btnViewCustomerId.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnViewCustomerId.Cursor = Cursors.Hand;
            btnViewCustomerId.Click += (s, e) => CustomerIdPhotoHelper.ShowCustomerIdByCustomerId(this, selectedCustomerId);

            btnRefresh.Text = "🔄 Refresh";
            btnRefresh.Size = new Size(115, 32);
            btnRefresh.Location = new Point(1055, 26);
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(235, 242, 252);
            btnRefresh.ForeColor = UiStyleHelper.BrandBlue;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += (s, e) => LoadCases();

            pnlTop.Controls.AddRange(new Control[]
            {
                lblTitle, lblPolicyBanner, lblFilter, cmbStageFilter, btnViewCustomerId, btnRefresh
            });

            // Center layout container (top grid + summary bar + bottom 2 cards)
            Panel pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 10, 12, 12),
                BackColor = Color.FromArgb(240, 244, 250)
            };

            TableLayoutPanel tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 43F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 57F));

            // Grid Card
            Panel cardGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
            UiStyleHelper.ApplyCardBorder(cardGrid);
            dgvCases.Dock = DockStyle.Fill;
            dgvCases.ReadOnly = true;
            dgvCases.AllowUserToAddRows = false;
            dgvCases.AllowUserToDeleteRows = false;
            dgvCases.MultiSelect = false;
            dgvCases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCases.SelectionChanged += Grid_SelectionChanged;
            dgvCases.CellFormatting += DgvCases_CellFormatting;
            UiStyleHelper.StyleDataGridView(dgvCases);
            cardGrid.Controls.Add(dgvCases);

            // Summary strip
            lblSummaryBar.Dock = DockStyle.Fill;
            lblSummaryBar.TextAlign = ContentAlignment.MiddleLeft;
            lblSummaryBar.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            lblSummaryBar.ForeColor = UiStyleHelper.BrandBlue;
            lblSummaryBar.Padding = new Padding(4, 2, 4, 2);

            // Bottom split: Left (Reminder Composer) | Right (Restructure & Pull-Out Tabs)
            TableLayoutPanel tlpBottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            BuildReminderCard();
            BuildActionsCard();

            tlpBottom.Controls.Add(cardReminder, 0, 0);
            tlpBottom.Controls.Add(cardActions, 1, 0);

            tlpMain.Controls.Add(cardGrid, 0, 0);
            tlpMain.Controls.Add(lblSummaryBar, 0, 1);
            tlpMain.Controls.Add(tlpBottom, 0, 2);

            pnlBody.Controls.Add(tlpMain);
            Controls.Add(pnlBody);
            Controls.Add(pnlTop);

            UpdateActionAvailability();
        }

        private void BuildReminderCard()
        {
            cardReminder.Dock = DockStyle.Fill;
            cardReminder.BackColor = Color.White;
            cardReminder.Padding = new Padding(14);
            cardReminder.Margin = new Padding(0, 0, 8, 0);
            UiStyleHelper.ApplyCardBorder(cardReminder);

            Label lblCardHead = new Label
            {
                Text = "Customer Reminder Composer (Copy & Send) / Notice Log",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = UiStyleHelper.BrandBlue,
                UseMnemonic = false
            };

            lblContactStrip.Dock = DockStyle.Top;
            lblContactStrip.Height = 22;
            lblContactStrip.ForeColor = Color.FromArgb(51, 65, 85);
            lblContactStrip.UseMnemonic = false;

            Panel pnlTemplateRow = new Panel { Dock = DockStyle.Top, Height = 34 };
            Label lblTpl = new Label { Text = "Message Template:", Location = new Point(0, 7), AutoSize = true };
            cmbTemplate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTemplate.Items.AddRange(new object[]
            {
                "Auto-Match Account Stage",
                "Friendly Grace-Period Reminder (0% Penalty)",
                "1st Month Overdue Notice (+Penalty Applied)",
                "2nd Month Escalation / Demand Notice",
                "3rd Month Final Pull-Out / Unit Recovery Warning"
            });
            cmbTemplate.SelectedIndex = 0;
            cmbTemplate.Location = new Point(122, 4);
            cmbTemplate.Width = 285;
            cmbTemplate.SelectedIndexChanged += (s, e) => GenerateReminderMessage();

            btnCopyMessage.Text = "📋 Copy Message";
            btnCopyMessage.Size = new Size(130, 28);
            btnCopyMessage.Location = new Point(416, 2);
            btnCopyMessage.BackColor = UiStyleHelper.BrandBlue;
            btnCopyMessage.ForeColor = Color.White;
            btnCopyMessage.FlatStyle = FlatStyle.Flat;
            btnCopyMessage.FlatAppearance.BorderSize = 0;
            btnCopyMessage.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btnCopyMessage.Cursor = Cursors.Hand;
            btnCopyMessage.Click += (s, e) => CopyReminderToClipboard();

            lblCopyFeedback.Location = new Point(552, 7);
            lblCopyFeedback.AutoSize = true;
            lblCopyFeedback.ForeColor = Color.FromArgb(21, 128, 61);
            lblCopyFeedback.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            pnlTemplateRow.Controls.AddRange(new Control[] { lblTpl, cmbTemplate, btnCopyMessage, lblCopyFeedback });

            txtReminderMessage.Dock = DockStyle.Fill;
            txtReminderMessage.Multiline = true;
            txtReminderMessage.ScrollBars = ScrollBars.Vertical;
            txtReminderMessage.Font = new Font("Segoe UI", 9.25F);
            txtReminderMessage.BackColor = Color.FromArgb(248, 250, 252);

            Panel pnlNoticeLog = new Panel { Dock = DockStyle.Bottom, Height = 74, Padding = new Padding(0, 8, 0, 0) };
            Label lblNote = new Label { Text = "Log Notes:", Location = new Point(0, 12), AutoSize = true };
            txtNotes.Location = new Point(74, 9);
            txtNotes.Width = 310;
            txtNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNotes.MaxLength = 500;

            Label lblVia = new Label { Text = "Via:", Location = new Point(392, 12), Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true };
            cmbDeliveryMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDeliveryMethod.Items.AddRange(new object[] { "SMS", "Email", "Phone Call", "In Person", "Registered Mail" });
            cmbDeliveryMethod.SelectedItem = "SMS";
            cmbDeliveryMethod.Location = new Point(422, 9);
            cmbDeliveryMethod.Width = 128;
            cmbDeliveryMethod.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnFirstNotice.Text = "Log 1st Notice Sent";
            btnFirstNotice.Size = new Size(175, 30);
            btnFirstNotice.Location = new Point(0, 40);
            btnFirstNotice.BackColor = Color.FromArgb(235, 242, 252);
            btnFirstNotice.ForeColor = UiStyleHelper.BrandBlue;
            btnFirstNotice.FlatStyle = FlatStyle.Flat;
            btnFirstNotice.Cursor = Cursors.Hand;
            btnFirstNotice.Click += (s, e) => RecordNotice("First Notice");

            btnFinalDemand.Text = "Log Final Demand Sent";
            btnFinalDemand.Size = new Size(195, 30);
            btnFinalDemand.Location = new Point(185, 40);
            btnFinalDemand.BackColor = Color.FromArgb(254, 242, 242);
            btnFinalDemand.ForeColor = Color.Firebrick;
            btnFinalDemand.FlatStyle = FlatStyle.Flat;
            btnFinalDemand.Cursor = Cursors.Hand;
            btnFinalDemand.Click += (s, e) => RecordNotice("Final Demand");

            pnlNoticeLog.Controls.AddRange(new Control[]
            {
                lblNote, txtNotes, lblVia, cmbDeliveryMethod, btnFirstNotice, btnFinalDemand
            });

            cardReminder.Controls.Add(txtReminderMessage);
            cardReminder.Controls.Add(pnlNoticeLog);
            cardReminder.Controls.Add(pnlTemplateRow);
            cardReminder.Controls.Add(lblContactStrip);
            cardReminder.Controls.Add(lblCardHead);
        }

        private void BuildActionsCard()
        {
            cardActions.Dock = DockStyle.Fill;
            cardActions.BackColor = Color.White;
            cardActions.Padding = new Padding(14);
            cardActions.Margin = new Padding(8, 0, 0, 0);
            UiStyleHelper.ApplyCardBorder(cardActions);

            Label lblActionHead = new Label
            {
                Text = "Account Recovery Actions (Administrator)",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = UiStyleHelper.BrandBlue,
                UseMnemonic = false
            };

            tabActions.Dock = DockStyle.Fill;

            // Tab 1: Restructure Balance
            TabPage tabRestructure = new TabPage("Restructure Plan") { BackColor = Color.White, Padding = new Padding(12) };
            Label lPlan = new Label { Text = "New Payment Term:", Location = new Point(12, 16), AutoSize = true };
            cmbNewPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNewPlan.Location = new Point(175, 13);
            cmbNewPlan.Width = 310;
            cmbNewPlan.SelectedIndexChanged += (s, e) =>
            {
                UpdateRestructurePreview();
                UpdateActionAvailability();
            };

            Label lPrin = new Label { Text = "Remaining Principal (₱):", Location = new Point(12, 54), AutoSize = true };
            nudRemainingPrincipal.DecimalPlaces = 2;
            nudRemainingPrincipal.Maximum = 100000000;
            nudRemainingPrincipal.ThousandsSeparator = true;
            nudRemainingPrincipal.Location = new Point(175, 51);
            nudRemainingPrincipal.Width = 190;
            nudRemainingPrincipal.ValueChanged += (s, e) => UpdateRestructurePreview();

            lblPrincipalHelp.Location = new Point(12, 84);
            lblPrincipalHelp.Size = new Size(495, 22);
            lblPrincipalHelp.ForeColor = Color.DimGray;

            lblRestructurePreview.Location = new Point(12, 114);
            lblRestructurePreview.Size = new Size(510, 42);
            lblRestructurePreview.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            lblRestructurePreview.ForeColor = UiStyleHelper.BrandBlue;

            btnRestructure.Text = "Apply Restructure & Re-compute Schedule";
            btnRestructure.Size = new Size(300, 36);
            btnRestructure.Location = new Point(12, 168);
            btnRestructure.BackColor = UiStyleHelper.BrandBlue;
            btnRestructure.ForeColor = Color.White;
            btnRestructure.FlatStyle = FlatStyle.Flat;
            btnRestructure.FlatAppearance.BorderSize = 0;
            btnRestructure.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnRestructure.Cursor = Cursors.Hand;
            btnRestructure.Click += BtnRestructure_Click;

            Label lblRestructureTip = new Label
            {
                Text = "Note: Enter reason / customer agreement under 'Log Notes' on the left before restructuring.",
                Location = new Point(12, 214),
                Size = new Size(500, 34),
                ForeColor = Color.DimGray
            };

            tabRestructure.Controls.AddRange(new Control[]
            {
                lPlan, cmbNewPlan, lPrin, nudRemainingPrincipal, lblPrincipalHelp, lblRestructurePreview, btnRestructure, lblRestructureTip
            });

            // Tab 2: Physical AC recovery after the configured overdue threshold.
            TabPage tabPullOut = new TabPage("Physical AC Recovery") { BackColor = Color.White, Padding = new Padding(12) };

            lblPullOutEligibility.Location = new Point(12, 10);
            lblPullOutEligibility.Size = new Size(520, 22);
            lblPullOutEligibility.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

            lblRentalSummary.Location = new Point(12, 36);
            lblRentalSummary.Size = new Size(520, 38);
            lblRentalSummary.BackColor = Color.FromArgb(248, 250, 252);
            lblRentalSummary.BorderStyle = BorderStyle.FixedSingle;
            lblRentalSummary.Padding = new Padding(6, 4, 6, 4);
            lblRentalSummary.ForeColor = Color.FromArgb(30, 41, 59);

            Label lSerial = new Label { Text = "Recovered Serial #:", Location = new Point(12, 86), AutoSize = true };
            txtUnitSerial.Location = new Point(145, 83);
            txtUnitSerial.Width = 175;

            Label lCond = new Label { Text = "Condition:", Location = new Point(12, 120), AutoSize = true };
            cmbUnitCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnitCondition.Items.AddRange(new object[] { "Repossessed / Second-Hand", "Repossessed / Needs Repair", "Repossessed / Refurbished" });
            cmbUnitCondition.SelectedIndex = 0;
            cmbUnitCondition.Location = new Point(145, 117);
            cmbUnitCondition.Width = 225;
            cmbUnitCondition.SelectedIndexChanged += (s, e) => UpdateActionAvailability();

            Label lResale = new Label { Text = "Resale Price (₱):", Location = new Point(332, 86), AutoSize = true };
            nudResalePrice.DecimalPlaces = 2;
            nudResalePrice.Maximum = 100000000;
            nudResalePrice.ThousandsSeparator = true;
            nudResalePrice.Location = new Point(442, 83);
            nudResalePrice.Width = 105;

            chkVoluntarySurrender.Text = "Voluntary customer surrender / Admin early pull-out override";
            chkVoluntarySurrender.AutoSize = true;
            chkVoluntarySurrender.Location = new Point(12, 152);
            chkVoluntarySurrender.ForeColor = Color.FromArgb(51, 65, 85);
            chkVoluntarySurrender.CheckedChanged += (s, e) => UpdateActionAvailability();

            btnRepossess.Text = "Confirm Physical Pull-Out & Inventory Return";
            btnRepossess.Size = new Size(365, 36);
            btnRepossess.Location = new Point(12, 184);
            btnRepossess.BackColor = Color.Firebrick;
            btnRepossess.ForeColor = Color.White;
            btnRepossess.FlatStyle = FlatStyle.Flat;
            btnRepossess.FlatAppearance.BorderSize = 0;
            btnRepossess.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            btnRepossess.Cursor = Cursors.Hand;
            btnRepossess.Click += BtnRepossess_Click;

            Label lblPullOutNote = new Label
            {
                Text = "Confirm only after the unit is physically recovered and the approved agreement/process is followed. Past payments remain in the ledger; this action records the unpaid schedule balance as written off and returns the unit to inventory.",
                Location = new Point(12, 226),
                Size = new Size(525, 34),
                ForeColor = Color.DimGray
            };

            tabPullOut.Controls.AddRange(new Control[]
            {
                lblPullOutEligibility, lblRentalSummary,
                lSerial, txtUnitSerial, lResale, nudResalePrice,
                lCond, cmbUnitCondition, chkVoluntarySurrender,
                btnRepossess, lblPullOutNote
            });

            tabActions.TabPages.Add(tabRestructure);
            tabActions.TabPages.Add(tabPullOut);

            cardActions.Controls.Add(tabActions);
            cardActions.Controls.Add(lblActionHead);
        }

        private void LoadPlans()
        {
            cmbNewPlan.Items.Clear();
            foreach (InstallmentPlanInfo plan in DatabaseHelper.GetActiveInstallmentPlans())
            {
                if (plan.PlanID > 0)
                    cmbNewPlan.Items.Add(plan);
            }
            if (cmbNewPlan.Items.Count > 0)
                cmbNewPlan.SelectedIndex = 0;
        }

        private void LoadCases()
        {
            loading = true;
            try
            {
                DatabaseHelper.RefreshDelinquencyStatus();
                currentPolicy = DatabaseHelper.GetLatePaymentPolicy();

                string month1Rate = currentPolicy.PenaltyType == "Fixed"
                    ? $"₱{currentPolicy.Month1PenaltyPercent:N2}"
                    : $"{currentPolicy.Month1PenaltyPercent:0.##}%";
                string month2Rate = currentPolicy.PenaltyType == "Fixed"
                    ? $"₱{currentPolicy.Month2PenaltyPercent:N2}"
                    : $"{currentPolicy.Month2PenaltyPercent:0.##}%";
                lblPolicyBanner.Text = $"Active Policy: {currentPolicy.GracePeriodDays} day(s) grace (0%)  •  Tier 1: {month1Rate}  •  Tier 2 (30+ days): {month2Rate}  •  Month {currentPolicy.PullOutEligibleMonths}+: Pull-Out Review Eligible";

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT c.ContractID,
                                          cust.CustomerID,
                                          cust.FullName AS Customer,
                                          cust.ContactNumber,
                                          ISNULL(cust.Email, '') AS Email,
                                          inv.Brand + ' ' + inv.Model AS Product,
                                          c.ContractStatus,
                                          c.InstallationStatus,
                                          CASE
                                              WHEN delinquency.UnpaidInstallments >= @PullOutMonths OR delinquency.DaysPastDue >= ((@PullOutMonths - 1) * 30)
                                                  THEN 'Month 3+ Pull-Out Eligible'
                                              WHEN delinquency.DaysPastDue >= 30 OR delinquency.UnpaidInstallments >= 2
                                                  THEN 'Month 2 Overdue (Tier 2)'
                                              WHEN delinquency.DaysPastDue > @GraceDays
                                                  THEN 'Month 1 Overdue (Tier 1)'
                                              ELSE 'Grace Period (0%)'
                                          END AS DelinquencyStage,
                                          delinquency.UnpaidInstallments,
                                          delinquency.OldestOverdueDate,
                                          delinquency.DaysPastDue,
                                          delinquency.PenaltyBalance,
                                          ISNULL(paid.TotalPaid, 0) AS PreviousPaid,
                                          delinquency.BalanceDue,
                                          notices.FirstNoticeDate,
                                          notices.FinalDemandDate,
                                          c.FinancedPrincipal,
                                          c.OriginalInterestRate
                                   FROM dbo.SalesContracts c
                                   INNER JOIN dbo.Customers cust ON cust.CustomerID = c.CustomerID
                                   INNER JOIN dbo.Inventory inv ON inv.ItemID = c.ItemID
                                   OUTER APPLY
                                   (
                                       SELECT COUNT(CASE WHEN s.DueDate < CAST(GETDATE() AS DATE)
                                                          AND s.AmountDue + s.PenaltyAmount > s.AmountPaid THEN 1 END) AS UnpaidInstallments,
                                              MIN(CASE WHEN s.DueDate < CAST(GETDATE() AS DATE)
                                                        AND s.AmountDue + s.PenaltyAmount > s.AmountPaid THEN s.DueDate END) AS OldestOverdueDate,
                                              CASE WHEN MIN(CASE WHEN s.DueDate < CAST(GETDATE() AS DATE)
                                                                  AND s.AmountDue + s.PenaltyAmount > s.AmountPaid THEN s.DueDate END) IS NULL
                                                   THEN 0
                                                   ELSE DATEDIFF(DAY,
                                                       MIN(CASE WHEN s.DueDate < CAST(GETDATE() AS DATE)
                                                                 AND s.AmountDue + s.PenaltyAmount > s.AmountPaid THEN s.DueDate END),
                                                       CAST(GETDATE() AS DATE))
                                              END AS DaysPastDue,
                                              COALESCE(SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                                THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid ELSE 0 END), 0) AS BalanceDue,
                                              COALESCE(SUM(CASE WHEN s.PenaltyAmount > CASE WHEN s.AmountPaid > s.AmountDue
                                                                                         THEN s.AmountPaid - s.AmountDue ELSE 0 END
                                                                THEN s.PenaltyAmount - CASE WHEN s.AmountPaid > s.AmountDue
                                                                                           THEN s.AmountPaid - s.AmountDue ELSE 0 END ELSE 0 END), 0) AS PenaltyBalance
                                       FROM dbo.InstallmentSchedule s
                                       WHERE s.ContractID = c.ContractID
                                         AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                                   ) delinquency
                                   OUTER APPLY
                                   (
                                       SELECT COALESCE(SUM(CASE WHEN pt.Amount > 0 THEN pt.Amount ELSE 0 END), 0) AS TotalPaid
                                       FROM dbo.PaymentTransactions pt
                                       WHERE pt.ContractID = c.ContractID AND pt.IsVoided = 0
                                   ) paid
                                   OUTER APPLY
                                   (
                                       SELECT MAX(CASE WHEN n.NoticeType = 'First Notice' THEN n.NoticeDate END) AS FirstNoticeDate,
                                              MAX(CASE WHEN n.NoticeType = 'Final Demand' THEN n.NoticeDate END) AS FinalDemandDate
                                       FROM dbo.ContractNotices n WHERE n.ContractID = c.ContractID
                                   ) notices
                                   WHERE c.ContractStatus IN ('Active', 'Active - Delinquent')
                                     AND (delinquency.UnpaidInstallments > 0 OR c.ContractStatus = 'Active - Delinquent')
                                   ORDER BY delinquency.OldestOverdueDate ASC, c.ContractID DESC";

                    DataTable table = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@GraceDays", currentPolicy.GracePeriodDays);
                        cmd.Parameters.AddWithValue("@PullOutMonths", currentPolicy.PullOutEligibleMonths);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                            adapter.Fill(table);
                    }
                    dgvCases.DataSource = table;
                    ConfigureGridColumns();
                    ApplyStageFilter();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load delinquency cases: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                loading = false;
            }

            if (dgvCases.Rows.Count > 0)
            {
                dgvCases.ClearSelection();
                dgvCases.Rows[0].Selected = true;
                dgvCases.CurrentCell = dgvCases.Rows[0].Cells["ContractID"];
                Grid_SelectionChanged(dgvCases, EventArgs.Empty);
            }
            else
            {
                ClearSelectionDisplay();
            }
        }

        private void ApplyStageFilter()
        {
            if (!(dgvCases.DataSource is DataTable dt)) return;
            int idx = cmbStageFilter.SelectedIndex;
            string filter = "";
            if (idx == 1) filter = "DelinquencyStage LIKE 'Grace Period%'";
            else if (idx == 2) filter = "DelinquencyStage LIKE 'Month 1%'";
            else if (idx == 3) filter = "DelinquencyStage LIKE 'Month 2%'";
            else if (idx == 4) filter = "DelinquencyStage LIKE 'Month 3%'";
            dt.DefaultView.RowFilter = filter;
        }

        private void ClearSelectionDisplay()
        {
            selectedContractId = 0;
            selectedCustomerId = 0;
            currentPenaltyBalance = 0m;
            currentBalanceDue = 0m;
            currentPaidSoFar = 0m;
            lblSummaryBar.Text = "No delinquent or past-due accounts match the current filter.";
            lblContactStrip.Text = "Select an account above to generate a customer reminder.";
            txtReminderMessage.Clear();
            lblRentalSummary.Text = "Select an account to view prior payments & write-off summary.";
            lblPullOutEligibility.Text = "";
            lblRestructurePreview.Text = "";
            UpdateActionAvailability();
        }

        private void ConfigureGridColumns()
        {
            string[] hiddenColumns = { "CustomerID", "FinancedPrincipal", "OriginalInterestRate", "ContractStatus" };
            foreach (string column in hiddenColumns)
            {
                if (dgvCases.Columns.Contains(column)) dgvCases.Columns[column].Visible = false;
            }
            if (dgvCases.Columns.Contains("ContractID")) { dgvCases.Columns["ContractID"].HeaderText = "Contract #"; dgvCases.Columns["ContractID"].FillWeight = 55; }
            if (dgvCases.Columns.Contains("Customer")) { dgvCases.Columns["Customer"].HeaderText = "Customer"; dgvCases.Columns["Customer"].FillWeight = 110; }
            if (dgvCases.Columns.Contains("ContactNumber")) { dgvCases.Columns["ContactNumber"].HeaderText = "Phone #"; dgvCases.Columns["ContactNumber"].FillWeight = 85; }
            if (dgvCases.Columns.Contains("Email")) { dgvCases.Columns["Email"].HeaderText = "Email"; dgvCases.Columns["Email"].FillWeight = 105; }
            if (dgvCases.Columns.Contains("Product")) { dgvCases.Columns["Product"].HeaderText = "AC Unit"; dgvCases.Columns["Product"].FillWeight = 120; }
            if (dgvCases.Columns.Contains("InstallationStatus")) { dgvCases.Columns["InstallationStatus"].HeaderText = "Unit Status"; dgvCases.Columns["InstallationStatus"].FillWeight = 80; }
            if (dgvCases.Columns.Contains("DelinquencyStage")) { dgvCases.Columns["DelinquencyStage"].HeaderText = "Stage / Tier"; dgvCases.Columns["DelinquencyStage"].FillWeight = 125; }
            if (dgvCases.Columns.Contains("UnpaidInstallments")) { dgvCases.Columns["UnpaidInstallments"].HeaderText = "Overdue Mos."; dgvCases.Columns["UnpaidInstallments"].FillWeight = 60; }
            if (dgvCases.Columns.Contains("OldestOverdueDate")) { dgvCases.Columns["OldestOverdueDate"].HeaderText = "Oldest Due"; dgvCases.Columns["OldestOverdueDate"].DefaultCellStyle.Format = "MMM dd, yyyy"; dgvCases.Columns["OldestOverdueDate"].FillWeight = 80; }
            if (dgvCases.Columns.Contains("DaysPastDue")) { dgvCases.Columns["DaysPastDue"].HeaderText = "Days Late"; dgvCases.Columns["DaysPastDue"].FillWeight = 55; }
            if (dgvCases.Columns.Contains("PenaltyBalance")) { dgvCases.Columns["PenaltyBalance"].HeaderText = "Penalties"; dgvCases.Columns["PenaltyBalance"].DefaultCellStyle.Format = "₱#,##0.00"; dgvCases.Columns["PenaltyBalance"].FillWeight = 75; }
            if (dgvCases.Columns.Contains("PreviousPaid")) { dgvCases.Columns["PreviousPaid"].HeaderText = "Paid So Far"; dgvCases.Columns["PreviousPaid"].DefaultCellStyle.Format = "₱#,##0.00"; dgvCases.Columns["PreviousPaid"].FillWeight = 80; }
            if (dgvCases.Columns.Contains("BalanceDue")) { dgvCases.Columns["BalanceDue"].HeaderText = "Balance Due"; dgvCases.Columns["BalanceDue"].DefaultCellStyle.Format = "₱#,##0.00"; dgvCases.Columns["BalanceDue"].FillWeight = 85; }
            if (dgvCases.Columns.Contains("FirstNoticeDate")) { dgvCases.Columns["FirstNoticeDate"].HeaderText = "1st Notice"; dgvCases.Columns["FirstNoticeDate"].DefaultCellStyle.Format = "MMM dd, yyyy"; dgvCases.Columns["FirstNoticeDate"].FillWeight = 75; }
            if (dgvCases.Columns.Contains("FinalDemandDate")) { dgvCases.Columns["FinalDemandDate"].HeaderText = "Final Demand"; dgvCases.Columns["FinalDemandDate"].DefaultCellStyle.Format = "MMM dd, yyyy"; dgvCases.Columns["FinalDemandDate"].FillWeight = 75; }
        }

        private void DgvCases_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvCases.Columns.Contains("DelinquencyStage")) return;
            if (dgvCases.Columns[e.ColumnIndex].Name != "DelinquencyStage") return;

            string stage = e.Value?.ToString() ?? "";
            if (stage.StartsWith("Month 3"))
            {
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.Font = new Font(dgvCases.Font, FontStyle.Bold);
            }
            else if (stage.StartsWith("Month 2"))
            {
                e.CellStyle.ForeColor = Color.FromArgb(194, 65, 12);
                e.CellStyle.BackColor = Color.FromArgb(255, 237, 213);
                e.CellStyle.Font = new Font(dgvCases.Font, FontStyle.Bold);
            }
            else if (stage.StartsWith("Month 1"))
            {
                e.CellStyle.ForeColor = Color.FromArgb(161, 98, 7);
                e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
                e.CellStyle.Font = new Font(dgvCases.Font, FontStyle.Bold);
            }
            else
            {
                e.CellStyle.ForeColor = Color.FromArgb(29, 78, 216);
                e.CellStyle.BackColor = Color.FromArgb(239, 246, 255);
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (loading || dgvCases.CurrentRow == null) return;
            try
            {
                DataGridViewRow r = dgvCases.CurrentRow;
                selectedContractId = Convert.ToInt32(r.Cells["ContractID"].Value);
                selectedCustomerId = Convert.ToInt32(r.Cells["CustomerID"].Value);

                string customer = r.Cells["Customer"].Value?.ToString() ?? "";
                string phone = r.Cells["ContactNumber"].Value?.ToString() ?? "";
                string email = r.Cells["Email"].Value?.ToString() ?? "";
                string stage = r.Cells["DelinquencyStage"].Value?.ToString() ?? "";
                int missed = Convert.ToInt32(r.Cells["UnpaidInstallments"].Value);
                int daysPastDue = Convert.ToInt32(r.Cells["DaysPastDue"].Value);
                currentPenaltyBalance = Convert.ToDecimal(r.Cells["PenaltyBalance"].Value);
                currentPaidSoFar = Convert.ToDecimal(r.Cells["PreviousPaid"].Value);
                currentBalanceDue = Convert.ToDecimal(r.Cells["BalanceDue"].Value);

                string firstNotice = r.Cells["FirstNoticeDate"].Value == DBNull.Value
                    ? "Not sent"
                    : Convert.ToDateTime(r.Cells["FirstNoticeDate"].Value).ToString("MMM dd");
                string finalDemand = r.Cells["FinalDemandDate"].Value == DBNull.Value
                    ? "Not sent"
                    : Convert.ToDateTime(r.Cells["FinalDemandDate"].Value).ToString("MMM dd");

                lblSummaryBar.Text = $"Contract #{selectedContractId} — {customer}  |  {stage}  |  {missed} overdue mo(s), {daysPastDue}d late  |  Penalties: ₱{currentPenaltyBalance:N2}  |  Balance: ₱{currentBalanceDue:N2}  |  Notices: 1st ({firstNotice}), Final ({finalDemand})";

                string emailDisplay = string.IsNullOrWhiteSpace(email) ? "(No email on file)" : email;
                lblContactStrip.Text = $"Phone: {phone}   |   Email: {emailDisplay}";

                lblRentalSummary.Text = $"Previous payments retained in ledger: ₱{currentPaidSoFar:N2}\r\nOutstanding scheduled balance recorded as written off: ₱{currentBalanceDue:N2}";

                bool meetsThreshold = missed >= currentPolicy.PullOutEligibleMonths || daysPastDue >= ((currentPolicy.PullOutEligibleMonths - 1) * 30);
                bool installed = r.Cells["InstallationStatus"].Value?.ToString() == "Installed";
                if (!installed)
                {
                    lblPullOutEligibility.ForeColor = Color.DarkOrange;
                    lblPullOutEligibility.Text = "Unit Status: Pending Installation (Cancel order instead or confirm installation first).";
                }
                else if (meetsThreshold)
                {
                    lblPullOutEligibility.ForeColor = Color.Firebrick;
                    lblPullOutEligibility.Text = $"Status: Month {currentPolicy.PullOutEligibleMonths}+ threshold reached; admin review only, no automatic recovery.";
                }
                else
                {
                    lblPullOutEligibility.ForeColor = Color.DimGray;
                    lblPullOutEligibility.Text = $"Status: Below Month {currentPolicy.PullOutEligibleMonths} threshold ({daysPastDue}d late). Check Voluntary Surrender for early pull-out.";
                }

                LoadPrincipalEstimate(selectedContractId);
                GenerateReminderMessage();
                UpdateRestructurePreview();
                UpdateActionAvailability();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not inspect the selected contract: " + ex.Message, "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateReminderMessage()
        {
            if (selectedContractId <= 0 || dgvCases.CurrentRow == null)
            {
                txtReminderMessage.Clear();
                return;
            }

            DataGridViewRow r = dgvCases.CurrentRow;
            string customer = r.Cells["Customer"].Value?.ToString() ?? "Valued Customer";
            string product = r.Cells["Product"].Value?.ToString() ?? "Airconditioning Unit";
            string stage = r.Cells["DelinquencyStage"].Value?.ToString() ?? "";
            int missed = Convert.ToInt32(r.Cells["UnpaidInstallments"].Value);
            int daysLate = Convert.ToInt32(r.Cells["DaysPastDue"].Value);
            string oldestDue = r.Cells["OldestOverdueDate"].Value == DBNull.Value
                ? "Due Date"
                : Convert.ToDateTime(r.Cells["OldestOverdueDate"].Value).ToString("MMM dd, yyyy");

            CompanyInfo company = DatabaseHelper.GetCompanyInfo();
            string coName = string.IsNullOrWhiteSpace(company.CompanyName) ? "Collaine Airconditioning Services" : company.CompanyName;
            string coTel = string.IsNullOrWhiteSpace(company.CompanyContact) ? "" : $" ({company.CompanyContact})";
            string month1PenaltyLabel = currentPolicy.PenaltyType == "Fixed"
                ? $"₱{currentPolicy.Month1PenaltyPercent:N2}"
                : $"{currentPolicy.Month1PenaltyPercent:0.##}%";
            string month2PenaltyLabel = currentPolicy.PenaltyType == "Fixed"
                ? $"₱{currentPolicy.Month2PenaltyPercent:N2}"
                : $"{currentPolicy.Month2PenaltyPercent:0.##}%";

            int tplIdx = cmbTemplate.SelectedIndex;
            if (tplIdx == 0)
            {
                if (stage.StartsWith("Month 3")) tplIdx = 4;
                else if (stage.StartsWith("Month 2")) tplIdx = 3;
                else if (stage.StartsWith("Month 1")) tplIdx = 2;
                else tplIdx = 1;
            }

            if (tplIdx == 1)
            {
                string stageMessage = stage.StartsWith("Grace Period")
                    ? $"The installment due {oldestDue} is within the {currentPolicy.GracePeriodDays}-day grace period; no late penalty currently applies. After grace, the configured first-tier charge is {month1PenaltyLabel} of the unpaid installment."
                    : $"The installment due {oldestDue} is {daysLate} day(s) past due. Current penalties on the account are ₱{currentPenaltyBalance:N2}.";
                txtReminderMessage.Text =
                    $"Good day {customer}! This is a friendly reminder from {coName}{coTel} regarding Contract #{selectedContractId} ({product}).\r\n" +
                    $"{stageMessage}\r\n" +
                    $"Current remaining contract balance: ₱{currentBalanceDue:N2}.\r\n" +
                    $"Please contact us if you need to discuss your payment. Thank you!";
            }
            else if (tplIdx == 2)
            {
                txtReminderMessage.Text =
                    $"Notice of Past-Due Account — {coName}{coTel}\r\n" +
                    $"Dear {customer}, your installment Contract #{selectedContractId} ({product}) is now {daysLate} day(s) past due (since {oldestDue}).\r\n" +
                    $"Unpaid installments: {missed} | Penalties currently due: ₱{currentPenaltyBalance:N2} | Remaining contract balance: ₱{currentBalanceDue:N2}.\r\n" +
                    $"Please contact us to discuss payment. If an installment remains overdue for 30 days, the configured next penalty tier is {month2PenaltyLabel} of that installment.";
            }
            else if (tplIdx == 3)
            {
                txtReminderMessage.Text =
                    $"SECOND NOTICE / DEMAND FOR PAYMENT — {coName}{coTel}\r\n" +
                    $"Dear {customer}, Contract #{selectedContractId} ({product}) has reached Month 2 overdue ({missed} missed installment(s), oldest due {oldestDue}).\r\n" +
                    $"Penalties currently due: ₱{currentPenaltyBalance:N2} | Remaining contract balance: ₱{currentBalanceDue:N2}.\r\n" +
                    $"Please contact us to discuss payment or possible restructuring. At the configured Month {currentPolicy.PullOutEligibleMonths} threshold, the account may be reviewed for physical unit recovery under the applicable agreement and process.";
            }
            else
            {
                txtReminderMessage.Text =
                    $"FINAL NOTICE: UNIT PULL-OUT WARNING — {coName}{coTel}\r\n" +
                    $"Dear {customer}, Contract #{selectedContractId} ({product}) is now {daysLate} day(s) past due ({missed} missed installment(s) since {oldestDue}).\r\n" +
                    $"Remaining contract balance (including ₱{currentPenaltyBalance:N2} in penalties): ₱{currentBalanceDue:N2}.\r\n" +
                    $"Your account has reached the configured threshold for review of possible physical unit recovery. Please contact us to discuss payment or account resolution. Any recovery must follow the applicable agreement and process.";
            }
            lblCopyFeedback.Text = "";
        }

        private void CopyReminderToClipboard()
        {
            if (string.IsNullOrWhiteSpace(txtReminderMessage.Text))
            {
                MessageBox.Show("Select an account first to generate a message.", "No Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Clipboard.SetText(txtReminderMessage.Text);
            lblCopyFeedback.Text = "Copied!";
        }

        private void LoadPrincipalEstimate(int contractId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = @"SELECT c.FinancedPrincipal, c.OriginalInterestRate,
                                            COALESCE(SUM(CASE WHEN s.AmountDue > s.AmountPaid THEN s.AmountDue - s.AmountPaid ELSE 0 END), 0) AS BaseBalance
                                     FROM dbo.SalesContracts c
                                     LEFT JOIN dbo.InstallmentSchedule s ON s.ContractID = c.ContractID
                                         AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                                     WHERE c.ContractID = @ContractID
                                     GROUP BY c.FinancedPrincipal, c.OriginalInterestRate";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ContractID", contractId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            throw new InvalidOperationException("The selected contract could not be found.");
                        needsVerifiedPrincipal = reader["FinancedPrincipal"] == DBNull.Value || reader["OriginalInterestRate"] == DBNull.Value;
                        if (needsVerifiedPrincipal)
                        {
                            nudRemainingPrincipal.Value = 0m;
                            lblPrincipalHelp.Text = "Legacy contract: verify remaining principal before restructuring.";
                        }
                        else
                        {
                            decimal originalPrincipal = Convert.ToDecimal(reader["FinancedPrincipal"]);
                            decimal originalRate = Convert.ToDecimal(reader["OriginalInterestRate"]);
                            decimal baseBalance = Convert.ToDecimal(reader["BaseBalance"]);
                            decimal calculatedPrincipal = Math.Min(originalPrincipal, baseBalance / (1m + originalRate / 100m));
                            nudRemainingPrincipal.Value = Math.Min(nudRemainingPrincipal.Maximum, Math.Max(nudRemainingPrincipal.Minimum, Math.Round(calculatedPrincipal, 2)));
                            lblPrincipalHelp.Text = "Auto-computed remaining principal from contract terms.";
                        }
                    }
                }
            }
        }

        private void UpdateRestructurePreview()
        {
            if (selectedContractId <= 0 || !(cmbNewPlan.SelectedItem is InstallmentPlanInfo plan))
            {
                lblRestructurePreview.Text = "";
                return;
            }
            decimal newBase = nudRemainingPrincipal.Value + currentPenaltyBalance;
            decimal newInterest = Math.Round(newBase * (plan.TotalInterestRate / 100m), 2);
            decimal newTotal = newBase + newInterest;
            decimal monthly = plan.Months > 0 ? Math.Round(newTotal / plan.Months, 2) : 0m;
            lblRestructurePreview.Text = $"New Principal + Penalties: ₱{newBase:N2}  +  Interest ({plan.TotalInterestRate:0.##}%): ₱{newInterest:N2}\r\nNew Total: ₱{newTotal:N2}  ({plan.Months} mos @ ₱{monthly:N2}/mo)";
        }

        private void UpdateActionAvailability()
        {
            bool hasRow = selectedContractId > 0 && dgvCases.CurrentRow != null;
            btnViewCustomerId.Enabled = selectedCustomerId > 0;
            btnCopyMessage.Enabled = hasRow;

            if (!hasRow)
            {
                btnFirstNotice.Enabled = false;
                btnFinalDemand.Enabled = false;
                btnRestructure.Enabled = false;
                btnRepossess.Enabled = false;
                return;
            }

            DataGridViewRow r = dgvCases.CurrentRow;
            int missed = Convert.ToInt32(r.Cells["UnpaidInstallments"].Value);
            int daysPastDue = Convert.ToInt32(r.Cells["DaysPastDue"].Value);
            bool firstExists = r.Cells["FirstNoticeDate"].Value != DBNull.Value;
            bool finalExists = r.Cells["FinalDemandDate"].Value != DBNull.Value;
            bool installed = r.Cells["InstallationStatus"].Value?.ToString() == "Installed";
            bool selectedPlanValid = cmbNewPlan.SelectedItem is InstallmentPlanInfo plan && plan.PlanID > 0;

            bool meetsPullOutThreshold = missed >= currentPolicy.PullOutEligibleMonths
                || daysPastDue >= ((currentPolicy.PullOutEligibleMonths - 1) * 30);

            btnFirstNotice.Enabled = !firstExists && missed >= 1;
            btnFinalDemand.Enabled = !finalExists && firstExists && missed >= 2;
            btnRestructure.Enabled = UserSession.IsAdmin && missed >= 1 && selectedPlanValid;
            btnRepossess.Enabled = UserSession.IsAdmin && installed && (chkVoluntarySurrender.Checked || (meetsPullOutThreshold && firstExists && finalExists));

            cmbNewPlan.Enabled = UserSession.IsAdmin;
            nudRemainingPrincipal.Enabled = UserSession.IsAdmin && needsVerifiedPrincipal;
            txtUnitSerial.Enabled = UserSession.IsAdmin && installed;
            cmbUnitCondition.Enabled = UserSession.IsAdmin && installed;
            chkVoluntarySurrender.Enabled = UserSession.IsAdmin && installed;
            nudResalePrice.Enabled = UserSession.IsAdmin && installed && !(cmbUnitCondition.SelectedItem?.ToString()?.Contains("Needs Repair") ?? false);
        }

        private void RecordNotice(string noticeType)
        {
            if (selectedContractId <= 0 || dgvCases.CurrentRow == null) return;
            try
            {
                int missed = Convert.ToInt32(dgvCases.CurrentRow.Cells["UnpaidInstallments"].Value);
                if (missed < 1)
                    throw new InvalidOperationException("A notice can only be recorded for an account with a past-due installment.");
                if (noticeType == "Final Demand" && missed < 2)
                    throw new InvalidOperationException("Final demand requires at least 2 overdue installments.");
                string deliveryMethod = cmbDeliveryMethod.SelectedItem?.ToString() ?? "SMS";
                if (MessageBox.Show($"Have you already delivered this {noticeType} by {deliveryMethod}?\n\nThe app will record delivery but does not send the message.",
                    "Confirm Notice Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            if (noticeType == "Final Demand")
                            {
                                using (SqlCommand first = new SqlCommand("SELECT COUNT(*) FROM dbo.ContractNotices WHERE ContractID = @ID AND NoticeType = 'First Notice'", conn, trans))
                                {
                                    first.Parameters.AddWithValue("@ID", selectedContractId);
                                    if (Convert.ToInt32(first.ExecuteScalar()) == 0)
                                        throw new InvalidOperationException("Log the First Notice before logging the Final Demand.");
                                }
                            }
                            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ContractNotices
                                (ContractID, NoticeType, DeliveryMethod, Notes, RecordedBy)
                                VALUES (@ContractID, @Type, @Method, @Notes, @User)", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                                cmd.Parameters.AddWithValue("@Type", noticeType);
                                cmd.Parameters.AddWithValue("@Method", cmbDeliveryMethod.SelectedItem?.ToString() ?? "SMS");
                                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
                                cmd.Parameters.AddWithValue("@User", UserSession.Username ?? "Staff");
                                cmd.ExecuteNonQuery();
                            }
                            trans.Commit();
                        }
                        catch
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
                DatabaseHelper.LogAudit("RECORD_CONTRACT_NOTICE", "SalesContract", selectedContractId.ToString(),
                    $"{noticeType} sent via {cmbDeliveryMethod.SelectedItem} by {UserSession.Username}: {txtNotes.Text.Trim()}");
                LoadCases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not record notice: " + ex.Message, "Notice Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRestructure_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsAdmin || selectedContractId <= 0 || !(cmbNewPlan.SelectedItem is InstallmentPlanInfo selectedPlan) || selectedPlan.PlanID <= 0)
                return;
            if (string.IsNullOrWhiteSpace(txtNotes.Text))
            {
                MessageBox.Show("Enter the customer agreement / restructuring notes in the Log Notes box first.", "Notes Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNotes.Focus();
                return;
            }
            if (needsVerifiedPrincipal && nudRemainingPrincipal.Value <= 0m)
            {
                MessageBox.Show("Enter the verified remaining principal before restructuring this legacy contract.", "Principal Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudRemainingPrincipal.Focus();
                return;
            }
            if (MessageBox.Show($"Restructure Contract #{selectedContractId} into {selectedPlan}?\nUnpaid old schedules will be marked RESTRUCTURED and replaced.",
                "Confirm Restructure", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                ProcessRestructure(selectedPlan);
                LoadCases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not restructure contract: " + ex.Message, "Restructure Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProcessRestructure(InstallmentPlanInfo selectedPlan)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        decimal originalPrincipal;
                        decimal originalRate;
                        using (SqlCommand cmd = new SqlCommand("SELECT ContractStatus, FinancedPrincipal, OriginalInterestRate FROM dbo.SalesContracts WITH (UPDLOCK, HOLDLOCK) WHERE ContractID = @ID", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException("The selected contract no longer exists.");
                                string status = reader["ContractStatus"].ToString();
                                if (status != "Active" && status != "Active - Delinquent")
                                    throw new InvalidOperationException("Only active contracts can be restructured.");
                                originalPrincipal = reader["FinancedPrincipal"] == DBNull.Value ? -1m : Convert.ToDecimal(reader["FinancedPrincipal"]);
                                originalRate = reader["OriginalInterestRate"] == DBNull.Value ? -1m : Convert.ToDecimal(reader["OriginalInterestRate"]);
                            }
                        }

                        int missed;
                        int maxMonth;
                        decimal baseBalance;
                        decimal penaltyBalance;
                        using (SqlCommand cmd = new SqlCommand(@"SELECT COUNT(CASE WHEN DueDate < CAST(GETDATE() AS DATE)
                                                                       AND AmountDue + PenaltyAmount > AmountPaid THEN 1 END) AS Missed,
                                                                      ISNULL(MAX(MonthNumber), 0) AS MaxMonth,
                                                                      COALESCE(SUM(CASE WHEN AmountDue > AmountPaid THEN AmountDue - AmountPaid ELSE 0 END), 0) AS BaseBalance,
                                                                      COALESCE(SUM(CASE WHEN PenaltyAmount > CASE WHEN AmountPaid > AmountDue
                                                                                                                 THEN AmountPaid - AmountDue ELSE 0 END
                                                                                    THEN PenaltyAmount - CASE WHEN AmountPaid > AmountDue
                                                                                                              THEN AmountPaid - AmountDue ELSE 0 END ELSE 0 END), 0) AS PenaltyBalance
                                                               FROM dbo.InstallmentSchedule WITH (UPDLOCK, HOLDLOCK)
                                                               WHERE ContractID = @ID AND Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                reader.Read();
                                missed = Convert.ToInt32(reader["Missed"]);
                                maxMonth = Convert.ToInt32(reader["MaxMonth"]);
                                baseBalance = Convert.ToDecimal(reader["BaseBalance"]);
                                penaltyBalance = Convert.ToDecimal(reader["PenaltyBalance"]);
                            }
                        }
                        if (missed < 1) throw new InvalidOperationException("At least one installment must be overdue.");
                        if (baseBalance <= 0m && penaltyBalance <= 0m) throw new InvalidOperationException("There is no unpaid balance to restructure.");

                        decimal remainingPrincipal = needsVerifiedPrincipal
                            ? nudRemainingPrincipal.Value
                            : Math.Min(originalPrincipal, baseBalance / (1m + originalRate / 100m));
                        if (remainingPrincipal < 0m || remainingPrincipal > baseBalance)
                            throw new InvalidOperationException("Verified remaining principal cannot exceed the unpaid installment balance.");

                        decimal currentRate;
                        using (SqlCommand cmd = new SqlCommand("SELECT TotalInterestRate FROM dbo.InstallmentPlans WHERE PlanID = @PlanID AND IsActive = 1", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@PlanID", selectedPlan.PlanID);
                            object rate = cmd.ExecuteScalar();
                            if (rate == null || rate == DBNull.Value)
                                throw new InvalidOperationException("The selected master-data payment term is no longer active.");
                            currentRate = Convert.ToDecimal(rate);
                        }

                        decimal restructuredPrincipal = remainingPrincipal + penaltyBalance;
                        decimal totalInterest = Math.Round(restructuredPrincipal * (currentRate / 100m), 2);
                        decimal newTotal = restructuredPrincipal + totalInterest;
                        decimal monthlyAmount = Math.Round(newTotal / selectedPlan.Months, 2);

                        using (SqlCommand cmd = new SqlCommand(@"UPDATE dbo.InstallmentSchedule
                            SET Status = 'RESTRUCTURED',
                                Remarks = LEFT(ISNULL(NULLIF(Remarks, '') + '; ', '') + 'Superseded by approved contract restructure', 250)
                            WHERE ContractID = @ID
                              AND Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                              AND AmountDue + PenaltyAmount > AmountPaid", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            cmd.ExecuteNonQuery();
                        }

                        for (int i = 1; i <= selectedPlan.Months; i++)
                        {
                            decimal amountDue = i == selectedPlan.Months
                                ? newTotal - monthlyAmount * (selectedPlan.Months - 1)
                                : monthlyAmount;
                            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.InstallmentSchedule
                                (ContractID, MonthNumber, DueDate, AmountDue, PenaltyAmount, AmountPaid, Status, Remarks)
                                VALUES (@ContractID, @MonthNumber, @DueDate, @AmountDue, 0, 0, 'UNPAID', 'Restructured plan; previous penalties incorporated')", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                                cmd.Parameters.AddWithValue("@MonthNumber", maxMonth + i);
                                cmd.Parameters.AddWithValue("@DueDate", DateTime.Today.AddMonths(i));
                                cmd.Parameters.AddWithValue("@AmountDue", amountDue);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"UPDATE dbo.SalesContracts
                            SET ContractStatus = 'Active', RemainingBalance = @Balance, TermsMonths = @Months,
                                MonthlyAmortization = @Monthly, FinancedPrincipal = @Principal, OriginalInterestRate = @Rate
                            WHERE ContractID = @ID", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Balance", newTotal);
                            cmd.Parameters.AddWithValue("@Months", selectedPlan.Months);
                            cmd.Parameters.AddWithValue("@Monthly", monthlyAmount);
                            cmd.Parameters.AddWithValue("@Principal", restructuredPrincipal);
                            cmd.Parameters.AddWithValue("@Rate", currentRate);
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("The contract changed while restructuring.");
                        }

                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ContractManagementActions
                            (ContractID, ActionType, Reason, PrincipalAmount, PenaltyAmount, InterestRate, TermsMonths,
                             RestructuredAmount, ProcessedBy)
                            VALUES (@ID, 'Restructure', @Reason, @Principal, @Penalty, @Rate, @Months, @Balance, @User)", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            cmd.Parameters.AddWithValue("@Reason", txtNotes.Text.Trim());
                            cmd.Parameters.AddWithValue("@Principal", remainingPrincipal);
                            cmd.Parameters.AddWithValue("@Penalty", penaltyBalance);
                            cmd.Parameters.AddWithValue("@Rate", currentRate);
                            cmd.Parameters.AddWithValue("@Months", selectedPlan.Months);
                            cmd.Parameters.AddWithValue("@Balance", newTotal);
                            cmd.Parameters.AddWithValue("@User", UserSession.Username ?? "Admin");
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();
                        DatabaseHelper.LogAudit("RESTRUCTURE_CONTRACT", "SalesContract", selectedContractId.ToString(),
                            $"Principal={remainingPrincipal:N2}; Penalty={penaltyBalance:N2}; Term={selectedPlan.Months}; Rate={currentRate:N2}%; NewBalance={newTotal:N2}; User={UserSession.Username}");
                        MessageBox.Show($"Restructure completed! New total: ₱{newTotal:N2} over {selectedPlan.Months} months (₱{monthlyAmount:N2}/mo).",
                            "Restructure Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        private void BtnRepossess_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsAdmin || selectedContractId <= 0 || dgvCases.CurrentRow == null) return;
            string serial = txtUnitSerial.Text.Trim();
            string condition = cmbUnitCondition.SelectedItem?.ToString();
            bool needsRepair = condition != null && condition.Contains("Needs Repair");
            decimal resalePrice = nudResalePrice.Value;
            bool voluntary = chkVoluntarySurrender.Checked;

            if (string.IsNullOrWhiteSpace(txtNotes.Text))
            {
                MessageBox.Show("Enter the recovery / pull-out inspection notes under 'Log Notes' first.", "Notes Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNotes.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(serial))
            {
                MessageBox.Show("Enter the serial number from the physically recovered AC unit.", "Serial Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitSerial.Focus();
                return;
            }
            if (!needsRepair && resalePrice <= 0m)
            {
                MessageBox.Show("Enter an approved resale price, or set condition to Needs Repair.", "Resale Price Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudResalePrice.Focus();
                return;
            }
            if (needsRepair && resalePrice > 0m)
            {
                MessageBox.Show("Set resale price to 0.00 until repair is completed.", "Invalid Resale Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudResalePrice.Focus();
                return;
            }

            string reasonNote = voluntary ? "[Voluntary Surrender] " + txtNotes.Text.Trim() : $"[Month {currentPolicy.PullOutEligibleMonths}+ Physical Recovery] " + txtNotes.Text.Trim();
            if (MessageBox.Show(
                $"Confirm the physical AC recovery for Contract #{selectedContractId}?\n\nPrior payments (₱{currentPaidSoFar:N2}) remain in the payment ledger.\nThe unpaid scheduled balance (₱{currentBalanceDue:N2}) will be recorded as written off and the recovered unit returned to inventory as '{condition}'.\n\nContinue only if the physical recovery and approved agreement/process are complete.",
                "Confirm Physical Pull-Out", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                ProcessRepossess(serial, condition, resalePrice, reasonNote, voluntary);
                LoadCases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not record AC pull-out: " + ex.Message, "Pull-Out Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProcessRepossess(string serial, string condition, decimal resalePrice, string reason, bool voluntarySurrender)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        int itemId;
                        decimal costPrice;
                        int lowStockThreshold;
                        string contractStatus;
                        string installationStatus;
                        using (SqlCommand cmd = new SqlCommand(@"SELECT c.ItemID, c.ContractStatus, c.InstallationStatus,
                                inv.CostPrice, inv.LowStockThreshold
                            FROM dbo.SalesContracts c WITH (UPDLOCK, HOLDLOCK)
                            INNER JOIN dbo.Inventory inv WITH (UPDLOCK, HOLDLOCK) ON inv.ItemID = c.ItemID
                            WHERE c.ContractID = @ID", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException("The selected contract or inventory item no longer exists.");
                                contractStatus = reader["ContractStatus"].ToString();
                                installationStatus = reader["InstallationStatus"].ToString();
                                if (contractStatus != "Active" && contractStatus != "Active - Delinquent")
                                    throw new InvalidOperationException("Only active contracts can be pulled out.");
                                if (installationStatus != "Installed")
                                    throw new InvalidOperationException("Only an installed unit can be pulled out and returned to stock.");
                                itemId = Convert.ToInt32(reader["ItemID"]);
                                costPrice = reader["CostPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["CostPrice"]);
                                lowStockThreshold = reader["LowStockThreshold"] == DBNull.Value ? 5 : Convert.ToInt32(reader["LowStockThreshold"]);
                            }
                        }

                        int overdueCount;
                        DateTime? oldestOverdue;
                        decimal balanceWrittenOff;
                        decimal penaltyBalance;
                        using (SqlCommand cmd = new SqlCommand(@"SELECT COUNT(CASE WHEN DueDate < CAST(GETDATE() AS DATE)
                                                                       AND AmountDue + PenaltyAmount > AmountPaid THEN 1 END) AS Missed,
                                                                      MIN(CASE WHEN DueDate < CAST(GETDATE() AS DATE)
                                                                                AND AmountDue + PenaltyAmount > AmountPaid THEN DueDate END) AS OldestDue,
                                                                      COALESCE(SUM(CASE WHEN AmountDue + PenaltyAmount > AmountPaid
                                                                                        THEN AmountDue + PenaltyAmount - AmountPaid ELSE 0 END), 0) AS BalanceDue,
                                                                      COALESCE(SUM(CASE WHEN PenaltyAmount > CASE WHEN AmountPaid > AmountDue
                                                                                                                 THEN AmountPaid - AmountDue ELSE 0 END
                                                                                    THEN PenaltyAmount - CASE WHEN AmountPaid > AmountDue
                                                                                                              THEN AmountPaid - AmountDue ELSE 0 END ELSE 0 END), 0) AS PenaltyBalance
                                                               FROM dbo.InstallmentSchedule WITH (UPDLOCK, HOLDLOCK)
                                                               WHERE ContractID = @ID AND Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                reader.Read();
                                overdueCount = Convert.ToInt32(reader["Missed"]);
                                oldestOverdue = reader["OldestDue"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["OldestDue"]);
                                balanceWrittenOff = Convert.ToDecimal(reader["BalanceDue"]);
                                penaltyBalance = Convert.ToDecimal(reader["PenaltyBalance"]);
                            }
                        }

                        int daysPastDue = oldestOverdue.HasValue ? (DateTime.Today - oldestOverdue.Value.Date).Days : 0;
                        bool meetsPullOutThreshold = overdueCount >= currentPolicy.PullOutEligibleMonths
                            || daysPastDue >= ((currentPolicy.PullOutEligibleMonths - 1) * 30);

                        if (!voluntarySurrender)
                        {
                            if (!meetsPullOutThreshold)
                                throw new InvalidOperationException($"Pull-out requires reaching overdue Month {currentPolicy.PullOutEligibleMonths} (or check Voluntary Surrender for early return).");

                            using (SqlCommand cmd = new SqlCommand(@"SELECT COUNT(DISTINCT NoticeType) FROM dbo.ContractNotices
                                WHERE ContractID = @ID AND NoticeType IN ('First Notice', 'Final Demand')", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ID", selectedContractId);
                                if (Convert.ToInt32(cmd.ExecuteScalar()) != 2)
                                    throw new InvalidOperationException("Log both the First Notice and Final Demand before standard pull-out (or check Voluntary Surrender).");
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Inventory WITH (UPDLOCK, HOLDLOCK) WHERE SerialNumber = @Serial", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Serial", serial);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("This serial number already exists in inventory.");
                        }

                        decimal previousPayments;
                        using (SqlCommand cmd = new SqlCommand(@"SELECT COALESCE(SUM(CASE WHEN Amount > 0 THEN Amount ELSE 0 END), 0)
                            FROM dbo.PaymentTransactions WITH (UPDLOCK, HOLDLOCK) WHERE ContractID = @ID AND IsVoided = 0", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            previousPayments = Convert.ToDecimal(cmd.ExecuteScalar());
                        }

                        int returnedItemId;
                        int approved = condition.Contains("Needs Repair") ? 0 : 1;
                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.Inventory
                            (Brand, Model, UnitType, Horsepower, InverterStatus, SerialNumber, StockQty, CostPrice,
                             CashPrice, InstallmentPrice, LowStockThreshold, IsSellingPriceApproved, ConditionStatus, RepossessedFromContractID)
                            SELECT Brand, Model, UnitType, Horsepower, InverterStatus, @Serial, 1, @Cost,
                                   @Price, 0, @Threshold, @Approved, @Condition, @ContractID
                            FROM dbo.Inventory WHERE ItemID = @ItemID;
                            SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Serial", serial);
                            cmd.Parameters.AddWithValue("@Cost", costPrice);
                            cmd.Parameters.AddWithValue("@Price", resalePrice);
                            cmd.Parameters.AddWithValue("@Threshold", lowStockThreshold);
                            cmd.Parameters.AddWithValue("@Approved", approved);
                            cmd.Parameters.AddWithValue("@Condition", condition);
                            cmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                            cmd.Parameters.AddWithValue("@ItemID", itemId);
                            object itemValue = cmd.ExecuteScalar();
                            if (itemValue == null || itemValue == DBNull.Value)
                                throw new InvalidOperationException("The recovered unit could not be added as separate inventory stock.");
                            returnedItemId = Convert.ToInt32(itemValue);
                        }

                        using (SqlCommand cmd = new SqlCommand(@"UPDATE dbo.InstallmentSchedule
                            SET Status = 'WRITTEN OFF',
                                Remarks = LEFT(ISNULL(NULLIF(Remarks, '') + '; ', '') + 'Closed after physical AC recovery; prior payments remain in payment ledger', 250)
                            WHERE ContractID = @ID AND Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                              AND AmountDue + PenaltyAmount > AmountPaid", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand(@"UPDATE dbo.SalesContracts
                            SET ContractStatus = 'Repossessed', InstallationStatus = 'Repossessed', RemainingBalance = 0
                            WHERE ContractID = @ID AND InstallationStatus = 'Installed'", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("The contract changed while pull-out was being recorded.");
                        }

                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ContractManagementActions
                            (ContractID, ActionType, Reason, PenaltyAmount, PreviousPaymentsReceived,
                             BalanceWrittenOff, NewInventoryItemID, UnitSerialNumber, ResalePrice, ProcessedBy)
                            VALUES (@ID, 'Repossession', @Reason, @Penalty, @Paid, @WrittenOff, @ItemID, @Serial, @Price, @User)", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedContractId);
                            cmd.Parameters.AddWithValue("@Reason", reason);
                            cmd.Parameters.AddWithValue("@Penalty", penaltyBalance);
                            cmd.Parameters.AddWithValue("@Paid", previousPayments);
                            cmd.Parameters.AddWithValue("@WrittenOff", balanceWrittenOff);
                            cmd.Parameters.AddWithValue("@ItemID", returnedItemId);
                            cmd.Parameters.AddWithValue("@Serial", serial);
                            cmd.Parameters.AddWithValue("@Price", resalePrice);
                            cmd.Parameters.AddWithValue("@User", UserSession.Username ?? "Admin");
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();
                        DatabaseHelper.LogAudit("REPOSSESS_CONTRACT", "SalesContract", selectedContractId.ToString(),
                            $"Prior payments retained in ledger={previousPayments:N2}; amount recorded as written off={balanceWrittenOff:N2}; item={returnedItemId}; serial={serial}; user={UserSession.Username}");
                        MessageBox.Show($"Physical AC recovery recorded. Prior payments (₱{previousPayments:N2}) remain in the payment ledger; unpaid balance recorded as written off: ₱{balanceWrittenOff:N2}.\nRecovered unit added to inventory as Item #{returnedItemId}.",
                            "Pull-Out Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
