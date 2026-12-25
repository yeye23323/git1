<<<<<<< HEAD
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace test1
{
    public partial class FormMain : Form
    {
        private Form activeChildForm = null;
        private Font dueBoldFont = null;
        private Font lowStockBoldFont = null;
        private ToolTip dashboardToolTip = new ToolTip();

        public FormMain()
        {
            InitializeComponent();
            InitializeSubmenus();
            InitializeDashboardInteractivity();
        }

        private void InitializeDashboardInteractivity()
        {
            ConfigureInfoButton(btnInfoStock, Color.FromArgb(21, 128, 61), "View all available ACs in stock");
            ConfigureInfoButton(btnInfoLowStock, Color.FromArgb(180, 83, 9), "View all ACs at or below their product low-stock alert threshold");
            ConfigureInfoButton(btnInfoContracts, Color.FromArgb(28, 61, 115), "View all active installment contracts");
            ConfigureInfoButton(btnInfoOverdue, Color.FromArgb(185, 28, 28), "View all overdue collections");

            UiStyleHelper.ApplyCardBorder(grpMetricStock);
            UiStyleHelper.ApplyCardBorder(grpMetricLowStock);
            UiStyleHelper.ApplyCardBorder(grpMetricContracts);
            UiStyleHelper.ApplyCardBorder(grpMetricOverdue);

            AttachCardClick(grpMetricStock, lblTitleStock, lblCountStock, btnInfoStock, (s, e) => ShowAvailableACsPopup());
            AttachCardClick(grpMetricLowStock, lblTitleLowStock, lblCountLowStock, btnInfoLowStock, (s, e) => ShowLowStockACsPopup());
            AttachCardClick(grpMetricContracts, lblTitleContracts, lblCountContracts, btnInfoContracts, (s, e) => ShowActiveContractsPopup());
            AttachCardClick(grpMetricOverdue, lblTitleOverdue, lblCountOverdue, btnInfoOverdue, (s, e) => ShowOverdueCollectionsPopup());
        }

        private void ConfigureInfoButton(Button btn, Color accentColor, string tipText)
        {
            btn.Text = "";
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btn.BackColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.TabStop = false;
            btn.Tag = accentColor;
            btn.Paint += InfoButton_Paint;
            dashboardToolTip.SetToolTip(btn, tipText);
        }

        private void InfoButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            Color accent = btn.Tag is Color c ? c : Color.FromArgb(28, 61, 115);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(2, 2, btn.Width - 5, btn.Height - 5);
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(24, accent)))
            using (Pen borderPen = new Pen(accent, 1.5f))
            {
                e.Graphics.FillEllipse(bgBrush, rect);
                e.Graphics.DrawEllipse(borderPen, rect);
            }

            using (Font iconFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(accent))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.DrawString("i", iconFont, textBrush, new RectangleF(0, 0, btn.Width, btn.Height), sf);
            }
        }

        private void AttachCardClick(Control group, Label titleLabel, Label countLabel, Button infoBtn, EventHandler handler)
        {
            group.Cursor = Cursors.Hand;
            titleLabel.Cursor = Cursors.Hand;
            countLabel.Cursor = Cursors.Hand;
            group.Click += handler;
            titleLabel.Click += handler;
            countLabel.Click += handler;
            infoBtn.Click += handler;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            UiStyleHelper.StyleAllDataGridViews(this);
            RefreshCompanyBranding();

            // Bind Dashboard Upcoming Dues columns
            colCustomer.DataPropertyName = "CustomerName";
            colUnit.DataPropertyName = "UnitPurchased";
            colDueDate.DataPropertyName = "DueDate";
            colAmountDue.DataPropertyName = "AmountDue";
            colContact.DataPropertyName = "ContactNumber";

            colDueDate.DefaultCellStyle.Format = "MMM dd, yyyy";
            colAmountDue.DefaultCellStyle.Format = "₱#,##0.00";

            // Bind stock alert columns
            colLowStatus.DataPropertyName = "StockStatus";
            colLowItemID.DataPropertyName = "ItemID";
            colLowBrand.DataPropertyName = "Brand";
            colLowModel.DataPropertyName = "Model";
            colLowType.DataPropertyName = "UnitType";
            colLowHP.DataPropertyName = "Horsepower";
            colLowInverter.DataPropertyName = "InverterStatus";
            colLowStockQty.DataPropertyName = "StockQty";
            colLowThreshold.DataPropertyName = "LowStockThreshold";
            colLowThreshold.Visible = false;

            // Display user info from session
            lblUserInfo.Text = $"👤 {UserSession.FullName} ({UserSession.Role})";

            // Enforce Role-Based Access Control
            if (!UserSession.IsAdmin)
            {
                btnSubUsers.Enabled = false;
                btnSubUsers.Text += " 🔒";
                btnSubMasterData.Enabled = false;
                btnSubMasterData.Text += " 🔒";
                btnSubSystemSettings.Enabled = false;
                btnSubSystemSettings.Text += " 🔒";
            }
            cmbFilter.Items.AddRange(new object[]
{
    "Due Date (Earliest First)",
    "Customer Name (A-Z)",
    "Overdue Only",
    "Due Today",
    "Due This Week"
});
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.SelectedIndex = 0;
            ShowDashboardView();
        }

        // Hide all submenus initially
        private void InitializeSubmenus()
        {
            pnlSubSales.Visible = false;
            pnlSubInventory.Visible = false;
            pnlSubProcurement.Visible = false;
            pnlSubAdmin.Visible = false;
        }

        private void HideSubmenus()
        {
            if (pnlSubSales.Visible) pnlSubSales.Visible = false;
            if (pnlSubInventory.Visible) pnlSubInventory.Visible = false;
            if (pnlSubProcurement.Visible) pnlSubProcurement.Visible = false;
            if (pnlSubAdmin.Visible) pnlSubAdmin.Visible = false;
        }

        private void ToggleSubmenu(Panel subMenu)
        {
            if (!subMenu.Visible)
            {
                HideSubmenus();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }

        public void ShowDashboardView()
        {
            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm = null;
            }
            pnlDashboard.Visible = true;
            lblCurrentViewTitle.Text = "Dashboard Overview & Operations Summary";

            LoadDashboardMetrics();
        }

        public void LoadDashboardMetrics()
        {
            try
            {
                DatabaseHelper.RefreshDelinquencyStatus();
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Total Physical Units in Stock
                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(StockQty), 0) FROM Inventory", conn))
                    {
                        lblCountStock.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Stock alerts include low-stock and out-of-stock products.
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Inventory WHERE StockQty <= ISNULL(LowStockThreshold, 5)", conn))
                    {
                        lblCountLowStock.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Active Installment Contracts, including delinquent accounts
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SalesContracts WHERE ContractStatus IN ('Active', 'Active - Delinquent')", conn))
                    {
                        lblCountContracts.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Overdue Collections (past due date and still unpaid on active contracts)
                    using (SqlCommand cmd = new SqlCommand(@"SELECT COUNT(*)
                                                             FROM InstallmentSchedule s
                                                             INNER JOIN SalesContracts sc ON s.ContractID = sc.ContractID
                                                             WHERE sc.ContractStatus IN ('Active', 'Active - Delinquent')
                                                               AND s.DueDate < CAST(GETDATE() AS DATE)
                                                               AND s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                               AND s.Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')", conn))
                    {
                        lblCountOverdue.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }
                }

                LoadUpcomingCollections();
                LoadLowStockACs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh dashboard and delinquency data: " + ex.Message, "Dashboard Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadLowStockACs()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT CASE WHEN StockQty <= 0 THEN 'Out of Stock' ELSE 'Low Stock' END AS StockStatus,
                                            ItemID,
                                            Brand,
                                            Model,
                                            UnitType,
                                            Horsepower,
                                            InverterStatus,
                                            StockQty,
                                            ISNULL(LowStockThreshold, 5) AS LowStockThreshold
                                     FROM Inventory
                                     WHERE StockQty <= ISNULL(LowStockThreshold, 5)
                                     ORDER BY StockQty ASC, Brand ASC, Model ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvLowStock.DataSource = dt;
                    }
                }
            }
            catch
            {
                // Fallback gracefully if database is busy
            }
        }

        private void ShowAvailableACsPopup()
        {
            ShowMetricDetailsWindow(
                "Available ACs in Stock",
                "In-stock units with an administrator-approved Selling Price.",
                @"SELECT inv.ItemID AS [ID],
                         inv.Brand,
                         COALESCE(inv.Model, '') + CASE
                             WHEN inv.ConditionStatus = 'Repossessed / Second-Hand' THEN ' [SECOND-HAND]'
                             WHEN inv.ConditionStatus = 'Repossessed / Refurbished' THEN ' [REPOSSESSED / REFURBISHED]'
                             ELSE ''
                         END AS [Model],
                         inv.UnitType AS [Type],
                         inv.Horsepower AS [HP],
                         inv.InverterStatus AS [Inverter],
                         inv.SerialNumber AS [Serial #],
                         inv.CashPrice AS [Selling Price],
                         inv.StockQty AS [Physical Stock],
                         reservations.ReservedQty AS [Reserved],
                         inv.StockQty - reservations.ReservedQty AS [Available]
                  FROM Inventory inv
                  CROSS APPLY
                  (
                      SELECT COUNT(*) AS ReservedQty
                      FROM SalesContracts sc
                      WHERE sc.ItemID = inv.ItemID
                        AND sc.InstallationStatus = 'Pending Installation'
                  ) reservations
                  WHERE inv.StockQty > reservations.ReservedQty
                    AND inv.IsSellingPriceApproved = 1
                    AND inv.ConditionStatus IN ('New', 'Used - Inspected', 'Refurbished', 'Repossessed / Second-Hand', 'Repossessed / Refurbished')
                  ORDER BY inv.Brand ASC, inv.Model ASC, inv.Horsepower ASC",
                new[] { "Selling Price" },
                null,
                "AvailableACs");
        }

        private void ShowLowStockACsPopup()
        {
            ShowMetricDetailsWindow(
                "Stock Alerts",
                "Includes Low Stock items and Out of Stock items (zero quantity) at or below their reorder threshold.",
                @"SELECT CASE WHEN StockQty <= 0 THEN 'Out of Stock' ELSE 'Low Stock' END AS [Stock Status],
                         ItemID AS [ID],
                         Brand,
                         Model,
                         UnitType AS [Type],
                         Horsepower AS [HP],
                         InverterStatus AS [Inverter],
                         SerialNumber AS [Serial #],
                         StockQty AS [Stock Left],
                         ISNULL(LowStockThreshold, 5) AS [Alert Threshold]
                  FROM Inventory
                  WHERE StockQty <= ISNULL(LowStockThreshold, 5)
                  ORDER BY StockQty ASC, Brand ASC, Model ASC",
                null,
                null,
                "StockAlerts");
        }

        private void ShowActiveContractsPopup()
        {
            ShowMetricDetailsWindow(
                "Active Installment Contracts",
                "All currently active installment sales contracts",
                @"SELECT sc.ContractID AS [Contract #],
                         c.FullName AS [Customer],
                         c.ContactNumber AS [Contact #],
                         inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS [AC Unit],
                         sc.ContractDate AS [Contract Date],
                         sc.TotalAmount AS [Total Amount],
                         sc.RemainingBalance AS [Remaining Balance],
                         sc.MonthlyAmortization AS [Monthly Due],
                         sc.InstallationStatus AS [Installation]
                  FROM SalesContracts sc
                  INNER JOIN Customers c ON sc.CustomerID = c.CustomerID
                  INNER JOIN Inventory inv ON sc.ItemID = inv.ItemID
                  WHERE sc.ContractStatus IN ('Active', 'Active - Delinquent')
                  ORDER BY sc.ContractID DESC",
                new[] { "Total Amount", "Remaining Balance", "Monthly Due" },
                new[] { "Contract Date" },
                "ActiveContracts");
        }

        private void ShowOverdueCollectionsPopup()
        {
            ShowMetricDetailsWindow(
                "Overdue Collections",
                "Unpaid installment schedules past their due date",
                @"SELECT sc.ContractID AS [Contract #],
                         c.FullName AS [Customer],
                         c.ContactNumber AS [Contact #],
                         inv.Brand + ' ' + inv.Model AS [AC Unit],
                         s.MonthNumber AS [Month #],
                         s.DueDate AS [Due Date],
                         (s.AmountDue + s.PenaltyAmount - s.AmountPaid) AS [Balance Due],
                         DATEDIFF(DAY, s.DueDate, CAST(GETDATE() AS DATE)) AS [Days Overdue]
                  FROM InstallmentSchedule s
                  INNER JOIN SalesContracts sc ON s.ContractID = sc.ContractID
                  INNER JOIN Customers c ON sc.CustomerID = c.CustomerID
                  INNER JOIN Inventory inv ON sc.ItemID = inv.ItemID
                  WHERE sc.ContractStatus IN ('Active', 'Active - Delinquent')
                    AND s.Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                    AND s.AmountDue + s.PenaltyAmount > s.AmountPaid
                    AND s.DueDate < CAST(GETDATE() AS DATE)
                  ORDER BY s.DueDate ASC",
                new[] { "Balance Due" },
                new[] { "Due Date" },
                "OverdueCollections");
        }

        private void ShowMetricDetailsWindow(
            string title,
            string subtitle,
            string query,
            string[] currencyColumns,
            string[] dateColumns,
            string exportPrefix,
            int? thresholdParam = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (thresholdParam.HasValue)
                            cmd.Parameters.AddWithValue("@Threshold", thresholdParam.Value);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (Form popup = new Form())
            {
                popup.Text = title;
                popup.StartPosition = FormStartPosition.CenterParent;
                popup.ClientSize = new Size(920, 520);
                popup.MinimumSize = new Size(680, 380);
                popup.MinimizeBox = false;
                popup.BackColor = Color.FromArgb(240, 244, 250);

                Panel pnlHeaderBar = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 62,
                    BackColor = Color.White,
                    Padding = new Padding(16, 10, 16, 8)
                };

                Label lblHeaderTitle = new Label
                {
                    Text = title,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(28, 61, 115),
                    AutoSize = true,
                    Location = new Point(16, 10)
                };

                Label lblHeaderSub = new Label
                {
                    Text = $"{subtitle}  •  {dt.Rows.Count} record(s)",
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(90, 100, 115),
                    AutoSize = true,
                    Location = new Point(16, 36)
                };

                pnlHeaderBar.Controls.Add(lblHeaderTitle);
                pnlHeaderBar.Controls.Add(lblHeaderSub);

                DataGridView grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None
                };
                UiStyleHelper.StyleDataGridView(grid);

                Panel pnlBottom = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 52,
                    BackColor = Color.White
                };

                Button btnExport = new Button
                {
                    Text = "Export Excel",
                    Size = new Size(120, 32),
                    Location = new Point(16, 10),
                    BackColor = Color.FromArgb(21, 128, 61),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold)
                };
                btnExport.FlatAppearance.BorderSize = 0;
                btnExport.Click += (s, ev) => ExcelExportHelper.ExportDataGridView(popup, grid, exportPrefix, title);

                Button btnClose = new Button
                {
                    Text = "Close",
                    Size = new Size(96, 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Location = new Point(pnlBottom.Width - 112, 10),
                    DialogResult = DialogResult.OK
                };

                pnlBottom.Controls.Add(btnExport);
                pnlBottom.Controls.Add(btnClose);

                popup.Controls.Add(grid);
                popup.Controls.Add(pnlBottom);
                popup.Controls.Add(pnlHeaderBar);
                popup.CancelButton = btnClose;

                grid.DataSource = dt;
                if (currencyColumns != null)
                {
                    foreach (string colName in currencyColumns)
                    {
                        if (grid.Columns.Contains(colName))
                            grid.Columns[colName].DefaultCellStyle.Format = "₱#,##0.00";
                    }
                }
                if (dateColumns != null)
                {
                    foreach (string colName in dateColumns)
                    {
                        if (grid.Columns.Contains(colName))
                            grid.Columns[colName].DefaultCellStyle.Format = "MMM dd, yyyy";
                    }
                }

                popup.ShowDialog(this);
            }
        }

        public void LoadFormIntoPanel(Form childForm, string viewTitle)
        {
            if (activeChildForm != null)
            {
                activeChildForm.Close();
            }

            pnlDashboard.Visible = false;
            activeChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            Size logicalSize = childForm.ClientSize;
            childForm.AutoScroll = true;
            childForm.AutoScrollMinSize = new Size(
                Math.Max(logicalSize.Width, childForm.MinimumSize.Width),
                Math.Max(logicalSize.Height, childForm.MinimumSize.Height));
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            lblCurrentViewTitle.Text = viewTitle;

            childForm.BringToFront();
            childForm.Show();
        }

        // Top-Level Nav Clicks (Accordion Toggles)
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            HideSubmenus();
            ShowDashboardView();
        }

        private void btnNavSales_Click(object sender, EventArgs e)
        {
            ToggleSubmenu(pnlSubSales);
        }

        private void btnNavInventory_Click(object sender, EventArgs e)
        {
            ToggleSubmenu(pnlSubInventory);
        }

        private void btnNavProcurement_Click(object sender, EventArgs e)
        {
            ToggleSubmenu(pnlSubProcurement);
        }

        private void btnNavAdmin_Click(object sender, EventArgs e)
        {
            ToggleSubmenu(pnlSubAdmin);
        }

        private void RefreshCompanyBranding()
        {
            CompanyInfo info = DatabaseHelper.GetCompanyInfo();
            if (!string.IsNullOrWhiteSpace(info.CompanyName))
            {
                string shortName = info.CompanyName.Split(' ')[0];
                lblBrandTitle.Text = shortName.ToUpperInvariant();
                this.Text = $"{info.CompanyName} - Enterprise Installment & Inventory ERP System";
            }
            if (!string.IsNullOrWhiteSpace(info.CompanyTagline))
            {
                lblBrandSub.Text = info.CompanyTagline;
            }
        }

        private void HighlightSidebarButton(Button activeButton)
        {
            Button[] allSubButtons =
            {
                btnSubNewSale, btnSubFullSale, btnSubPayments, btnSubTransactionLog,
                btnSubInstallations, btnSubCustomers, btnSubContractResolutions, btnSubStocks, btnSubPOs,
                btnSubMasterData, btnSubUsers, btnSubSystemSettings
            };
            Color inactiveColor = Color.FromArgb(51, 51, 76);
            Color activeColor = Color.FromArgb(0, 122, 204);
            foreach (Button b in allSubButtons)
            {
                if (b != null)
                    b.BackColor = b == activeButton ? activeColor : inactiveColor;
            }
        }

        // Submenu Action Clicks
        private void btnSubNewSale_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormNewSale(), "New Installment Sale and Contract Generator");
            HighlightSidebarButton(btnSubNewSale);
        }

        private void btnSubFullSale_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormFullSale(), "Full Payment / Cash Sale and Installation");
            HighlightSidebarButton(btnSubFullSale);
        }

        private void btnSubPayments_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormPaymentTracker(), "Payment Collections and Installment Ledger");
            HighlightSidebarButton(btnSubPayments);
        }

        private void btnSubTransactionLog_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormPaymentLog(), "Payment Transaction Log and History");
            HighlightSidebarButton(btnSubTransactionLog);
        }

        private void btnSubInstallations_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormInstallations(), "Job Orders, Deliveries and Physical Stock Deduction");
            HighlightSidebarButton(btnSubInstallations);
        }

        private void btnSubCustomers_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormCustomers(), "Customer Directory and Credit Records");
            HighlightSidebarButton(btnSubCustomers);
        }

        private void btnSubContractResolutions_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormDelinquencyManagement(), "Delinquency Management and Account Recovery");
            HighlightSidebarButton(btnSubContractResolutions);
        }

        private void btnSubStocks_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormInventory(), "AC Inventory and Stock Availability");
            HighlightSidebarButton(btnSubStocks);
        }

        private void btnSubPOs_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormPurchaseOrders(), "Procurement and Purchase Orders");
            HighlightSidebarButton(btnSubPOs);
        }

        private void btnSubMasterData_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormMasterData(), "Master Data Maintenance");
            HighlightSidebarButton(btnSubMasterData);
        }

        private void btnSubUsers_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormUsers(), "User Account and Role Access Management");
            HighlightSidebarButton(btnSubUsers);
        }

        private void btnSubSystemSettings_Click(object sender, EventArgs e)
        {
            var settingsForm = new FormSystemSettings();
            settingsForm.SettingsSaved += (s, ev) => RefreshCompanyBranding();
            LoadFormIntoPanel(settingsForm, "System, Installment & Company Settings");
            HighlightSidebarButton(btnSubSystemSettings);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UserSession.Clear();
                FormLogin login = new FormLogin();
                login.Show();
                this.Hide();
            }

        }

        private void pnlDashboard_Paint(object sender, PaintEventArgs e)
        {
        }

        public void LoadUpcomingCollections()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string search = txtSearch.Text.Trim();
                    string filter = cmbFilter.SelectedItem?.ToString() ?? "Due Date (Earliest First)";

                    string query = @"
                SELECT  cust.CustomerID,
                        cust.FullName AS CustomerName,
                        inv.Brand + ' ' + inv.Model AS UnitPurchased,
                        s.DueDate,
                        s.AmountDue + s.PenaltyAmount - s.AmountPaid AS AmountDue,
                        cust.ContactNumber
                FROM    InstallmentSchedule s
                INNER JOIN SalesContracts sc ON s.ContractID = sc.ContractID
                INNER JOIN Customers cust ON sc.CustomerID = cust.CustomerID
                INNER JOIN Inventory inv ON sc.ItemID = inv.ItemID
                WHERE   sc.ContractStatus IN ('Active', 'Active - Delinquent')
                        AND s.Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                        AND s.AmountDue + s.PenaltyAmount > s.AmountPaid";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += @" AND (cust.FullName LIKE @Search
                              OR cust.ContactNumber LIKE @Search
                              OR inv.Brand LIKE @Search
                              OR inv.Model LIKE @Search
                              OR CAST(sc.ContractID AS NVARCHAR) LIKE @Search)";
                    }

                    if (filter == "Overdue Only")
                    {
                        query += " AND s.DueDate < CAST(GETDATE() AS DATE)";
                    }
                    else if (filter == "Due Today")
                    {
                        query += " AND CAST(s.DueDate AS DATE) = CAST(GETDATE() AS DATE)";
                    }
                    else if (filter == "Due This Week")
                    {
                        query += " AND s.DueDate >= CAST(GETDATE() AS DATE) AND s.DueDate < DATEADD(DAY, 7, CAST(GETDATE() AS DATE))";
                    }

                    query += filter == "Customer Name (A-Z)"
                        ? " ORDER BY cust.FullName ASC, s.DueDate ASC"
                        : " ORDER BY s.DueDate ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                            cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvUpcomingDues.DataSource = dt;

                        if (dgvUpcomingDues.Columns["CustomerID"] != null)
                            dgvUpcomingDues.Columns["CustomerID"].Visible = false;
                        if (dgvUpcomingDues.Columns["AmountDue"] != null)
                            dgvUpcomingDues.Columns["AmountDue"].DefaultCellStyle.Format = "₱#,##0.00";
                        if (dgvUpcomingDues.Columns["DueDate"] != null)
                            dgvUpcomingDues.Columns["DueDate"].DefaultCellStyle.Format = "MMM dd, yyyy";

                        if (dgvUpcomingDues.Columns["CustomerName"] != null) dgvUpcomingDues.Columns["CustomerName"].HeaderText = "Customer Name";
                        if (dgvUpcomingDues.Columns["UnitPurchased"] != null) dgvUpcomingDues.Columns["UnitPurchased"].HeaderText = "Unit Purchased";
                        if (dgvUpcomingDues.Columns["DueDate"] != null) dgvUpcomingDues.Columns["DueDate"].HeaderText = "Due Date";
                        if (dgvUpcomingDues.Columns["AmountDue"] != null) dgvUpcomingDues.Columns["AmountDue"].HeaderText = "Amount Due";
                        if (dgvUpcomingDues.Columns["ContactNumber"] != null) dgvUpcomingDues.Columns["ContactNumber"].HeaderText = "Contact #";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading collections: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadUpcomingCollections();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUpcomingCollections();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUpcomingCollections(); 
        }

        private void dgvLowStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridViewRow row = dgvLowStock.Rows[e.RowIndex];
            object qtyVal = row.Cells["colLowStockQty"].Value;
            if (qtyVal == null || qtyVal == DBNull.Value) return;

            if (int.TryParse(qtyVal.ToString(), out int qty))
            {
                if (lowStockBoldFont == null)
                    lowStockBoldFont = new Font(dgvLowStock.Font, FontStyle.Bold);

                if (qty <= 0)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.BackColor = Color.MistyRose;
                    e.CellStyle.Font = lowStockBoldFont;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.Font = lowStockBoldFont;
                }
            }
        }

        private void btnExcelLowStock_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(
                this,
                dgvLowStock,
                "StockAlerts",
                "Stock Alerts - Low Stock and Out of Stock Items");
        }

        private void dgvUpcomingDues_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridViewColumn col = dgvUpcomingDues.Columns[e.ColumnIndex];
            if (col.Name != "colDueDate" && col.DataPropertyName != "DueDate") return;

            object val = e.Value ?? dgvUpcomingDues.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            if (val == null || val == DBNull.Value) return;

            if (DateTime.TryParse(val.ToString(), out DateTime due) && due.Date <= DateTime.Today)
            {
                if (dueBoldFont == null)
                    dueBoldFont = new Font(dgvUpcomingDues.Font, FontStyle.Bold);

                e.CellStyle.ForeColor = Color.Red;
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.Font = dueBoldFont;
                e.CellStyle.SelectionForeColor = Color.Red;
                e.CellStyle.SelectionBackColor = Color.MistyRose;
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(
                this,
                dgvUpcomingDues,
                "UpcomingCollections",
                "Upcoming Collections",
                (col, cell) =>
                {
                    bool isDueCol = col.Name == "colDueDate" || col.DataPropertyName == "DueDate";
                    return isDueCol && cell.Value != null && cell.Value != DBNull.Value &&
                           DateTime.TryParse(cell.Value.ToString(), out DateTime due) && due.Date <= DateTime.Today;
                });
        }

        private void btnViewCustomerId_Click(object sender, EventArgs e)
        {
            int custId = 0;
            if (dgvUpcomingDues.CurrentRow != null && dgvUpcomingDues.Columns.Contains("CustomerID") && dgvUpcomingDues.CurrentRow.Cells["CustomerID"].Value != null)
                int.TryParse(dgvUpcomingDues.CurrentRow.Cells["CustomerID"].Value.ToString(), out custId);

            CustomerIdPhotoHelper.ShowCustomerIdByCustomerId(this, custId);
        }

        private void grpMetricOverdue_Enter(object sender, EventArgs e)
        {

        }
    }
}
=======
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace test1
{
    public partial class FormMain : Form
    {
        private Form activeChildForm = null;
        private Font dueBoldFont = null;
        private Font lowStockBoldFont = null;
        private ToolTip dashboardToolTip = new ToolTip();

        public FormMain()
        {
            InitializeComponent();
            InitializeSubmenus();
            InitializeDashboardInteractivity();
        }

        private void InitializeDashboardInteractivity()
        {
            ConfigureInfoButton(btnInfoStock, Color.FromArgb(21, 128, 61), "View all available ACs in stock");
            ConfigureInfoButton(btnInfoLowStock, Color.FromArgb(180, 83, 9), "View all ACs at or below their product low-stock alert threshold");
            ConfigureInfoButton(btnInfoContracts, Color.FromArgb(28, 61, 115), "View all active installment contracts");
            ConfigureInfoButton(btnInfoOverdue, Color.FromArgb(185, 28, 28), "View all overdue collections");

            UiStyleHelper.ApplyCardBorder(grpMetricStock);
            UiStyleHelper.ApplyCardBorder(grpMetricLowStock);
            UiStyleHelper.ApplyCardBorder(grpMetricContracts);
            UiStyleHelper.ApplyCardBorder(grpMetricOverdue);

            AttachCardClick(grpMetricStock, lblTitleStock, lblCountStock, btnInfoStock, (s, e) => ShowAvailableACsPopup());
            AttachCardClick(grpMetricLowStock, lblTitleLowStock, lblCountLowStock, btnInfoLowStock, (s, e) => ShowLowStockACsPopup());
            AttachCardClick(grpMetricContracts, lblTitleContracts, lblCountContracts, btnInfoContracts, (s, e) => ShowActiveContractsPopup());
            AttachCardClick(grpMetricOverdue, lblTitleOverdue, lblCountOverdue, btnInfoOverdue, (s, e) => ShowOverdueCollectionsPopup());
        }

        private void ConfigureInfoButton(Button btn, Color accentColor, string tipText)
        {
            btn.Text = "";
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btn.BackColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.TabStop = false;
            btn.Tag = accentColor;
            btn.Paint += InfoButton_Paint;
            dashboardToolTip.SetToolTip(btn, tipText);
        }

        private void InfoButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            Color accent = btn.Tag is Color c ? c : Color.FromArgb(28, 61, 115);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(2, 2, btn.Width - 5, btn.Height - 5);
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(24, accent)))
            using (Pen borderPen = new Pen(accent, 1.5f))
            {
                e.Graphics.FillEllipse(bgBrush, rect);
                e.Graphics.DrawEllipse(borderPen, rect);
            }

            using (Font iconFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(accent))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.DrawString("i", iconFont, textBrush, new RectangleF(0, 0, btn.Width, btn.Height), sf);
            }
        }

        private void AttachCardClick(Control group, Label titleLabel, Label countLabel, Button infoBtn, EventHandler handler)
        {
            group.Cursor = Cursors.Hand;
            titleLabel.Cursor = Cursors.Hand;
            countLabel.Cursor = Cursors.Hand;
            group.Click += handler;
            titleLabel.Click += handler;
            countLabel.Click += handler;
            infoBtn.Click += handler;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            UiStyleHelper.StyleAllDataGridViews(this);
            RefreshCompanyBranding();

            // Bind Dashboard Upcoming Dues columns
            colCustomer.DataPropertyName = "CustomerName";
            colUnit.DataPropertyName = "UnitPurchased";
            colDueDate.DataPropertyName = "DueDate";
            colAmountDue.DataPropertyName = "AmountDue";
            colContact.DataPropertyName = "ContactNumber";

            colDueDate.DefaultCellStyle.Format = "MMM dd, yyyy";
            colAmountDue.DefaultCellStyle.Format = "₱#,##0.00";

            // Bind stock alert columns
            colLowStatus.DataPropertyName = "StockStatus";
            colLowItemID.DataPropertyName = "ItemID";
            colLowBrand.DataPropertyName = "Brand";
            colLowModel.DataPropertyName = "Model";
            colLowType.DataPropertyName = "UnitType";
            colLowHP.DataPropertyName = "Horsepower";
            colLowInverter.DataPropertyName = "InverterStatus";
            colLowStockQty.DataPropertyName = "StockQty";
            colLowThreshold.DataPropertyName = "LowStockThreshold";
            colLowThreshold.Visible = false;

            // Display user info from session
            lblUserInfo.Text = $"👤 {UserSession.FullName} ({UserSession.Role})";

            // Enforce Role-Based Access Control
            if (!UserSession.IsAdmin)
            {
                btnSubUsers.Enabled = false;
                btnSubUsers.Text += " 🔒";
                btnSubMasterData.Enabled = false;
                btnSubMasterData.Text += " 🔒";
                btnSubSystemSettings.Enabled = false;
                btnSubSystemSettings.Text += " 🔒";
            }
            cmbFilter.Items.AddRange(new object[]
{
    "Due Date (Earliest First)",
    "Customer Name (A-Z)",
    "Overdue Only",
    "Due Today",
    "Due This Week"
});
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.SelectedIndex = 0;
            ShowDashboardView();
        }

        // Hide all submenus initially
        private void InitializeSubmenus()
        {
            pnlSubSales.Visible = false;
            pnlSubInventory.Visible = false;
            pnlSubProcurement.Visible = false;
            pnlSubAdmin.Visible = false;
        }

        private void HideSubmenus()
        {
            if (pnlSubSales.Visible) pnlSubSales.Visible = false;
            if (pnlSubInventory.Visible) pnlSubInventory.Visible = false;
            if (pnlSubProcurement.Visible) pnlSubProcurement.Visible = false;
            if (pnlSubAdmin.Visible) pnlSubAdmin.Visible = false;
        }

        private void ToggleSubmenu(Panel subMenu)
        {
            if (!subMenu.Visible)
            {
                HideSubmenus();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }

        public void ShowDashboardView()
        {
            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm = null;
            }
            pnlDashboard.Visible = true;
            lblCurrentViewTitle.Text = "Dashboard Overview & Operations Summary";

            LoadDashboardMetrics();
        }

        public void LoadDashboardMetrics()
        {
            try
            {
                DatabaseHelper.RefreshDelinquencyStatus();
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Total Physical Units in Stock
                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(StockQty), 0) FROM Inventory", conn))
                    {
                        lblCountStock.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Stock alerts include low-stock and out-of-stock products.
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Inventory WHERE StockQty <= ISNULL(LowStockThreshold, 5)", conn))
                    {
                        lblCountLowStock.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Active Installment Contracts, including delinquent accounts
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SalesContracts WHERE ContractStatus IN ('Active', 'Active - Delinquent')", conn))
                    {
                        lblCountContracts.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Overdue Collections (past due date and still unpaid on active contracts)
                    using (SqlCommand cmd = new SqlCommand(@"SELECT COUNT(*)
                                                             FROM InstallmentSchedule s
                                                             INNER JOIN SalesContracts sc ON s.ContractID = sc.ContractID
                                                             WHERE sc.ContractStatus IN ('Active', 'Active - Delinquent')
                                                               AND s.DueDate < CAST(GETDATE() AS DATE)
                                                               AND s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                               AND s.Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')", conn))
                    {
                        lblCountOverdue.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }
                }

                LoadUpcomingCollections();
                LoadLowStockACs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh dashboard and delinquency data: " + ex.Message, "Dashboard Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadLowStockACs()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT CASE WHEN StockQty <= 0 THEN 'Out of Stock' ELSE 'Low Stock' END AS StockStatus,
                                            ItemID,
                                            Brand,
                                            Model,
                                            UnitType,
                                            Horsepower,
                                            InverterStatus,
                                            StockQty,
                                            ISNULL(LowStockThreshold, 5) AS LowStockThreshold
                                     FROM Inventory
                                     WHERE StockQty <= ISNULL(LowStockThreshold, 5)
                                     ORDER BY StockQty ASC, Brand ASC, Model ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvLowStock.DataSource = dt;
                    }
                }
            }
            catch
            {
                // Fallback gracefully if database is busy
            }
        }

        private void ShowAvailableACsPopup()
        {
            ShowMetricDetailsWindow(
                "Available ACs in Stock",
                "In-stock units with an administrator-approved Selling Price.",
                @"SELECT inv.ItemID AS [ID],
                         inv.Brand,
                         COALESCE(inv.Model, '') + CASE
                             WHEN inv.ConditionStatus = 'Repossessed / Second-Hand' THEN ' [SECOND-HAND]'
                             WHEN inv.ConditionStatus = 'Repossessed / Refurbished' THEN ' [REPOSSESSED / REFURBISHED]'
                             ELSE ''
                         END AS [Model],
                         inv.UnitType AS [Type],
                         inv.Horsepower AS [HP],
                         inv.InverterStatus AS [Inverter],
                         inv.SerialNumber AS [Serial #],
                         inv.CashPrice AS [Selling Price],
                         inv.StockQty AS [Physical Stock],
                         reservations.ReservedQty AS [Reserved],
                         inv.StockQty - reservations.ReservedQty AS [Available]
                  FROM Inventory inv
                  CROSS APPLY
                  (
                      SELECT COUNT(*) AS ReservedQty
                      FROM SalesContracts sc
                      WHERE sc.ItemID = inv.ItemID
                        AND sc.InstallationStatus = 'Pending Installation'
                  ) reservations
                  WHERE inv.StockQty > reservations.ReservedQty
                    AND inv.IsSellingPriceApproved = 1
                    AND inv.ConditionStatus IN ('New', 'Used - Inspected', 'Refurbished', 'Repossessed / Second-Hand', 'Repossessed / Refurbished')
                  ORDER BY inv.Brand ASC, inv.Model ASC, inv.Horsepower ASC",
                new[] { "Selling Price" },
                null,
                "AvailableACs");
        }

        private void ShowLowStockACsPopup()
        {
            ShowMetricDetailsWindow(
                "Stock Alerts",
                "Includes Low Stock items and Out of Stock items (zero quantity) at or below their reorder threshold.",
                @"SELECT CASE WHEN StockQty <= 0 THEN 'Out of Stock' ELSE 'Low Stock' END AS [Stock Status],
                         ItemID AS [ID],
                         Brand,
                         Model,
                         UnitType AS [Type],
                         Horsepower AS [HP],
                         InverterStatus AS [Inverter],
                         SerialNumber AS [Serial #],
                         StockQty AS [Stock Left],
                         ISNULL(LowStockThreshold, 5) AS [Alert Threshold]
                  FROM Inventory
                  WHERE StockQty <= ISNULL(LowStockThreshold, 5)
                  ORDER BY StockQty ASC, Brand ASC, Model ASC",
                null,
                null,
                "StockAlerts");
        }

        private void ShowActiveContractsPopup()
        {
            ShowMetricDetailsWindow(
                "Active Installment Contracts",
                "All currently active installment sales contracts",
                @"SELECT sc.ContractID AS [Contract #],
                         c.FullName AS [Customer],
                         c.ContactNumber AS [Contact #],
                         inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS [AC Unit],
                         sc.ContractDate AS [Contract Date],
                         sc.TotalAmount AS [Total Amount],
                         sc.RemainingBalance AS [Remaining Balance],
                         sc.MonthlyAmortization AS [Monthly Due],
                         sc.InstallationStatus AS [Installation]
                  FROM SalesContracts sc
                  INNER JOIN Customers c ON sc.CustomerID = c.CustomerID
                  INNER JOIN Inventory inv ON sc.ItemID = inv.ItemID
                  WHERE sc.ContractStatus IN ('Active', 'Active - Delinquent')
                  ORDER BY sc.ContractID DESC",
                new[] { "Total Amount", "Remaining Balance", "Monthly Due" },
                new[] { "Contract Date" },
                "ActiveContracts");
        }

        private void ShowOverdueCollectionsPopup()
        {
            ShowMetricDetailsWindow(
                "Overdue Collections",
                "Unpaid installment schedules past their due date",
                @"SELECT sc.ContractID AS [Contract #],
                         c.FullName AS [Customer],
                         c.ContactNumber AS [Contact #],
                         inv.Brand + ' ' + inv.Model AS [AC Unit],
                         s.MonthNumber AS [Month #],
                         s.DueDate AS [Due Date],
                         (s.AmountDue + s.PenaltyAmount - s.AmountPaid) AS [Balance Due],
                         DATEDIFF(DAY, s.DueDate, CAST(GETDATE() AS DATE)) AS [Days Overdue]
                  FROM InstallmentSchedule s
                  INNER JOIN SalesContracts sc ON s.ContractID = sc.ContractID
                  INNER JOIN Customers c ON sc.CustomerID = c.CustomerID
                  INNER JOIN Inventory inv ON sc.ItemID = inv.ItemID
                  WHERE sc.ContractStatus IN ('Active', 'Active - Delinquent')
                    AND s.Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                    AND s.AmountDue + s.PenaltyAmount > s.AmountPaid
                    AND s.DueDate < CAST(GETDATE() AS DATE)
                  ORDER BY s.DueDate ASC",
                new[] { "Balance Due" },
                new[] { "Due Date" },
                "OverdueCollections");
        }

        private void ShowMetricDetailsWindow(
            string title,
            string subtitle,
            string query,
            string[] currencyColumns,
            string[] dateColumns,
            string exportPrefix,
            int? thresholdParam = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (thresholdParam.HasValue)
                            cmd.Parameters.AddWithValue("@Threshold", thresholdParam.Value);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (Form popup = new Form())
            {
                popup.Text = title;
                popup.StartPosition = FormStartPosition.CenterParent;
                popup.ClientSize = new Size(920, 520);
                popup.MinimumSize = new Size(680, 380);
                popup.MinimizeBox = false;
                popup.BackColor = Color.FromArgb(240, 244, 250);

                Panel pnlHeaderBar = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 62,
                    BackColor = Color.White,
                    Padding = new Padding(16, 10, 16, 8)
                };

                Label lblHeaderTitle = new Label
                {
                    Text = title,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(28, 61, 115),
                    AutoSize = true,
                    Location = new Point(16, 10)
                };

                Label lblHeaderSub = new Label
                {
                    Text = $"{subtitle}  •  {dt.Rows.Count} record(s)",
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(90, 100, 115),
                    AutoSize = true,
                    Location = new Point(16, 36)
                };

                pnlHeaderBar.Controls.Add(lblHeaderTitle);
                pnlHeaderBar.Controls.Add(lblHeaderSub);

                DataGridView grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None
                };
                UiStyleHelper.StyleDataGridView(grid);

                Panel pnlBottom = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 52,
                    BackColor = Color.White
                };

                Button btnExport = new Button
                {
                    Text = "Export Excel",
                    Size = new Size(120, 32),
                    Location = new Point(16, 10),
                    BackColor = Color.FromArgb(21, 128, 61),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold)
                };
                btnExport.FlatAppearance.BorderSize = 0;
                btnExport.Click += (s, ev) => ExcelExportHelper.ExportDataGridView(popup, grid, exportPrefix, title);

                Button btnClose = new Button
                {
                    Text = "Close",
                    Size = new Size(96, 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Location = new Point(pnlBottom.Width - 112, 10),
                    DialogResult = DialogResult.OK
                };

                pnlBottom.Controls.Add(btnExport);
                pnlBottom.Controls.Add(btnClose);

                popup.Controls.Add(grid);
                popup.Controls.Add(pnlBottom);
                popup.Controls.Add(pnlHeaderBar);
                popup.CancelButton = btnClose;

                grid.DataSource = dt;
                if (currencyColumns != null)
                {
                    foreach (string colName in currencyColumns)
                    {
                        if (grid.Columns.Contains(colName))
                            grid.Columns[colName].DefaultCellStyle.Format = "₱#,##0.00";
                    }
                }
                if (dateColumns != null)
                {
                    foreach (string colName in dateColumns)
                    {
                        if (grid.Columns.Contains(colName))
                            grid.Columns[colName].DefaultCellStyle.Format = "MMM dd, yyyy";
                    }
                }

                popup.ShowDialog(this);
            }
        }

        public void LoadFormIntoPanel(Form childForm, string viewTitle)
        {
            if (activeChildForm != null)
            {
                activeChildForm.Close();
            }

            pnlDashboard.Visible = false;
            activeChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            Size logicalSize = childForm.ClientSize;
            childForm.AutoScroll = true;
            childForm.AutoScrollMinSize = new Size(
                Math.Max(logicalSize.Width, childForm.MinimumSize.Width),
                Math.Max(logicalSize.Height, childForm.MinimumSize.Height));
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            lblCurrentViewTitle.Text = viewTitle;

            childForm.BringToFront();
            childForm.Show();
        }

        // Top-Level Nav Clicks (Accordion Toggles)
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            HideSubmenus();
            ShowDashboardView();
        }

        private void btnNavSales_Click(object sender, EventArgs e)
        {
            ToggleSubmenu(pnlSubSales);
        }

        private void btnNavInventory_Click(object sender, EventArgs e)
        {
            ToggleSubmenu(pnlSubInventory);
        }

        private void btnNavProcurement_Click(object sender, EventArgs e)
        {
            ToggleSubmenu(pnlSubProcurement);
        }

        private void btnNavAdmin_Click(object sender, EventArgs e)
        {
            ToggleSubmenu(pnlSubAdmin);
        }

        private void RefreshCompanyBranding()
        {
            CompanyInfo info = DatabaseHelper.GetCompanyInfo();
            if (!string.IsNullOrWhiteSpace(info.CompanyName))
            {
                string shortName = info.CompanyName.Split(' ')[0];
                lblBrandTitle.Text = shortName.ToUpperInvariant();
                this.Text = $"{info.CompanyName} - Enterprise Installment & Inventory ERP System";
            }
            if (!string.IsNullOrWhiteSpace(info.CompanyTagline))
            {
                lblBrandSub.Text = info.CompanyTagline;
            }
        }

        private void HighlightSidebarButton(Button activeButton)
        {
            Button[] allSubButtons =
            {
                btnSubNewSale, btnSubFullSale, btnSubPayments, btnSubTransactionLog,
                btnSubInstallations, btnSubCustomers, btnSubContractResolutions, btnSubStocks, btnSubPOs,
                btnSubMasterData, btnSubUsers, btnSubSystemSettings
            };
            Color inactiveColor = Color.FromArgb(51, 51, 76);
            Color activeColor = Color.FromArgb(0, 122, 204);
            foreach (Button b in allSubButtons)
            {
                if (b != null)
                    b.BackColor = b == activeButton ? activeColor : inactiveColor;
            }
        }

        // Submenu Action Clicks
        private void btnSubNewSale_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormNewSale(), "New Installment Sale and Contract Generator");
            HighlightSidebarButton(btnSubNewSale);
        }

        private void btnSubFullSale_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormFullSale(), "Full Payment / Cash Sale and Installation");
            HighlightSidebarButton(btnSubFullSale);
        }

        private void btnSubPayments_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormPaymentTracker(), "Payment Collections and Installment Ledger");
            HighlightSidebarButton(btnSubPayments);
        }

        private void btnSubTransactionLog_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormPaymentLog(), "Payment Transaction Log and History");
            HighlightSidebarButton(btnSubTransactionLog);
        }

        private void btnSubInstallations_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormInstallations(), "Job Orders, Deliveries and Physical Stock Deduction");
            HighlightSidebarButton(btnSubInstallations);
        }

        private void btnSubCustomers_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormCustomers(), "Customer Directory and Credit Records");
            HighlightSidebarButton(btnSubCustomers);
        }

        private void btnSubContractResolutions_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormDelinquencyManagement(), "Delinquency Management and Account Recovery");
            HighlightSidebarButton(btnSubContractResolutions);
        }

        private void btnSubStocks_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormInventory(), "AC Inventory and Stock Availability");
            HighlightSidebarButton(btnSubStocks);
        }

        private void btnSubPOs_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormPurchaseOrders(), "Procurement and Purchase Orders");
            HighlightSidebarButton(btnSubPOs);
        }

        private void btnSubMasterData_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormMasterData(), "Master Data Maintenance");
            HighlightSidebarButton(btnSubMasterData);
        }

        private void btnSubUsers_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FormUsers(), "User Account and Role Access Management");
            HighlightSidebarButton(btnSubUsers);
        }

        private void btnSubSystemSettings_Click(object sender, EventArgs e)
        {
            var settingsForm = new FormSystemSettings();
            settingsForm.SettingsSaved += (s, ev) => RefreshCompanyBranding();
            LoadFormIntoPanel(settingsForm, "System, Installment & Company Settings");
            HighlightSidebarButton(btnSubSystemSettings);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UserSession.Clear();
                FormLogin login = new FormLogin();
                login.Show();
                this.Hide();
            }

        }

        private void pnlDashboard_Paint(object sender, PaintEventArgs e)
        {
        }

        public void LoadUpcomingCollections()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string search = txtSearch.Text.Trim();
                    string filter = cmbFilter.SelectedItem?.ToString() ?? "Due Date (Earliest First)";

                    string query = @"
                SELECT  cust.CustomerID,
                        cust.FullName AS CustomerName,
                        inv.Brand + ' ' + inv.Model AS UnitPurchased,
                        s.DueDate,
                        s.AmountDue + s.PenaltyAmount - s.AmountPaid AS AmountDue,
                        cust.ContactNumber
                FROM    InstallmentSchedule s
                INNER JOIN SalesContracts sc ON s.ContractID = sc.ContractID
                INNER JOIN Customers cust ON sc.CustomerID = cust.CustomerID
                INNER JOIN Inventory inv ON sc.ItemID = inv.ItemID
                WHERE   sc.ContractStatus IN ('Active', 'Active - Delinquent')
                        AND s.Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                        AND s.AmountDue + s.PenaltyAmount > s.AmountPaid";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += @" AND (cust.FullName LIKE @Search
                              OR cust.ContactNumber LIKE @Search
                              OR inv.Brand LIKE @Search
                              OR inv.Model LIKE @Search
                              OR CAST(sc.ContractID AS NVARCHAR) LIKE @Search)";
                    }

                    if (filter == "Overdue Only")
                    {
                        query += " AND s.DueDate < CAST(GETDATE() AS DATE)";
                    }
                    else if (filter == "Due Today")
                    {
                        query += " AND CAST(s.DueDate AS DATE) = CAST(GETDATE() AS DATE)";
                    }
                    else if (filter == "Due This Week")
                    {
                        query += " AND s.DueDate >= CAST(GETDATE() AS DATE) AND s.DueDate < DATEADD(DAY, 7, CAST(GETDATE() AS DATE))";
                    }

                    query += filter == "Customer Name (A-Z)"
                        ? " ORDER BY cust.FullName ASC, s.DueDate ASC"
                        : " ORDER BY s.DueDate ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                            cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvUpcomingDues.DataSource = dt;

                        if (dgvUpcomingDues.Columns["CustomerID"] != null)
                            dgvUpcomingDues.Columns["CustomerID"].Visible = false;
                        if (dgvUpcomingDues.Columns["AmountDue"] != null)
                            dgvUpcomingDues.Columns["AmountDue"].DefaultCellStyle.Format = "₱#,##0.00";
                        if (dgvUpcomingDues.Columns["DueDate"] != null)
                            dgvUpcomingDues.Columns["DueDate"].DefaultCellStyle.Format = "MMM dd, yyyy";

                        if (dgvUpcomingDues.Columns["CustomerName"] != null) dgvUpcomingDues.Columns["CustomerName"].HeaderText = "Customer Name";
                        if (dgvUpcomingDues.Columns["UnitPurchased"] != null) dgvUpcomingDues.Columns["UnitPurchased"].HeaderText = "Unit Purchased";
                        if (dgvUpcomingDues.Columns["DueDate"] != null) dgvUpcomingDues.Columns["DueDate"].HeaderText = "Due Date";
                        if (dgvUpcomingDues.Columns["AmountDue"] != null) dgvUpcomingDues.Columns["AmountDue"].HeaderText = "Amount Due";
                        if (dgvUpcomingDues.Columns["ContactNumber"] != null) dgvUpcomingDues.Columns["ContactNumber"].HeaderText = "Contact #";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading collections: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadUpcomingCollections();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUpcomingCollections();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUpcomingCollections(); 
        }

        private void dgvLowStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridViewRow row = dgvLowStock.Rows[e.RowIndex];
            object qtyVal = row.Cells["colLowStockQty"].Value;
            if (qtyVal == null || qtyVal == DBNull.Value) return;

            if (int.TryParse(qtyVal.ToString(), out int qty))
            {
                if (lowStockBoldFont == null)
                    lowStockBoldFont = new Font(dgvLowStock.Font, FontStyle.Bold);

                if (qty <= 0)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.BackColor = Color.MistyRose;
                    e.CellStyle.Font = lowStockBoldFont;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.Font = lowStockBoldFont;
                }
            }
        }

        private void btnExcelLowStock_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(
                this,
                dgvLowStock,
                "StockAlerts",
                "Stock Alerts - Low Stock and Out of Stock Items");
        }

        private void dgvUpcomingDues_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridViewColumn col = dgvUpcomingDues.Columns[e.ColumnIndex];
            if (col.Name != "colDueDate" && col.DataPropertyName != "DueDate") return;

            object val = e.Value ?? dgvUpcomingDues.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            if (val == null || val == DBNull.Value) return;

            if (DateTime.TryParse(val.ToString(), out DateTime due) && due.Date <= DateTime.Today)
            {
                if (dueBoldFont == null)
                    dueBoldFont = new Font(dgvUpcomingDues.Font, FontStyle.Bold);

                e.CellStyle.ForeColor = Color.Red;
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.Font = dueBoldFont;
                e.CellStyle.SelectionForeColor = Color.Red;
                e.CellStyle.SelectionBackColor = Color.MistyRose;
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(
                this,
                dgvUpcomingDues,
                "UpcomingCollections",
                "Upcoming Collections",
                (col, cell) =>
                {
                    bool isDueCol = col.Name == "colDueDate" || col.DataPropertyName == "DueDate";
                    return isDueCol && cell.Value != null && cell.Value != DBNull.Value &&
                           DateTime.TryParse(cell.Value.ToString(), out DateTime due) && due.Date <= DateTime.Today;
                });
        }

        private void btnViewCustomerId_Click(object sender, EventArgs e)
        {
            int custId = 0;
            if (dgvUpcomingDues.CurrentRow != null && dgvUpcomingDues.Columns.Contains("CustomerID") && dgvUpcomingDues.CurrentRow.Cells["CustomerID"].Value != null)
                int.TryParse(dgvUpcomingDues.CurrentRow.Cells["CustomerID"].Value.ToString(), out custId);

            CustomerIdPhotoHelper.ShowCustomerIdByCustomerId(this, custId);
        }

        private void grpMetricOverdue_Enter(object sender, EventArgs e)
        {

        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
