using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace test1
{
    public partial class FormMasterData : Form
    {
        private readonly Dictionary<string, Panel> pages = new Dictionary<string, Panel>();
        private readonly List<Button> navButtons = new List<Button>();

        // Brands
        private int selectedBrandId = 0;
        private TextBox txtBrandName;
        private DataGridView dgvBrands;

        // AC Types
        private int selectedTypeId = 0;
        private TextBox txtTypeName;
        private DataGridView dgvTypes;

        // Horsepower
        private int selectedHpId = 0;
        private TextBox txtHPRating;
        private DataGridView dgvHP;

        // Suppliers & Catalog
        private int selectedSupplierId = 0;
        private int selectedCatalogId = 0;
        private TextBox txtSupName, txtSupPerson, txtSupContact, txtSupEmail, txtSupAddress;
        private DataGridView dgvSuppliers;
        private Label lblSelectedSupplierHeader;
        private Panel pnlSupplierBrandsBox, pnlSupplierCatalogBox;
        private CheckedListBox clbSupplierBrands;
        private ComboBox cmbCatBrand, cmbCatType, cmbCatHP, cmbCatInverter;
        private TextBox txtCatModel;
        private NumericUpDown nudCatCost;
        private DataGridView dgvCatalog;

        // Payment Methods
        private int selectedPayMethodId = 0;
        private TextBox txtPayMethodName;
        private DataGridView dgvPayMethods;

        // Technicians
        private int selectedTechId = 0;
        private TextBox txtTechName, txtTechContact, txtTechSpecialty;
        private DataGridView dgvTechnicians;

        // Service Fees
        private int selectedFeeId = 0;
        private TextBox txtFeeName, txtFeeUnit;
        private NumericUpDown nudFeeAmount;
        private DataGridView dgvFees;

        // Valid ID Types
        private int selectedIdTypeId = 0;
        private TextBox txtIdTypeName;
        private DataGridView dgvIdTypes;

        // Warranty Templates
        private int selectedWarrantyId = 0;
        private TextBox txtWarrantyName, txtWarrantyDesc;
        private NumericUpDown nudPartsMonths, nudCompressorMonths;
        private DataGridView dgvWarranties;

        // Service Areas
        private int selectedAreaId = 0;
        private TextBox txtAreaName, txtCityName;
        private NumericUpDown nudDeliveryFee;
        private DataGridView dgvAreas;

        // Purchase order cancellation reasons
        private int selectedReasonId = 0;
        private ComboBox cmbReasonCategory;
        private TextBox txtReasonText;
        private DataGridView dgvReasons;

        // Installment Plans & Per-Term Rates
        private int selectedPlanId = 0;
        private TextBox txtPlanName;
        private NumericUpDown nudPlanMonths, nudPlanInterest;
        private Label lblPlanTotalPreview;
        private DataGridView dgvPlans;

        // Grace Period & Tiered Penalty Policy
        private NumericUpDown nudPolicyGraceDays, nudPolicyMonth1Penalty, nudPolicyMonth2Penalty, nudPolicyPullOutMonths;
        private ComboBox cmbPolicyPenaltyType;

        public FormMasterData()
        {
            InitializeComponent();
        }

        private void FormMasterData_Load(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper.EnsureEnterpriseSchema();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing master data schema: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UiStyleHelper.ApplyCardBorder(pnlCategoryNav);
            BuildAllPages();
            UiStyleHelper.StyleAllDataGridViews(this);

            LoadBrands();
            LoadUnitTypes();
            LoadHorsepowers();
            LoadSuppliers();
            LoadCatalogUnitTypesDropdown();
            LoadCatalogHPDropdown();
            LoadPaymentMethods();
            LoadTechnicians();
            LoadServiceFees();
            LoadValidIDTypes();
            LoadWarrantyTemplates();
            LoadServiceAreas();
            LoadStatusReasons();
            LoadInstallmentPlans();
            LoadDelinquencyPolicyTab();
            UpdateSupplierWorkspaceEnabled();

            ShowPage("Brands");
        }

        private void BuildAllPages()
        {
            AddModulePage("Brands", "AC Brands", BuildBrandsPage());
            AddModulePage("Types", "AC Types", BuildTypesPage());
            AddModulePage("HP", "Horsepower (HP)", BuildHPPage());
            AddModulePage("Suppliers", "Suppliers & AC Catalog", BuildSuppliersPage());
            AddModulePage("PayMethods", "Payment Methods", BuildPayMethodsPage());
            AddModulePage("InstallmentPlans", "Installment Plans & Rates", BuildInstallmentPlansPage());
            AddModulePage("DelinquencyPolicy", "Grace & Penalty Policy", BuildDelinquencyPolicyPage());
            AddModulePage("Technicians", "Technicians / Installers", BuildTechniciansPage());
            AddModulePage("Fees", "Install & Service Fees", BuildServiceFeesPage());
            AddModulePage("ValidIDs", "Valid ID Types", BuildValidIDsPage());
            AddModulePage("Warranties", "Warranty Templates", BuildWarrantiesPage());
            AddModulePage("Areas", "Service Areas", BuildAreasPage());
            AddModulePage("Reasons", "PO Cancel Reasons", BuildReasonsPage());
        }

        private void AddModulePage(string key, string title, Panel page)
        {
            page.Dock = DockStyle.Fill;
            page.Visible = false;
            pages[key] = page;
            pnlPageHost.Controls.Add(page);

            Button btn = new Button
            {
                Tag = key,
                Text = title,
                Width = 204,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 6, 0),
                Margin = new Padding(0, 2, 0, 2),
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular),
                UseMnemonic = false,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => ShowPage(key);
            navButtons.Add(btn);
            pnlNavButtons.Controls.Add(btn);
        }

        private void ShowPage(string key)
        {
            foreach (var kv in pages)
                kv.Value.Visible = kv.Key == key;

            foreach (Button btn in navButtons)
            {
                bool active = (btn.Tag as string) == key;
                btn.BackColor = active ? UiStyleHelper.BrandBlue : Color.White;
                btn.ForeColor = active ? Color.White : Color.FromArgb(30, 41, 59);
                btn.Font = new Font("Segoe UI", 9.25F, active ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private static Button MakeActionButton(string text, Color backColor, int width = 120)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(width, 32),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Button MakeNeutralButton(string text, int width = 100)
        {
            return new Button
            {
                Text = text,
                Size = new Size(width, 32),
                UseVisualStyleBackColor = true,
                Cursor = Cursors.Hand
            };
        }

        private Panel BuildSimplePage(string title, Panel inputCard, out DataGridView grid)
        {
            Panel page = new Panel { BackColor = Color.FromArgb(240, 244, 250) };

            Label lblHeader = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = UiStyleHelper.BrandBlue
            };

            inputCard.BackColor = Color.White;
            inputCard.Dock = DockStyle.Top;
            UiStyleHelper.ApplyCardBorder(inputCard);

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };

            Panel gridCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
            UiStyleHelper.ApplyCardBorder(gridCard);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            gridCard.Controls.Add(grid);

            page.Controls.Add(gridCard);
            page.Controls.Add(spacer);
            page.Controls.Add(inputCard);
            page.Controls.Add(lblHeader);
            return page;
        }

        // ===================== 1. BRANDS =====================
        private Panel BuildBrandsPage()
        {
            Panel card = new Panel { Height = 64 };
            Label lbl = new Label { Text = "Brand Name:", Location = new Point(16, 21), AutoSize = true };
            txtBrandName = new TextBox { Location = new Point(115, 18), Width = 250 };
            Button btnAdd = MakeActionButton("Add Brand", UiStyleHelper.BrandBlue, 120);
            btnAdd.Location = new Point(380, 15);
            btnAdd.Click += btnAddBrand_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(510, 15);
            btnUpdate.Click += btnUpdateBrand_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(625, 15);
            btnToggle.Click += btnToggleBrand_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(755, 15);
            btnClear.Click += (s, e) => { selectedBrandId = 0; txtBrandName.Clear(); };

            card.Controls.AddRange(new Control[] { lbl, txtBrandName, btnAdd, btnUpdate, btnToggle, btnClear });
            Panel page = BuildSimplePage("AC Brands", card, out dgvBrands);
            dgvBrands.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvBrands.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvBrands.CurrentRow.DataBoundItem).Row;
                selectedBrandId = Convert.ToInt32(row["BrandID"]);
                txtBrandName.Text = row["BrandName"]?.ToString() ?? "";
            };
            return page;
        }

        private void LoadBrands()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT BrandID, BrandName, IsActive FROM Brands ORDER BY BrandName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvBrands.DataSource = dt;
                    if (dgvBrands.Columns.Contains("BrandID")) dgvBrands.Columns["BrandID"].HeaderText = "ID";
                    if (dgvBrands.Columns.Contains("BrandName")) dgvBrands.Columns["BrandName"].HeaderText = "Brand Name";
                    if (dgvBrands.Columns.Contains("IsActive")) dgvBrands.Columns["IsActive"].HeaderText = "Active";
                }
                if (selectedSupplierId > 0) LoadSupplierBrandsChecklist(selectedSupplierId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading brands: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddBrand_Click(object sender, EventArgs e)
        {
            string name = txtBrandName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a Brand Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var check = new SqlCommand("SELECT COUNT(*) FROM Brands WHERE LOWER(BrandName) = LOWER(@Name)", conn))
                    {
                        check.Parameters.AddWithValue("@Name", name);
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show($"Brand '{name}' already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    using (var cmd = new SqlCommand("INSERT INTO Brands (BrandName, IsActive) VALUES (@Name, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedBrandId = 0;
                txtBrandName.Clear();
                LoadBrands();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add brand: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateBrand_Click(object sender, EventArgs e)
        {
            if (selectedBrandId <= 0) { MessageBox.Show("Select a brand row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string newName = txtBrandName.Text.Trim();
            if (string.IsNullOrWhiteSpace(newName)) { MessageBox.Show("Brand Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string oldName = "";
                    using (var g = new SqlCommand("SELECT BrandName FROM Brands WHERE BrandID = @ID", conn))
                    {
                        g.Parameters.AddWithValue("@ID", selectedBrandId);
                        oldName = g.ExecuteScalar()?.ToString() ?? "";
                    }
                    using (var cmd = new SqlCommand("UPDATE Brands SET BrandName = @Name WHERE BrandID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedBrandId);
                        cmd.Parameters.AddWithValue("@Name", newName);
                        cmd.ExecuteNonQuery();
                    }
                    if (!string.IsNullOrEmpty(oldName) && !oldName.Equals(newName, StringComparison.Ordinal))
                    {
                        using (var sync = new SqlCommand("UPDATE SupplierCatalog SET Brand = @New WHERE Brand = @Old", conn))
                        {
                            sync.Parameters.AddWithValue("@New", newName);
                            sync.Parameters.AddWithValue("@Old", oldName);
                            sync.ExecuteNonQuery();
                        }
                    }
                }
                selectedBrandId = 0;
                txtBrandName.Clear();
                LoadBrands();
                if (selectedSupplierId > 0) LoadSupplierCatalog(selectedSupplierId);
            }
            catch (Exception ex) { MessageBox.Show("Failed to update brand: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnToggleBrand_Click(object sender, EventArgs e)
        {
            if (selectedBrandId <= 0) { MessageBox.Show("Select a brand row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE Brands SET IsActive = CASE WHEN ISNULL(IsActive, 1) = 1 THEN 0 ELSE 1 END WHERE BrandID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedBrandId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadBrands();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle brand: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 2. AC TYPES =====================
        private Panel BuildTypesPage()
        {
            Panel card = new Panel { Height = 64 };
            Label lbl = new Label { Text = "AC Type Name:", Location = new Point(16, 21), AutoSize = true };
            txtTypeName = new TextBox { Location = new Point(125, 18), Width = 250 };
            Button btnAdd = MakeActionButton("Add AC Type", UiStyleHelper.BrandBlue, 120);
            btnAdd.Location = new Point(390, 15);
            btnAdd.Click += btnAddType_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(520, 15);
            btnUpdate.Click += btnUpdateType_Click;

            Button btnDelete = MakeActionButton("Delete", Color.FromArgb(185, 28, 28), 95);
            btnDelete.Location = new Point(635, 15);
            btnDelete.Click += btnDeleteType_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(740, 15);
            btnClear.Click += (s, e) => { selectedTypeId = 0; txtTypeName.Clear(); };

            card.Controls.AddRange(new Control[] { lbl, txtTypeName, btnAdd, btnUpdate, btnDelete, btnClear });
            Panel page = BuildSimplePage("AC Unit Types", card, out dgvTypes);
            dgvTypes.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvTypes.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvTypes.CurrentRow.DataBoundItem).Row;
                selectedTypeId = Convert.ToInt32(row["TypeID"]);
                txtTypeName.Text = row["TypeName"]?.ToString() ?? "";
            };
            return page;
        }

        private void LoadUnitTypes()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT TypeID, TypeName FROM UnitTypes ORDER BY TypeName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvTypes.DataSource = dt;
                    if (dgvTypes.Columns.Contains("TypeID")) dgvTypes.Columns["TypeID"].HeaderText = "ID";
                    if (dgvTypes.Columns.Contains("TypeName")) dgvTypes.Columns["TypeName"].HeaderText = "AC Type";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading AC types: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddType_Click(object sender, EventArgs e)
        {
            string name = txtTypeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Please enter an AC Type name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO UnitTypes (TypeName) VALUES (@Name)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedTypeId = 0; txtTypeName.Clear();
                LoadUnitTypes(); LoadCatalogUnitTypesDropdown();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add AC type: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateType_Click(object sender, EventArgs e)
        {
            if (selectedTypeId <= 0) { MessageBox.Show("Select an AC Type row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string name = txtTypeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("AC Type Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE UnitTypes SET TypeName = @Name WHERE TypeID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedTypeId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedTypeId = 0; txtTypeName.Clear();
                LoadUnitTypes(); LoadCatalogUnitTypesDropdown();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update AC type: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDeleteType_Click(object sender, EventArgs e)
        {
            if (selectedTypeId <= 0) { MessageBox.Show("Select an AC Type row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string name = txtTypeName.Text.Trim();
            if (MessageBox.Show($"Delete AC Type '{name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var check = new SqlCommand("SELECT (SELECT COUNT(*) FROM Inventory WHERE UnitType = @Name) + (SELECT COUNT(*) FROM SupplierCatalog WHERE UnitType = @Name)", conn))
                    {
                        check.Parameters.AddWithValue("@Name", name);
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Cannot delete this AC Type because it is used by inventory or supplier models.", "In Use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    using (var cmd = new SqlCommand("DELETE FROM UnitTypes WHERE TypeID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedTypeId);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedTypeId = 0; txtTypeName.Clear();
                LoadUnitTypes(); LoadCatalogUnitTypesDropdown();
            }
            catch (Exception ex) { MessageBox.Show("Failed to delete AC type: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 3. HORSEPOWER =====================
        private Panel BuildHPPage()
        {
            Panel card = new Panel { Height = 64 };
            Label lbl = new Label { Text = "HP Rating:", Location = new Point(16, 21), AutoSize = true };
            txtHPRating = new TextBox { Location = new Point(105, 18), Width = 250 };
            Button btnAdd = MakeActionButton("Add HP Rating", UiStyleHelper.BrandBlue, 125);
            btnAdd.Location = new Point(370, 15);
            btnAdd.Click += btnAddHP_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(505, 15);
            btnUpdate.Click += btnUpdateHP_Click;

            Button btnDelete = MakeActionButton("Delete", Color.FromArgb(185, 28, 28), 95);
            btnDelete.Location = new Point(620, 15);
            btnDelete.Click += btnDeleteHP_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(725, 15);
            btnClear.Click += (s, e) => { selectedHpId = 0; txtHPRating.Clear(); };

            card.Controls.AddRange(new Control[] { lbl, txtHPRating, btnAdd, btnUpdate, btnDelete, btnClear });
            Panel page = BuildSimplePage("Horsepower (HP) Ratings", card, out dgvHP);
            dgvHP.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvHP.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvHP.CurrentRow.DataBoundItem).Row;
                selectedHpId = Convert.ToInt32(row["HPID"]);
                txtHPRating.Text = row["HPRating"]?.ToString() ?? "";
            };
            return page;
        }

        private void LoadHorsepowers()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT HPID, HPRating FROM HorsepowerOptions ORDER BY HPID", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvHP.DataSource = dt;
                    if (dgvHP.Columns.Contains("HPID")) dgvHP.Columns["HPID"].HeaderText = "ID";
                    if (dgvHP.Columns.Contains("HPRating")) dgvHP.Columns["HPRating"].HeaderText = "HP Rating";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading HP ratings: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddHP_Click(object sender, EventArgs e)
        {
            string rating = txtHPRating.Text.Trim();
            if (string.IsNullOrWhiteSpace(rating)) { MessageBox.Show("Enter an HP rating (e.g. '2.5 HP').", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO HorsepowerOptions (HPRating) VALUES (@Rating)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Rating", rating);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedHpId = 0; txtHPRating.Clear();
                LoadHorsepowers(); LoadCatalogHPDropdown();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add HP rating: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateHP_Click(object sender, EventArgs e)
        {
            if (selectedHpId <= 0) { MessageBox.Show("Select an HP row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string rating = txtHPRating.Text.Trim();
            if (string.IsNullOrWhiteSpace(rating)) { MessageBox.Show("HP Rating cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE HorsepowerOptions SET HPRating = @Rating WHERE HPID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedHpId);
                        cmd.Parameters.AddWithValue("@Rating", rating);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedHpId = 0; txtHPRating.Clear();
                LoadHorsepowers(); LoadCatalogHPDropdown();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update HP rating: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDeleteHP_Click(object sender, EventArgs e)
        {
            if (selectedHpId <= 0) { MessageBox.Show("Select an HP row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string rating = txtHPRating.Text.Trim();
            if (MessageBox.Show($"Delete HP Rating '{rating}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var check = new SqlCommand("SELECT (SELECT COUNT(*) FROM Inventory WHERE Horsepower = @Rating) + (SELECT COUNT(*) FROM SupplierCatalog WHERE Horsepower = @Rating)", conn))
                    {
                        check.Parameters.AddWithValue("@Rating", rating);
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Cannot delete this HP rating because it is used by inventory or supplier models.", "In Use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    using (var cmd = new SqlCommand("DELETE FROM HorsepowerOptions WHERE HPID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedHpId);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedHpId = 0; txtHPRating.Clear();
                LoadHorsepowers(); LoadCatalogHPDropdown();
            }
            catch (Exception ex) { MessageBox.Show("Failed to delete HP rating: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 4. SUPPLIERS & AC CATALOG (NON-OVERLAPPING TOP/BOTTOM LAYOUT) =====================
        private Panel BuildSuppliersPage()
        {
            Panel page = new Panel { BackColor = Color.FromArgb(240, 244, 250) };

            TableLayoutPanel tlpRoot = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

            // --- TOP CARD: Suppliers Directory (Form Left, Grid Right) ---
            Panel topCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 0, 8)
            };
            UiStyleHelper.ApplyCardBorder(topCard);

            TableLayoutPanel tlpSupTop = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            tlpSupTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 365F));
            tlpSupTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSupTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel pnlSupForm = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0), AutoScroll = true };
            Label lblSupTitle = new Label
            {
                Text = "Suppliers Directory",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = UiStyleHelper.BrandBlue,
                Location = new Point(2, 2),
                AutoSize = true
            };

            Label l1 = new Label { Text = "Company:", Location = new Point(2, 32), AutoSize = true };
            txtSupName = new TextBox { Location = new Point(108, 29), Width = 240 };
            Label l2 = new Label { Text = "Contact Person:", Location = new Point(2, 62), AutoSize = true };
            txtSupPerson = new TextBox { Location = new Point(108, 59), Width = 240 };
            Label l3 = new Label { Text = "Contact No.:", Location = new Point(2, 92), AutoSize = true };
            txtSupContact = new TextBox { Location = new Point(108, 89), Width = 240 };
            Label lEmail = new Label { Text = "Email:", Location = new Point(2, 122), AutoSize = true };
            txtSupEmail = new TextBox { Location = new Point(108, 119), Width = 240 };
            Label l4 = new Label { Text = "Address:", Location = new Point(2, 152), AutoSize = true };
            txtSupAddress = new TextBox { Location = new Point(108, 149), Width = 240 };

            Button btnAddSup = MakeActionButton("Add Supplier", UiStyleHelper.BrandBlue, 110);
            btnAddSup.Location = new Point(2, 186);
            btnAddSup.Click += btnAddSupplier_Click;

            Button btnUpdSup = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 95);
            btnUpdSup.Location = new Point(120, 186);
            btnUpdSup.Click += btnUpdateSupplier_Click;

            Button btnClrSup = MakeNeutralButton("Clear", 80);
            btnClrSup.Location = new Point(223, 186);
            btnClrSup.Click += btnClearSupplier_Click;

            pnlSupForm.Controls.AddRange(new Control[]
            {
                lblSupTitle, l1, txtSupName, l2, txtSupPerson, l3, txtSupContact, lEmail, txtSupEmail, l4, txtSupAddress,
                btnAddSup, btnUpdSup, btnClrSup
            });

            dgvSuppliers = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvSuppliers.CellClick += dgvSuppliers_CellClick;

            tlpSupTop.Controls.Add(pnlSupForm, 0, 0);
            tlpSupTop.Controls.Add(dgvSuppliers, 1, 0);
            topCard.Controls.Add(tlpSupTop);

            // --- BOTTOM CARD: Selected Supplier's Brands & AC Models ---
            Panel bottomCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10),
                Margin = new Padding(0)
            };
            UiStyleHelper.ApplyCardBorder(bottomCard);

            lblSelectedSupplierHeader = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = UiStyleHelper.BrandBlue,
                Text = "Select a supplier above to manage its Brands and AC Models"
            };

            TableLayoutPanel tlpSupBottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            tlpSupBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 235F));
            tlpSupBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSupBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Bottom-Left: Brands Carried
            pnlSupplierBrandsBox = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 10, 0)
            };
            UiStyleHelper.ApplyCardBorder(pnlSupplierBrandsBox);

            Label lblBrandsBox = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Text = "Brands Carried"
            };
            clbSupplierBrands = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                CheckOnClick = true
            };
            Button btnSaveBrands = MakeActionButton("Save Brands", UiStyleHelper.BrandBlue, 120);
            btnSaveBrands.Dock = DockStyle.Bottom;
            btnSaveBrands.Height = 32;
            btnSaveBrands.Click += btnSaveSupplierBrands_Click;

            Panel brandSpacer = new Panel { Dock = DockStyle.Bottom, Height = 6, BackColor = Color.Transparent };
            pnlSupplierBrandsBox.Controls.Add(clbSupplierBrands);
            pnlSupplierBrandsBox.Controls.Add(brandSpacer);
            pnlSupplierBrandsBox.Controls.Add(btnSaveBrands);
            pnlSupplierBrandsBox.Controls.Add(lblBrandsBox);

            // Bottom-Right: AC Models Supplied
            pnlSupplierCatalogBox = new Panel { Dock = DockStyle.Fill };

            FlowLayoutPanel flpCatInputs = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(0, 0, 0, 6)
            };

            flpCatInputs.Controls.Add(MakeLabeledField("Brand:", cmbCatBrand = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 }));
            flpCatInputs.Controls.Add(MakeLabeledField("Model:", txtCatModel = new TextBox { Width = 175 }));
            flpCatInputs.Controls.Add(MakeLabeledField("AC Type:", cmbCatType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 }));
            flpCatInputs.Controls.Add(MakeLabeledField("HP:", cmbCatHP = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 95 }));
            cmbCatInverter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
            cmbCatInverter.Items.AddRange(new object[] { "Inverter", "Non-Inverter" });
            flpCatInputs.Controls.Add(MakeLabeledField("Inverter:", cmbCatInverter));
            nudCatCost = new NumericUpDown { DecimalPlaces = 2, Maximum = 500000, ThousandsSeparator = true, Width = 115 };
            flpCatInputs.Controls.Add(MakeLabeledField("Cost (₱):", nudCatCost));

            FlowLayoutPanel flpCatBtns = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                WrapContents = false
            };
            Button btnAddCat = MakeActionButton("Add AC Model", UiStyleHelper.BrandBlue, 120);
            btnAddCat.Click += btnAddCatalogItem_Click;
            Button btnUpdCat = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 90);
            btnUpdCat.Click += btnUpdateCatalogItem_Click;
            Button btnTogCat = MakeNeutralButton("Toggle Active", 110);
            btnTogCat.Height = 32;
            btnTogCat.Click += btnToggleCatalogItem_Click;
            Button btnDelCat = MakeActionButton("Remove", Color.FromArgb(185, 28, 28), 85);
            btnDelCat.Click += btnDeleteCatalogItem_Click;
            Button btnClrCat = MakeNeutralButton("Clear", 75);
            btnClrCat.Click += btnClearCatalog_Click;

            flpCatBtns.Controls.AddRange(new Control[] { btnAddCat, btnUpdCat, btnTogCat, btnDelCat, btnClrCat });

            dgvCatalog = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvCatalog.CellClick += dgvCatalog_CellClick;
            dgvCatalog.CellFormatting += dgvCatalog_CellFormatting;

            pnlSupplierCatalogBox.Controls.Add(dgvCatalog);
            pnlSupplierCatalogBox.Controls.Add(flpCatBtns);
            pnlSupplierCatalogBox.Controls.Add(flpCatInputs);

            tlpSupBottom.Controls.Add(pnlSupplierBrandsBox, 0, 0);
            tlpSupBottom.Controls.Add(pnlSupplierCatalogBox, 1, 0);
            bottomCard.Controls.Add(tlpSupBottom);
            bottomCard.Controls.Add(lblSelectedSupplierHeader);

            tlpRoot.Controls.Add(topCard, 0, 0);
            tlpRoot.Controls.Add(bottomCard, 0, 1);
            page.Controls.Add(tlpRoot);
            return page;
        }

        private static Panel MakeLabeledField(string label, Control input)
        {
            Panel p = new Panel { Height = 30, Width = input.Width + 68, Margin = new Padding(0, 2, 8, 2) };
            Label lbl = new Label { Text = label, AutoSize = true, Location = new Point(0, 6) };
            input.Location = new Point(62, 3);
            p.Controls.Add(lbl);
            p.Controls.Add(input);
            return p;
        }

        private void LoadSuppliers()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT SupplierID, SupplierName, ContactPerson, ContactNumber, Email, Address FROM Suppliers ORDER BY SupplierName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvSuppliers.DataSource = dt;
                    if (dgvSuppliers.Columns.Contains("SupplierID")) { dgvSuppliers.Columns["SupplierID"].HeaderText = "ID"; dgvSuppliers.Columns["SupplierID"].FillWeight = 35; }
                    if (dgvSuppliers.Columns.Contains("SupplierName")) dgvSuppliers.Columns["SupplierName"].HeaderText = "Supplier";
                    if (dgvSuppliers.Columns.Contains("ContactPerson")) dgvSuppliers.Columns["ContactPerson"].HeaderText = "Contact";
                    if (dgvSuppliers.Columns.Contains("ContactNumber")) dgvSuppliers.Columns["ContactNumber"].HeaderText = "Phone";
                    if (dgvSuppliers.Columns.Contains("Email")) dgvSuppliers.Columns["Email"].HeaderText = "Email";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading suppliers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSuppliers.CurrentRow == null) return;
            DataRow row = ((DataRowView)dgvSuppliers.CurrentRow.DataBoundItem).Row;
            selectedSupplierId = Convert.ToInt32(row["SupplierID"]);
            txtSupName.Text = row["SupplierName"]?.ToString() ?? "";
            txtSupPerson.Text = row["ContactPerson"]?.ToString() ?? "";
            txtSupContact.Text = row["ContactNumber"]?.ToString() ?? "";
            txtSupEmail.Text = row["Email"]?.ToString() ?? "";
            txtSupAddress.Text = row["Address"]?.ToString() ?? "";

            lblSelectedSupplierHeader.Text = $"Managing Supplier: {txtSupName.Text}";
            btnClearCatalog_Click(null, null);
            LoadSupplierBrandsChecklist(selectedSupplierId);
            LoadCatalogBrandsDropdown(selectedSupplierId);
            LoadSupplierCatalog(selectedSupplierId);
            UpdateSupplierWorkspaceEnabled();
        }

        private void UpdateSupplierWorkspaceEnabled()
        {
            bool hasSupplier = selectedSupplierId > 0;
            pnlSupplierBrandsBox.Enabled = hasSupplier;
            pnlSupplierCatalogBox.Enabled = hasSupplier;
            if (!hasSupplier)
            {
                lblSelectedSupplierHeader.Text = "Select a supplier above to manage its Brands and AC Models";
                clbSupplierBrands.Items.Clear();
                cmbCatBrand.DataSource = null;
                dgvCatalog.DataSource = null;
            }
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            string name = txtSupName.Text.Trim();
            string person = txtSupPerson.Text.Trim();
            string contact = txtSupContact.Text.Trim();
            string email = txtSupEmail.Text.Trim();
            string address = txtSupAddress.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(contact) || string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Company Name, Contact No., and Address are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int newId;
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"INSERT INTO Suppliers (SupplierName, ContactPerson, ContactNumber, Email, Address) OUTPUT INSERTED.SupplierID VALUES (@Name, @Person, @Contact, @Email, @Address)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Person", string.IsNullOrWhiteSpace(person) ? (object)DBNull.Value : person);
                        cmd.Parameters.AddWithValue("@Contact", contact);
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                        cmd.Parameters.AddWithValue("@Address", address);
                        newId = (int)cmd.ExecuteScalar();
                    }
                }
                LoadSuppliers();
                selectedSupplierId = newId;
                lblSelectedSupplierHeader.Text = $"Managing Supplier: {name}";
                LoadSupplierBrandsChecklist(selectedSupplierId);
                LoadCatalogBrandsDropdown(selectedSupplierId);
                LoadSupplierCatalog(selectedSupplierId);
                UpdateSupplierWorkspaceEnabled();
                MessageBox.Show($"Supplier '{name}' added. Check its brands and add AC models below.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Failed to add supplier: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateSupplier_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId <= 0) { MessageBox.Show("Select a supplier row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string name = txtSupName.Text.Trim();
            string person = txtSupPerson.Text.Trim();
            string contact = txtSupContact.Text.Trim();
            string email = txtSupEmail.Text.Trim();
            string address = txtSupAddress.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(contact) || string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Company Name, Contact No., and Address are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"UPDATE Suppliers SET SupplierName=@Name, ContactPerson=@Person, ContactNumber=@Contact, Email=@Email, Address=@Address WHERE SupplierID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedSupplierId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Person", string.IsNullOrWhiteSpace(person) ? (object)DBNull.Value : person);
                        cmd.Parameters.AddWithValue("@Contact", contact);
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.ExecuteNonQuery();
                    }
                }
                lblSelectedSupplierHeader.Text = $"Managing Supplier: {name}";
                LoadSuppliers();
                MessageBox.Show("Supplier updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Failed to update supplier: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnClearSupplier_Click(object sender, EventArgs e)
        {
            selectedSupplierId = 0;
            txtSupName.Clear(); txtSupPerson.Clear(); txtSupContact.Clear(); txtSupEmail.Clear(); txtSupAddress.Clear();
            btnClearCatalog_Click(null, null);
            UpdateSupplierWorkspaceEnabled();
        }

        private void LoadSupplierBrandsChecklist(int supplierId)
        {
            try
            {
                var linked = new HashSet<int>();
                var all = new List<BrandOption>();
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var c1 = new SqlCommand("SELECT BrandID FROM SupplierBrands WHERE SupplierID = @SupplierID", conn))
                    {
                        c1.Parameters.AddWithValue("@SupplierID", supplierId);
                        using (var r = c1.ExecuteReader()) while (r.Read()) linked.Add(Convert.ToInt32(r["BrandID"]));
                    }
                    using (var c2 = new SqlCommand("SELECT BrandID, BrandName FROM Brands WHERE ISNULL(IsActive, 1) = 1 ORDER BY BrandName", conn))
                    using (var r = c2.ExecuteReader())
                    {
                        while (r.Read()) all.Add(new BrandOption { BrandID = Convert.ToInt32(r["BrandID"]), BrandName = r["BrandName"].ToString() });
                    }
                }
                clbSupplierBrands.Items.Clear();
                foreach (var b in all)
                {
                    int idx = clbSupplierBrands.Items.Add(b);
                    if (linked.Contains(b.BrandID)) clbSupplierBrands.SetItemChecked(idx, true);
                }
            }
            catch { }
        }

        private void btnSaveSupplierBrands_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId <= 0) return;
            var checkedIds = new HashSet<int>();
            var checkedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (object item in clbSupplierBrands.CheckedItems)
            {
                if (item is BrandOption b)
                {
                    checkedIds.Add(b.BrandID);
                    checkedNames.Add(b.BrandName);
                }
            }

            // Warn clearly if an unchecked brand still has AC models in this supplier's catalog
            try
            {
                var affectedBrands = new List<string>();
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT DISTINCT Brand FROM SupplierCatalog WHERE SupplierID = @SupplierID AND ISNULL(IsActive, 1) = 1", conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                string br = r["Brand"]?.ToString() ?? "";
                                if (!string.IsNullOrEmpty(br) && !checkedNames.Contains(br))
                                    affectedBrands.Add(br);
                            }
                        }
                    }
                }

                if (affectedBrands.Count > 0)
                {
                    DialogResult confirm = MessageBox.Show(
                        $"You unchecked brand(s) that still have AC models in this supplier's catalog:\n• {string.Join("\n• ", affectedBrands)}\n\nThose models will be marked as 'Unlinked Brand' and blocked from new Purchase Orders (existing inventory and past PO history remain intact).\n\nProceed?",
                        "Confirm Brand Unlink",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (confirm != DialogResult.Yes)
                    {
                        LoadSupplierBrandsChecklist(selectedSupplierId);
                        return;
                    }
                }
            }
            catch { }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var trans = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var del = new SqlCommand("DELETE FROM SupplierBrands WHERE SupplierID = @SupplierID", conn, trans))
                            {
                                del.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                                del.ExecuteNonQuery();
                            }
                            foreach (int brandId in checkedIds)
                            {
                                using (var ins = new SqlCommand("INSERT INTO SupplierBrands (SupplierID, BrandID) VALUES (@SupplierID, @BrandID)", conn, trans))
                                {
                                    ins.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                                    ins.Parameters.AddWithValue("@BrandID", brandId);
                                    ins.ExecuteNonQuery();
                                }
                            }
                            trans.Commit();
                        }
                        catch { trans.Rollback(); throw; }
                    }
                }
                LoadCatalogBrandsDropdown(selectedSupplierId);
                LoadSupplierCatalog(selectedSupplierId);
                MessageBox.Show("Supplier brands updated. Only active & checked brands can be ordered in Purchase Orders.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Failed to save supplier brands: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LoadCatalogBrandsDropdown(int supplierId)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT b.BrandName FROM SupplierBrands sb INNER JOIN Brands b ON sb.BrandID = b.BrandID WHERE sb.SupplierID = @SupplierID AND ISNULL(b.IsActive, 1) = 1 ORDER BY b.BrandName";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        var da = new SqlDataAdapter(cmd);
                        var dt = new DataTable();
                        da.Fill(dt);
                        cmbCatBrand.DisplayMember = "BrandName";
                        cmbCatBrand.ValueMember = "BrandName";
                        cmbCatBrand.DataSource = dt;
                        if (dt.Rows.Count > 0) cmbCatBrand.SelectedIndex = 0;
                    }
                }
            }
            catch { }
        }

        private void LoadCatalogUnitTypesDropdown()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT TypeName FROM UnitTypes ORDER BY TypeName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    cmbCatType.DisplayMember = "TypeName";
                    cmbCatType.ValueMember = "TypeName";
                    cmbCatType.DataSource = dt;
                    if (dt.Rows.Count > 0) cmbCatType.SelectedIndex = 0;
                }
            }
            catch { }
        }

        private void LoadCatalogHPDropdown()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT HPRating FROM HorsepowerOptions ORDER BY HPID", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    cmbCatHP.DisplayMember = "HPRating";
                    cmbCatHP.ValueMember = "HPRating";
                    cmbCatHP.DataSource = dt;
                    if (dt.Rows.Count > 0) cmbCatHP.SelectedIndex = 0;
                }
            }
            catch { }
        }

        private void LoadSupplierCatalog(int supplierId)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT  cat.CatalogID,
                                cat.Brand,
                                cat.ModelName,
                                cat.UnitType,
                                cat.Horsepower,
                                cat.InverterStatus,
                                cat.WholesaleCost,
                                CASE
                                    WHEN b.BrandID IS NOT NULL AND ISNULL(b.IsActive, 1) = 0 THEN 'Brand Disabled'
                                    WHEN sb.SupplierBrandID IS NULL THEN 'Unlinked Brand'
                                    WHEN ISNULL(cat.IsActive, 1) = 0 THEN 'Inactive'
                                    ELSE 'Orderable'
                                END AS OrderStatus
                        FROM SupplierCatalog cat
                        LEFT JOIN Brands b ON LOWER(b.BrandName) = LOWER(cat.Brand)
                        LEFT JOIN SupplierBrands sb ON sb.SupplierID = cat.SupplierID AND sb.BrandID = b.BrandID
                        WHERE cat.SupplierID = @SupplierID
                        ORDER BY cat.Brand, cat.ModelName, cat.Horsepower";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        var da = new SqlDataAdapter(cmd);
                        var dt = new DataTable();
                        da.Fill(dt);
                        dgvCatalog.DataSource = dt;
                        if (dgvCatalog.Columns.Contains("CatalogID")) { dgvCatalog.Columns["CatalogID"].HeaderText = "ID"; dgvCatalog.Columns["CatalogID"].FillWeight = 35; }
                        if (dgvCatalog.Columns.Contains("ModelName")) dgvCatalog.Columns["ModelName"].HeaderText = "Model";
                        if (dgvCatalog.Columns.Contains("UnitType")) dgvCatalog.Columns["UnitType"].HeaderText = "Type";
                        if (dgvCatalog.Columns.Contains("Horsepower")) dgvCatalog.Columns["Horsepower"].HeaderText = "HP";
                        if (dgvCatalog.Columns.Contains("InverterStatus")) dgvCatalog.Columns["InverterStatus"].HeaderText = "Inverter";
                        if (dgvCatalog.Columns.Contains("WholesaleCost")) { dgvCatalog.Columns["WholesaleCost"].HeaderText = "Cost"; dgvCatalog.Columns["WholesaleCost"].DefaultCellStyle.Format = "₱#,##0.00"; }
                        if (dgvCatalog.Columns.Contains("OrderStatus")) dgvCatalog.Columns["OrderStatus"].HeaderText = "Status";
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading supplier models: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dgvCatalog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvCatalog.Columns.Contains("OrderStatus")) return;
            string status = dgvCatalog.Rows[e.RowIndex].Cells["OrderStatus"].Value?.ToString() ?? "";
            if (!status.Equals("Orderable", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
                e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        private void btnToggleCatalogItem_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId <= 0 || selectedCatalogId <= 0) { MessageBox.Show("Select an AC model row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE SupplierCatalog SET IsActive = CASE WHEN ISNULL(IsActive, 1) = 1 THEN 0 ELSE 1 END, UpdatedAt = GETDATE() WHERE CatalogID = @CatalogID AND SupplierID = @SupplierID", conn))
                    {
                        cmd.Parameters.AddWithValue("@CatalogID", selectedCatalogId);
                        cmd.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadSupplierCatalog(selectedSupplierId);
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle AC model status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dgvCatalog_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCatalog.CurrentRow == null) return;
            DataRow row = ((DataRowView)dgvCatalog.CurrentRow.DataBoundItem).Row;
            selectedCatalogId = Convert.ToInt32(row["CatalogID"]);
            cmbCatBrand.Text = row["Brand"]?.ToString() ?? "";
            txtCatModel.Text = row["ModelName"]?.ToString() ?? "";
            cmbCatType.Text = row["UnitType"]?.ToString() ?? "";
            cmbCatHP.Text = row["Horsepower"]?.ToString() ?? "";
            cmbCatInverter.Text = row["InverterStatus"]?.ToString() ?? "Inverter";
            if (decimal.TryParse(row["WholesaleCost"]?.ToString(), out decimal cost))
                nudCatCost.Value = Math.Min(nudCatCost.Maximum, Math.Max(nudCatCost.Minimum, cost));
        }

        private void btnAddCatalogItem_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId <= 0) { MessageBox.Show("Select a supplier first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(cmbCatBrand.Text)) { MessageBox.Show("Check at least one Brand for this supplier and click 'Save Brands' first.", "Brand Required", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(txtCatModel.Text) || nudCatCost.Value <= 0) { MessageBox.Show("Enter a Model Name and Wholesale Cost > 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"INSERT INTO SupplierCatalog (SupplierID, Brand, ModelName, UnitType, Horsepower, InverterStatus, WholesaleCost, AvailableStock, UpdatedAt) VALUES (@SupplierID, @Brand, @ModelName, @UnitType, @Horsepower, @InverterStatus, @WholesaleCost, 0, GETDATE())", conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                        cmd.Parameters.AddWithValue("@Brand", cmbCatBrand.Text.Trim());
                        cmd.Parameters.AddWithValue("@ModelName", txtCatModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@UnitType", cmbCatType.Text.Trim());
                        cmd.Parameters.AddWithValue("@Horsepower", cmbCatHP.Text.Trim());
                        cmd.Parameters.AddWithValue("@InverterStatus", cmbCatInverter.Text.Trim());
                        cmd.Parameters.AddWithValue("@WholesaleCost", nudCatCost.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                btnClearCatalog_Click(null, null);
                LoadSupplierCatalog(selectedSupplierId);
            }
            catch (Exception ex) { MessageBox.Show("Failed to add AC model: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateCatalogItem_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId <= 0 || selectedCatalogId <= 0) { MessageBox.Show("Select an AC model row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(cmbCatBrand.Text) || string.IsNullOrWhiteSpace(txtCatModel.Text)) { MessageBox.Show("Brand and Model are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"UPDATE SupplierCatalog SET Brand=@Brand, ModelName=@ModelName, UnitType=@UnitType, Horsepower=@Horsepower, InverterStatus=@InverterStatus, WholesaleCost=@WholesaleCost, UpdatedAt=GETDATE() WHERE CatalogID=@CatalogID AND SupplierID=@SupplierID", conn))
                    {
                        cmd.Parameters.AddWithValue("@CatalogID", selectedCatalogId);
                        cmd.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                        cmd.Parameters.AddWithValue("@Brand", cmbCatBrand.Text.Trim());
                        cmd.Parameters.AddWithValue("@ModelName", txtCatModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@UnitType", cmbCatType.Text.Trim());
                        cmd.Parameters.AddWithValue("@Horsepower", cmbCatHP.Text.Trim());
                        cmd.Parameters.AddWithValue("@InverterStatus", cmbCatInverter.Text.Trim());
                        cmd.Parameters.AddWithValue("@WholesaleCost", nudCatCost.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                btnClearCatalog_Click(null, null);
                LoadSupplierCatalog(selectedSupplierId);
            }
            catch (Exception ex) { MessageBox.Show("Failed to update AC model: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDeleteCatalogItem_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId <= 0 || selectedCatalogId <= 0) { MessageBox.Show("Select an AC model row to remove.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show($"Remove '{cmbCatBrand.Text} {txtCatModel.Text}' from this supplier?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("DELETE FROM SupplierCatalog WHERE CatalogID = @CatalogID AND SupplierID = @SupplierID", conn))
                    {
                        cmd.Parameters.AddWithValue("@CatalogID", selectedCatalogId);
                        cmd.Parameters.AddWithValue("@SupplierID", selectedSupplierId);
                        cmd.ExecuteNonQuery();
                    }
                }
                btnClearCatalog_Click(null, null);
                LoadSupplierCatalog(selectedSupplierId);
            }
            catch (Exception ex) { MessageBox.Show("Failed to remove AC model: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnClearCatalog_Click(object sender, EventArgs e)
        {
            selectedCatalogId = 0;
            txtCatModel.Clear();
            nudCatCost.Value = 0;
            if (cmbCatType.Items.Count > 0) cmbCatType.SelectedIndex = 0;
            if (cmbCatHP.Items.Count > 0) cmbCatHP.SelectedIndex = 0;
            if (cmbCatInverter.Items.Count > 0) cmbCatInverter.SelectedIndex = 0;
        }

        // ===================== 5. PAYMENT METHODS =====================
        private Panel BuildPayMethodsPage()
        {
            Panel card = new Panel { Height = 64 };
            Label lbl = new Label { Text = "Method Name:", Location = new Point(16, 21), AutoSize = true };
            txtPayMethodName = new TextBox { Location = new Point(125, 18), Width = 240 };
            Button btnAdd = MakeActionButton("Add Method", UiStyleHelper.BrandBlue, 120);
            btnAdd.Location = new Point(380, 15);
            btnAdd.Click += btnAddPayMethod_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(510, 15);
            btnUpdate.Click += btnUpdatePayMethod_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(625, 15);
            btnToggle.Click += btnTogglePayMethod_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(755, 15);
            btnClear.Click += (s, e) => { selectedPayMethodId = 0; txtPayMethodName.Clear(); };

            card.Controls.AddRange(new Control[] { lbl, txtPayMethodName, btnAdd, btnUpdate, btnToggle, btnClear });
            Panel page = BuildSimplePage("Payment Methods", card, out dgvPayMethods);
            dgvPayMethods.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvPayMethods.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvPayMethods.CurrentRow.DataBoundItem).Row;
                selectedPayMethodId = Convert.ToInt32(row["MethodID"]);
                txtPayMethodName.Text = row["MethodName"]?.ToString() ?? "";
            };
            return page;
        }

        private void LoadPaymentMethods()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT MethodID, MethodName, IsActive FROM PaymentMethods ORDER BY MethodID", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvPayMethods.DataSource = dt;
                    if (dgvPayMethods.Columns.Contains("MethodID")) dgvPayMethods.Columns["MethodID"].HeaderText = "ID";
                    if (dgvPayMethods.Columns.Contains("MethodName")) dgvPayMethods.Columns["MethodName"].HeaderText = "Method Name";
                    if (dgvPayMethods.Columns.Contains("IsActive")) dgvPayMethods.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading payment methods: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddPayMethod_Click(object sender, EventArgs e)
        {
            string name = txtPayMethodName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Enter a payment method name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO PaymentMethods (MethodName, IsActive) VALUES (@Name, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedPayMethodId = 0; txtPayMethodName.Clear();
                LoadPaymentMethods();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add payment method: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdatePayMethod_Click(object sender, EventArgs e)
        {
            if (selectedPayMethodId <= 0) { MessageBox.Show("Select a payment method row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string name = txtPayMethodName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Method Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE PaymentMethods SET MethodName = @Name WHERE MethodID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedPayMethodId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedPayMethodId = 0; txtPayMethodName.Clear();
                LoadPaymentMethods();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update payment method: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnTogglePayMethod_Click(object sender, EventArgs e)
        {
            if (selectedPayMethodId <= 0) { MessageBox.Show("Select a payment method row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE PaymentMethods SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE MethodID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedPayMethodId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadPaymentMethods();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle payment method: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 6. TECHNICIANS / INSTALLERS =====================
        private Panel BuildTechniciansPage()
        {
            Panel card = new Panel { Height = 104 };
            Label l1 = new Label { Text = "Full Name:", Location = new Point(16, 18), AutoSize = true };
            txtTechName = new TextBox { Location = new Point(100, 15), Width = 220 };
            Label l2 = new Label { Text = "Contact #:", Location = new Point(340, 18), AutoSize = true };
            txtTechContact = new TextBox { Location = new Point(420, 15), Width = 170 };
            Label l3 = new Label { Text = "Specialty:", Location = new Point(610, 18), AutoSize = true };
            txtTechSpecialty = new TextBox { Location = new Point(685, 15), Width = 220, Text = "AC Installation & Service" };

            Button btnAdd = MakeActionButton("Add Technician", UiStyleHelper.BrandBlue, 135);
            btnAdd.Location = new Point(100, 56);
            btnAdd.Click += btnAddTechnician_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(245, 56);
            btnUpdate.Click += btnUpdateTechnician_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(360, 56);
            btnToggle.Click += btnToggleTechnician_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(490, 56);
            btnClear.Click += (s, e) => { selectedTechId = 0; txtTechName.Clear(); txtTechContact.Clear(); txtTechSpecialty.Text = "AC Installation & Service"; };

            card.Controls.AddRange(new Control[] { l1, txtTechName, l2, txtTechContact, l3, txtTechSpecialty, btnAdd, btnUpdate, btnToggle, btnClear });
            Panel page = BuildSimplePage("Technicians / Installers", card, out dgvTechnicians);
            dgvTechnicians.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvTechnicians.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvTechnicians.CurrentRow.DataBoundItem).Row;
                selectedTechId = Convert.ToInt32(row["TechnicianID"]);
                txtTechName.Text = row["FullName"]?.ToString() ?? "";
                txtTechContact.Text = row["ContactNumber"]?.ToString() ?? "";
                txtTechSpecialty.Text = row["Specialty"]?.ToString() ?? "";
            };
            return page;
        }

        private void LoadTechnicians()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT TechnicianID, FullName, ContactNumber, Specialty, IsActive FROM Technicians ORDER BY FullName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvTechnicians.DataSource = dt;
                    if (dgvTechnicians.Columns.Contains("TechnicianID")) { dgvTechnicians.Columns["TechnicianID"].HeaderText = "ID"; dgvTechnicians.Columns["TechnicianID"].FillWeight = 35; }
                    if (dgvTechnicians.Columns.Contains("FullName")) dgvTechnicians.Columns["FullName"].HeaderText = "Full Name";
                    if (dgvTechnicians.Columns.Contains("ContactNumber")) dgvTechnicians.Columns["ContactNumber"].HeaderText = "Contact #";
                    if (dgvTechnicians.Columns.Contains("IsActive")) dgvTechnicians.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading technicians: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddTechnician_Click(object sender, EventArgs e)
        {
            string name = txtTechName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Enter Technician Full Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO Technicians (FullName, ContactNumber, Specialty, IsActive) VALUES (@Name, @Contact, @Spec, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Contact", string.IsNullOrWhiteSpace(txtTechContact.Text) ? (object)DBNull.Value : txtTechContact.Text.Trim());
                        cmd.Parameters.AddWithValue("@Spec", string.IsNullOrWhiteSpace(txtTechSpecialty.Text) ? (object)DBNull.Value : txtTechSpecialty.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedTechId = 0; txtTechName.Clear(); txtTechContact.Clear();
                LoadTechnicians();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add technician: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateTechnician_Click(object sender, EventArgs e)
        {
            if (selectedTechId <= 0) { MessageBox.Show("Select a technician row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string name = txtTechName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Full Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE Technicians SET FullName=@Name, ContactNumber=@Contact, Specialty=@Spec WHERE TechnicianID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedTechId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Contact", string.IsNullOrWhiteSpace(txtTechContact.Text) ? (object)DBNull.Value : txtTechContact.Text.Trim());
                        cmd.Parameters.AddWithValue("@Spec", string.IsNullOrWhiteSpace(txtTechSpecialty.Text) ? (object)DBNull.Value : txtTechSpecialty.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedTechId = 0; txtTechName.Clear(); txtTechContact.Clear();
                LoadTechnicians();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update technician: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnToggleTechnician_Click(object sender, EventArgs e)
        {
            if (selectedTechId <= 0) { MessageBox.Show("Select a technician row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE Technicians SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE TechnicianID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedTechId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadTechnicians();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle technician status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 7. INSTALLATION & SERVICE FEES =====================
        private Panel BuildServiceFeesPage()
        {
            Panel card = new Panel { Height = 104 };
            Label l1 = new Label { Text = "Service Name:", Location = new Point(16, 18), AutoSize = true };
            txtFeeName = new TextBox { Location = new Point(120, 15), Width = 260 };
            Label l2 = new Label { Text = "Rate (₱):", Location = new Point(400, 18), AutoSize = true };
            nudFeeAmount = new NumericUpDown { Location = new Point(485, 15), Width = 130, DecimalPlaces = 2, Maximum = 100000, ThousandsSeparator = true };
            Label l3 = new Label { Text = "Unit Label:", Location = new Point(635, 18), AutoSize = true };
            txtFeeUnit = new TextBox { Location = new Point(715, 15), Width = 140, Text = "per unit" };

            Button btnAdd = MakeActionButton("Add Service Fee", UiStyleHelper.BrandBlue, 135);
            btnAdd.Location = new Point(120, 56);
            btnAdd.Click += btnAddFee_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(265, 56);
            btnUpdate.Click += btnUpdateFee_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(380, 56);
            btnToggle.Click += btnToggleFee_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(510, 56);
            btnClear.Click += (s, e) => { selectedFeeId = 0; txtFeeName.Clear(); nudFeeAmount.Value = 0; txtFeeUnit.Text = "per unit"; };

            card.Controls.AddRange(new Control[] { l1, txtFeeName, l2, nudFeeAmount, l3, txtFeeUnit, btnAdd, btnUpdate, btnToggle, btnClear });
            Panel page = BuildSimplePage("Standard Installation & Service Fees", card, out dgvFees);
            dgvFees.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvFees.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvFees.CurrentRow.DataBoundItem).Row;
                selectedFeeId = Convert.ToInt32(row["FeeID"]);
                txtFeeName.Text = row["ServiceName"]?.ToString() ?? "";
                txtFeeUnit.Text = row["UnitLabel"]?.ToString() ?? "";
                if (decimal.TryParse(row["DefaultAmount"]?.ToString(), out decimal amt))
                    nudFeeAmount.Value = Math.Min(nudFeeAmount.Maximum, Math.Max(nudFeeAmount.Minimum, amt));
            };
            return page;
        }

        private void LoadServiceFees()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT FeeID, ServiceName, DefaultAmount, UnitLabel, IsActive FROM ServiceFees ORDER BY ServiceName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvFees.DataSource = dt;
                    if (dgvFees.Columns.Contains("FeeID")) { dgvFees.Columns["FeeID"].HeaderText = "ID"; dgvFees.Columns["FeeID"].FillWeight = 35; }
                    if (dgvFees.Columns.Contains("ServiceName")) dgvFees.Columns["ServiceName"].HeaderText = "Service / Fee";
                    if (dgvFees.Columns.Contains("DefaultAmount")) { dgvFees.Columns["DefaultAmount"].HeaderText = "Rate"; dgvFees.Columns["DefaultAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                    if (dgvFees.Columns.Contains("UnitLabel")) dgvFees.Columns["UnitLabel"].HeaderText = "Unit";
                    if (dgvFees.Columns.Contains("IsActive")) dgvFees.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading service fees: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddFee_Click(object sender, EventArgs e)
        {
            string name = txtFeeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Enter a service fee name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO ServiceFees (ServiceName, DefaultAmount, UnitLabel, IsActive) VALUES (@Name, @Amt, @Unit, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Amt", nudFeeAmount.Value);
                        cmd.Parameters.AddWithValue("@Unit", txtFeeUnit.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedFeeId = 0; txtFeeName.Clear(); nudFeeAmount.Value = 0; txtFeeUnit.Text = "per unit";
                LoadServiceFees();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add service fee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateFee_Click(object sender, EventArgs e)
        {
            if (selectedFeeId <= 0) { MessageBox.Show("Select a service fee row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string name = txtFeeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Service Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE ServiceFees SET ServiceName=@Name, DefaultAmount=@Amt, UnitLabel=@Unit WHERE FeeID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedFeeId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Amt", nudFeeAmount.Value);
                        cmd.Parameters.AddWithValue("@Unit", txtFeeUnit.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedFeeId = 0; txtFeeName.Clear(); nudFeeAmount.Value = 0; txtFeeUnit.Text = "per unit";
                LoadServiceFees();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update service fee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnToggleFee_Click(object sender, EventArgs e)
        {
            if (selectedFeeId <= 0) { MessageBox.Show("Select a service fee row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE ServiceFees SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE FeeID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedFeeId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadServiceFees();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle service fee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 8. VALID ID TYPES =====================
        private Panel BuildValidIDsPage()
        {
            Panel card = new Panel { Height = 64 };
            Label lbl = new Label { Text = "ID Type Name:", Location = new Point(16, 21), AutoSize = true };
            txtIdTypeName = new TextBox { Location = new Point(125, 18), Width = 250 };
            Button btnAdd = MakeActionButton("Add ID Type", UiStyleHelper.BrandBlue, 120);
            btnAdd.Location = new Point(390, 15);
            btnAdd.Click += btnAddIdType_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(520, 15);
            btnUpdate.Click += btnUpdateIdType_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(635, 15);
            btnToggle.Click += btnToggleIdType_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(765, 15);
            btnClear.Click += (s, e) => { selectedIdTypeId = 0; txtIdTypeName.Clear(); };

            card.Controls.AddRange(new Control[] { lbl, txtIdTypeName, btnAdd, btnUpdate, btnToggle, btnClear });
            Panel page = BuildSimplePage("Accepted Valid ID Types", card, out dgvIdTypes);
            dgvIdTypes.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvIdTypes.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvIdTypes.CurrentRow.DataBoundItem).Row;
                selectedIdTypeId = Convert.ToInt32(row["IDTypeID"]);
                txtIdTypeName.Text = row["IDTypeName"]?.ToString() ?? "";
            };
            return page;
        }

        private void LoadValidIDTypes()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT IDTypeID, IDTypeName, IsActive FROM ValidIDTypes ORDER BY IDTypeName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvIdTypes.DataSource = dt;
                    if (dgvIdTypes.Columns.Contains("IDTypeID")) { dgvIdTypes.Columns["IDTypeID"].HeaderText = "ID"; dgvIdTypes.Columns["IDTypeID"].FillWeight = 35; }
                    if (dgvIdTypes.Columns.Contains("IDTypeName")) dgvIdTypes.Columns["IDTypeName"].HeaderText = "Valid ID Type";
                    if (dgvIdTypes.Columns.Contains("IsActive")) dgvIdTypes.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading ID types: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddIdType_Click(object sender, EventArgs e)
        {
            string name = txtIdTypeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Enter an ID Type name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO ValidIDTypes (IDTypeName, IsActive) VALUES (@Name, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedIdTypeId = 0; txtIdTypeName.Clear();
                LoadValidIDTypes();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add ID type: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateIdType_Click(object sender, EventArgs e)
        {
            if (selectedIdTypeId <= 0) { MessageBox.Show("Select an ID Type row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string name = txtIdTypeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("ID Type Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE ValidIDTypes SET IDTypeName = @Name WHERE IDTypeID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedIdTypeId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedIdTypeId = 0; txtIdTypeName.Clear();
                LoadValidIDTypes();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update ID type: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnToggleIdType_Click(object sender, EventArgs e)
        {
            if (selectedIdTypeId <= 0) { MessageBox.Show("Select an ID Type row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE ValidIDTypes SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE IDTypeID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedIdTypeId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadValidIDTypes();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle ID type: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 9. WARRANTY TEMPLATES =====================
        private Panel BuildWarrantiesPage()
        {
            Panel card = new Panel { Height = 128 };
            Label l1 = new Label { Text = "Template Name:", Location = new Point(16, 18), AutoSize = true };
            txtWarrantyName = new TextBox { Location = new Point(130, 15), Width = 260 };
            Label l2 = new Label { Text = "Parts/Service (Mo):", Location = new Point(410, 18), AutoSize = true };
            nudPartsMonths = new NumericUpDown { Location = new Point(535, 15), Width = 80, Minimum = 0, Maximum = 120, Value = 12 };
            Label l3 = new Label { Text = "Compressor (Mo):", Location = new Point(635, 18), AutoSize = true };
            nudCompressorMonths = new NumericUpDown { Location = new Point(755, 15), Width = 80, Minimum = 0, Maximum = 180, Value = 60 };

            Label l4 = new Label { Text = "Terms Summary:", Location = new Point(16, 52), AutoSize = true };
            txtWarrantyDesc = new TextBox { Location = new Point(130, 49), Width = 705 };

            Button btnAdd = MakeActionButton("Add Template", UiStyleHelper.BrandBlue, 130);
            btnAdd.Location = new Point(130, 84);
            btnAdd.Click += btnAddWarranty_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(270, 84);
            btnUpdate.Click += btnUpdateWarranty_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(385, 84);
            btnToggle.Click += btnToggleWarranty_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(515, 84);
            btnClear.Click += (s, e) => { selectedWarrantyId = 0; txtWarrantyName.Clear(); txtWarrantyDesc.Clear(); nudPartsMonths.Value = 12; nudCompressorMonths.Value = 60; };

            card.Controls.AddRange(new Control[] { l1, txtWarrantyName, l2, nudPartsMonths, l3, nudCompressorMonths, l4, txtWarrantyDesc, btnAdd, btnUpdate, btnToggle, btnClear });
            Panel page = BuildSimplePage("Warranty Terms & Templates", card, out dgvWarranties);
            dgvWarranties.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvWarranties.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvWarranties.CurrentRow.DataBoundItem).Row;
                selectedWarrantyId = Convert.ToInt32(row["WarrantyID"]);
                txtWarrantyName.Text = row["TemplateName"]?.ToString() ?? "";
                txtWarrantyDesc.Text = row["Description"]?.ToString() ?? "";
                nudPartsMonths.Value = Math.Min(120, Math.Max(0, Convert.ToInt32(row["PartsServiceMonths"])));
                nudCompressorMonths.Value = Math.Min(180, Math.Max(0, Convert.ToInt32(row["CompressorMonths"])));
            };
            return page;
        }

        private void LoadWarrantyTemplates()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT WarrantyID, TemplateName, PartsServiceMonths, CompressorMonths, Description, IsActive FROM WarrantyTemplates ORDER BY TemplateName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvWarranties.DataSource = dt;
                    if (dgvWarranties.Columns.Contains("WarrantyID")) { dgvWarranties.Columns["WarrantyID"].HeaderText = "ID"; dgvWarranties.Columns["WarrantyID"].FillWeight = 35; }
                    if (dgvWarranties.Columns.Contains("TemplateName")) dgvWarranties.Columns["TemplateName"].HeaderText = "Template";
                    if (dgvWarranties.Columns.Contains("PartsServiceMonths")) dgvWarranties.Columns["PartsServiceMonths"].HeaderText = "Parts (Mo)";
                    if (dgvWarranties.Columns.Contains("CompressorMonths")) dgvWarranties.Columns["CompressorMonths"].HeaderText = "Compressor (Mo)";
                    if (dgvWarranties.Columns.Contains("IsActive")) dgvWarranties.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading warranty templates: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddWarranty_Click(object sender, EventArgs e)
        {
            string name = txtWarrantyName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Enter a Warranty Template name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO WarrantyTemplates (TemplateName, PartsServiceMonths, CompressorMonths, Description, IsActive) VALUES (@Name, @Parts, @Comp, @Desc, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Parts", (int)nudPartsMonths.Value);
                        cmd.Parameters.AddWithValue("@Comp", (int)nudCompressorMonths.Value);
                        cmd.Parameters.AddWithValue("@Desc", txtWarrantyDesc.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedWarrantyId = 0; txtWarrantyName.Clear(); txtWarrantyDesc.Clear();
                LoadWarrantyTemplates();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add warranty template: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateWarranty_Click(object sender, EventArgs e)
        {
            if (selectedWarrantyId <= 0) { MessageBox.Show("Select a warranty template row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string name = txtWarrantyName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Template Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE WarrantyTemplates SET TemplateName=@Name, PartsServiceMonths=@Parts, CompressorMonths=@Comp, Description=@Desc WHERE WarrantyID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedWarrantyId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Parts", (int)nudPartsMonths.Value);
                        cmd.Parameters.AddWithValue("@Comp", (int)nudCompressorMonths.Value);
                        cmd.Parameters.AddWithValue("@Desc", txtWarrantyDesc.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedWarrantyId = 0; txtWarrantyName.Clear(); txtWarrantyDesc.Clear();
                LoadWarrantyTemplates();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update warranty template: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnToggleWarranty_Click(object sender, EventArgs e)
        {
            if (selectedWarrantyId <= 0) { MessageBox.Show("Select a warranty template row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE WarrantyTemplates SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE WarrantyID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedWarrantyId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadWarrantyTemplates();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle warranty template: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 10. SERVICE AREAS =====================
        private Panel BuildAreasPage()
        {
            Panel card = new Panel { Height = 104 };
            Label l1 = new Label { Text = "Barangay / Area:", Location = new Point(16, 18), AutoSize = true };
            txtAreaName = new TextBox { Location = new Point(130, 15), Width = 210 };
            Label l2 = new Label { Text = "City / Municipality:", Location = new Point(360, 18), AutoSize = true };
            txtCityName = new TextBox { Location = new Point(485, 15), Width = 210 };
            Label l3 = new Label { Text = "Delivery Fee (₱):", Location = new Point(710, 18), AutoSize = true };
            nudDeliveryFee = new NumericUpDown { Location = new Point(820, 15), Width = 110, DecimalPlaces = 2, Maximum = 50000, ThousandsSeparator = true };

            Button btnAdd = MakeActionButton("Add Area", UiStyleHelper.BrandBlue, 120);
            btnAdd.Location = new Point(130, 56);
            btnAdd.Click += btnAddArea_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(260, 56);
            btnUpdate.Click += btnUpdateArea_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(375, 56);
            btnToggle.Click += btnToggleArea_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(505, 56);
            btnClear.Click += (s, e) => { selectedAreaId = 0; txtAreaName.Clear(); txtCityName.Clear(); nudDeliveryFee.Value = 0; };

            card.Controls.AddRange(new Control[] { l1, txtAreaName, l2, txtCityName, l3, nudDeliveryFee, btnAdd, btnUpdate, btnToggle, btnClear });
            Panel page = BuildSimplePage("Service Areas (Barangays & Cities)", card, out dgvAreas);
            dgvAreas.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvAreas.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvAreas.CurrentRow.DataBoundItem).Row;
                selectedAreaId = Convert.ToInt32(row["AreaID"]);
                txtAreaName.Text = row["AreaName"]?.ToString() ?? "";
                txtCityName.Text = row["CityMunicipality"]?.ToString() ?? "";
                if (decimal.TryParse(row["DeliveryFee"]?.ToString(), out decimal fee))
                    nudDeliveryFee.Value = Math.Min(nudDeliveryFee.Maximum, Math.Max(nudDeliveryFee.Minimum, fee));
            };
            return page;
        }

        private void LoadServiceAreas()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT AreaID, AreaName, CityMunicipality, DeliveryFee, IsActive FROM ServiceAreas ORDER BY CityMunicipality, AreaName", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvAreas.DataSource = dt;
                    if (dgvAreas.Columns.Contains("AreaID")) { dgvAreas.Columns["AreaID"].HeaderText = "ID"; dgvAreas.Columns["AreaID"].FillWeight = 35; }
                    if (dgvAreas.Columns.Contains("AreaName")) dgvAreas.Columns["AreaName"].HeaderText = "Barangay / Area";
                    if (dgvAreas.Columns.Contains("CityMunicipality")) dgvAreas.Columns["CityMunicipality"].HeaderText = "City / Municipality";
                    if (dgvAreas.Columns.Contains("DeliveryFee")) { dgvAreas.Columns["DeliveryFee"].HeaderText = "Delivery Fee"; dgvAreas.Columns["DeliveryFee"].DefaultCellStyle.Format = "₱#,##0.00"; }
                    if (dgvAreas.Columns.Contains("IsActive")) dgvAreas.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading service areas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddArea_Click(object sender, EventArgs e)
        {
            string area = txtAreaName.Text.Trim();
            string city = txtCityName.Text.Trim();
            if (string.IsNullOrWhiteSpace(area) || string.IsNullOrWhiteSpace(city))
            {
                MessageBox.Show("Enter both Barangay / Area and City / Municipality.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO ServiceAreas (AreaName, CityMunicipality, DeliveryFee, IsActive) VALUES (@Area, @City, @Fee, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Area", area);
                        cmd.Parameters.AddWithValue("@City", city);
                        cmd.Parameters.AddWithValue("@Fee", nudDeliveryFee.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedAreaId = 0; txtAreaName.Clear(); txtCityName.Clear(); nudDeliveryFee.Value = 0;
                LoadServiceAreas();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add service area: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateArea_Click(object sender, EventArgs e)
        {
            if (selectedAreaId <= 0) { MessageBox.Show("Select a service area row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string area = txtAreaName.Text.Trim();
            string city = txtCityName.Text.Trim();
            if (string.IsNullOrWhiteSpace(area) || string.IsNullOrWhiteSpace(city))
            {
                MessageBox.Show("Barangay / Area and City / Municipality are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE ServiceAreas SET AreaName=@Area, CityMunicipality=@City, DeliveryFee=@Fee WHERE AreaID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedAreaId);
                        cmd.Parameters.AddWithValue("@Area", area);
                        cmd.Parameters.AddWithValue("@City", city);
                        cmd.Parameters.AddWithValue("@Fee", nudDeliveryFee.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedAreaId = 0; txtAreaName.Clear(); txtCityName.Clear(); nudDeliveryFee.Value = 0;
                LoadServiceAreas();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update service area: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnToggleArea_Click(object sender, EventArgs e)
        {
            if (selectedAreaId <= 0) { MessageBox.Show("Select a service area row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE ServiceAreas SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE AreaID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedAreaId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadServiceAreas();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle service area: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 11. PURCHASE ORDER CANCELLATION REASONS =====================
        private Panel BuildReasonsPage()
        {
            Panel card = new Panel { Height = 104 };
            Label l1 = new Label { Text = "Category:", Location = new Point(16, 18), AutoSize = true };
            cmbReasonCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(95, 15), Width = 145 };
            cmbReasonCategory.Items.Add("Cancel");
            cmbReasonCategory.SelectedIndex = 0;

            Label l2 = new Label { Text = "Reason Text:", Location = new Point(260, 18), AutoSize = true };
            txtReasonText = new TextBox { Location = new Point(355, 15), Width = 470 };

            Button btnAdd = MakeActionButton("Add Reason", UiStyleHelper.BrandBlue, 120);
            btnAdd.Location = new Point(95, 56);
            btnAdd.Click += btnAddReason_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(225, 56);
            btnUpdate.Click += btnUpdateReason_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(340, 56);
            btnToggle.Click += btnToggleReason_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(470, 56);
            btnClear.Click += (s, e) => { selectedReasonId = 0; txtReasonText.Clear(); cmbReasonCategory.SelectedIndex = 0; };

            card.Controls.AddRange(new Control[] { l1, cmbReasonCategory, l2, txtReasonText, btnAdd, btnUpdate, btnToggle, btnClear });
            Panel page = BuildSimplePage("Purchase Order Cancellation Reasons", card, out dgvReasons);
            dgvReasons.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvReasons.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvReasons.CurrentRow.DataBoundItem).Row;
                selectedReasonId = Convert.ToInt32(row["ReasonID"]);
                cmbReasonCategory.Text = row["Category"]?.ToString() ?? "Cancel";
                txtReasonText.Text = row["ReasonText"]?.ToString() ?? "";
            };
            return page;
        }

        private void LoadStatusReasons()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT ReasonID, Category, ReasonText, IsActive FROM StatusReasons WHERE Category = 'Cancel' ORDER BY ReasonText", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvReasons.DataSource = dt;
                    if (dgvReasons.Columns.Contains("ReasonID")) { dgvReasons.Columns["ReasonID"].HeaderText = "ID"; dgvReasons.Columns["ReasonID"].FillWeight = 35; }
                    if (dgvReasons.Columns.Contains("ReasonText")) dgvReasons.Columns["ReasonText"].HeaderText = "Reason";
                    if (dgvReasons.Columns.Contains("IsActive")) dgvReasons.Columns["IsActive"].HeaderText = "Active";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading purchase order cancellation reasons: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddReason_Click(object sender, EventArgs e)
        {
            string cat = "Cancel";
            string text = txtReasonText.Text.Trim();
            if (string.IsNullOrWhiteSpace(text)) { MessageBox.Show("Enter a reason description.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("INSERT INTO StatusReasons (Category, ReasonText, IsActive) VALUES (@Cat, @Text, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Cat", cat);
                        cmd.Parameters.AddWithValue("@Text", text);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedReasonId = 0; txtReasonText.Clear();
                LoadStatusReasons();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add reason: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdateReason_Click(object sender, EventArgs e)
        {
            if (selectedReasonId <= 0) { MessageBox.Show("Select a reason row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string cat = "Cancel";
            string text = txtReasonText.Text.Trim();
            if (string.IsNullOrWhiteSpace(text)) { MessageBox.Show("Reason text cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE StatusReasons SET Category=@Cat, ReasonText=@Text WHERE ReasonID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedReasonId);
                        cmd.Parameters.AddWithValue("@Cat", cat);
                        cmd.Parameters.AddWithValue("@Text", text);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedReasonId = 0; txtReasonText.Clear();
                LoadStatusReasons();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update reason: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnToggleReason_Click(object sender, EventArgs e)
        {
            if (selectedReasonId <= 0) { MessageBox.Show("Select a reason row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE StatusReasons SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE ReasonID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedReasonId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadStatusReasons();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle reason: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 12. INSTALLMENT PLANS & PER-TERM INTEREST RATES =====================
        private Panel BuildInstallmentPlansPage()
        {
            Panel card = new Panel { Height = 112 };

            Label l1 = new Label { Text = "Plan Name:", Location = new Point(16, 18), AutoSize = true };
            txtPlanName = new TextBox { Location = new Point(98, 15), Width = 200 };

            Label l2 = new Label { Text = "Term (Months):", Location = new Point(316, 18), AutoSize = true };
            nudPlanMonths = new NumericUpDown { Location = new Point(418, 15), Width = 78, Minimum = 1, Maximum = 60, Value = 6 };

            Label l3 = new Label { Text = "Full-Term Interest (%):", Location = new Point(512, 18), AutoSize = true };
            nudPlanInterest = new NumericUpDown { Location = new Point(650, 15), Width = 90, DecimalPlaces = 2, Minimum = 0, Maximum = 50, Increment = 0.25m, Value = 2.00m };

            lblPlanTotalPreview = new Label
            {
                Text = "Applied once to financed balance",
                Location = new Point(756, 18),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            Button btnAdd = MakeActionButton("Add Plan", UiStyleHelper.BrandBlue, 115);
            btnAdd.Location = new Point(98, 58);
            btnAdd.Click += btnAddPlan_Click;

            Button btnUpdate = MakeActionButton("Update", Color.FromArgb(21, 128, 61), 105);
            btnUpdate.Location = new Point(223, 58);
            btnUpdate.Click += btnUpdatePlan_Click;

            Button btnToggle = MakeNeutralButton("Toggle Active", 120);
            btnToggle.Location = new Point(338, 58);
            btnToggle.Click += btnTogglePlan_Click;

            Button btnClear = MakeNeutralButton("Clear", 85);
            btnClear.Location = new Point(468, 58);
            btnClear.Click += (s, e) =>
            {
                selectedPlanId = 0;
                txtPlanName.Clear();
                nudPlanMonths.Value = 6;
                nudPlanInterest.Value = 2.00m;
            };

            card.Controls.AddRange(new Control[]
            {
                l1, txtPlanName, l2, nudPlanMonths, l3, nudPlanInterest, lblPlanTotalPreview,
                btnAdd, btnUpdate, btnToggle, btnClear
            });

            Panel page = BuildSimplePage("Installment Plans & Per-Term Interest Rates", card, out dgvPlans);
            dgvPlans.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvPlans.CurrentRow == null) return;
                DataRow row = ((DataRowView)dgvPlans.CurrentRow.DataBoundItem).Row;
                selectedPlanId = Convert.ToInt32(row["PlanID"]);
                txtPlanName.Text = row["PlanName"]?.ToString() ?? "";
                nudPlanMonths.Value = Math.Min(nudPlanMonths.Maximum, Math.Max(nudPlanMonths.Minimum, Convert.ToInt32(row["Months"])));
                nudPlanInterest.Value = Math.Min(nudPlanInterest.Maximum, Math.Max(nudPlanInterest.Minimum, Convert.ToDecimal(row["TotalInterestRate"])));
            };
            return page;
        }

        private void LoadInstallmentPlans()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT PlanID, PlanName, Months, TotalInterestRate, IsActive
                                   FROM InstallmentPlans
                                   ORDER BY Months";
                    var da = new SqlDataAdapter(sql, conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvPlans.DataSource = dt;
                    if (dgvPlans.Columns.Contains("PlanID")) { dgvPlans.Columns["PlanID"].HeaderText = "ID"; dgvPlans.Columns["PlanID"].FillWeight = 35; }
                    if (dgvPlans.Columns.Contains("PlanName")) dgvPlans.Columns["PlanName"].HeaderText = "Plan Name";
                    if (dgvPlans.Columns.Contains("Months")) { dgvPlans.Columns["Months"].HeaderText = "Months"; dgvPlans.Columns["Months"].FillWeight = 55; }
                    if (dgvPlans.Columns.Contains("TotalInterestRate")) { dgvPlans.Columns["TotalInterestRate"].HeaderText = "Full-Term Interest (%)"; dgvPlans.Columns["TotalInterestRate"].DefaultCellStyle.Format = "N2"; }
                    if (dgvPlans.Columns.Contains("IsActive")) { dgvPlans.Columns["IsActive"].HeaderText = "Active"; dgvPlans.Columns["IsActive"].FillWeight = 45; }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading installment plans: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddPlan_Click(object sender, EventArgs e)
        {
            int months = (int)nudPlanMonths.Value;
            decimal rate = nudPlanInterest.Value;
            string name = string.IsNullOrWhiteSpace(txtPlanName.Text) ? $"{months} Months Plan" : txtPlanName.Text.Trim();
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var chk = new SqlCommand("SELECT COUNT(*) FROM InstallmentPlans WHERE Months = @Months", conn))
                    {
                        chk.Parameters.AddWithValue("@Months", months);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show($"An installment plan for {months} months already exists. Select it to update instead.", "Duplicate Term", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new SqlCommand("INSERT INTO InstallmentPlans (PlanName, Months, TotalInterestRate, IsActive) VALUES (@Name, @Months, @Rate, 1)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Months", months);
                        cmd.Parameters.AddWithValue("@Rate", rate);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedPlanId = 0; txtPlanName.Clear();
                LoadInstallmentPlans();
            }
            catch (Exception ex) { MessageBox.Show("Failed to add installment plan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdatePlan_Click(object sender, EventArgs e)
        {
            if (selectedPlanId <= 0) { MessageBox.Show("Select an installment plan row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int months = (int)nudPlanMonths.Value;
            decimal rate = nudPlanInterest.Value;
            string name = string.IsNullOrWhiteSpace(txtPlanName.Text) ? $"{months} Months Plan" : txtPlanName.Text.Trim();
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var chk = new SqlCommand("SELECT COUNT(*) FROM InstallmentPlans WHERE Months = @Months AND PlanID <> @ID", conn))
                    {
                        chk.Parameters.AddWithValue("@Months", months);
                        chk.Parameters.AddWithValue("@ID", selectedPlanId);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show($"Another installment plan already uses {months} months.", "Duplicate Term", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new SqlCommand("UPDATE InstallmentPlans SET PlanName=@Name, Months=@Months, TotalInterestRate=@Rate WHERE PlanID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedPlanId);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Months", months);
                        cmd.Parameters.AddWithValue("@Rate", rate);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedPlanId = 0; txtPlanName.Clear();
                LoadInstallmentPlans();
            }
            catch (Exception ex) { MessageBox.Show("Failed to update installment plan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnTogglePlan_Click(object sender, EventArgs e)
        {
            if (selectedPlanId <= 0) { MessageBox.Show("Select an installment plan row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE InstallmentPlans SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE PlanID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedPlanId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadInstallmentPlans();
            }
            catch (Exception ex) { MessageBox.Show("Failed to toggle installment plan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ===================== 13. GRACE PERIOD & TIERED DELINQUENCY POLICY =====================
        private Panel BuildDelinquencyPolicyPage()
        {
            Panel page = new Panel { BackColor = Color.FromArgb(240, 244, 250) };

            Label lblHeader = new Label
            {
                Text = "Grace Period, Tiered Penalties & Unit Pull-Out Policy",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = UiStyleHelper.BrandBlue,
                UseMnemonic = false
            };

            Panel card = new Panel
            {
                Dock = DockStyle.Top,
                Height = 295,
                BackColor = Color.White,
                Padding = new Padding(18)
            };
            UiStyleHelper.ApplyCardBorder(card);

            Label lblDesc = new Label
            {
                Text = "Configure grace days, penalty tiers, and when an account becomes eligible for administrator review of physical unit recovery. Rates are business settings, not a legal recommendation; confirm your customer agreement and applicable requirements before applying them.",
                Location = new Point(18, 16),
                Size = new Size(880, 40),
                ForeColor = Color.DimGray
            };

            Label lGrace = new Label { Text = "Grace Period (Days after due):", Location = new Point(18, 72), AutoSize = true };
            nudPolicyGraceDays = new NumericUpDown { Location = new Point(250, 69), Width = 95, Minimum = 1, Maximum = 3, Value = 3 };
            Label lGraceHint = new Label { Text = "(Recommended: 1 to 3 days — no penalty charged during grace period)", Location = new Point(360, 72), AutoSize = true, ForeColor = Color.DimGray };

            Label lType = new Label { Text = "Penalty Calculation Mode:", Location = new Point(18, 110), AutoSize = true };
            cmbPolicyPenaltyType = new ComboBox { Location = new Point(250, 107), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPolicyPenaltyType.Items.AddRange(new object[] { "Percent", "Fixed" });
            cmbPolicyPenaltyType.SelectedIndex = 0;

            Label lM1 = new Label { Text = "1st Month Overdue Penalty (% or ₱):", Location = new Point(18, 148), AutoSize = true };
            nudPolicyMonth1Penalty = new NumericUpDown { Location = new Point(250, 145), Width = 120, DecimalPlaces = 2, Minimum = 0, Maximum = 50000, Increment = 0.5m, Value = 3.00m };
            Label lM1Hint = new Label { Text = "(Applied after grace; based on the unpaid installment)", Location = new Point(385, 148), AutoSize = true, ForeColor = Color.DimGray };

            Label lM2 = new Label { Text = "2nd+ Month Overdue Penalty (% or ₱):", Location = new Point(18, 186), AutoSize = true };
            nudPolicyMonth2Penalty = new NumericUpDown { Location = new Point(250, 183), Width = 120, DecimalPlaces = 2, Minimum = 0, Maximum = 50000, Increment = 0.5m, Value = 5.00m };
            Label lM2Hint = new Label { Text = "(At 30+ days overdue; replaces the first tier, not added to it)", Location = new Point(385, 186), AutoSize = true, ForeColor = Color.DimGray };

            Label lPull = new Label { Text = "Pull-Out Eligible at Overdue Month #:", Location = new Point(18, 224), AutoSize = true };
            nudPolicyPullOutMonths = new NumericUpDown { Location = new Point(250, 221), Width = 95, Minimum = 2, Maximum = 12, Value = 3 };
            Label lPullHint = new Label { Text = "(Eligibility for admin review only; recovery is never automatic)", Location = new Point(360, 224), AutoSize = true, ForeColor = Color.DimGray };

            Button btnSavePolicy = MakeActionButton("Apply Policy Changes", UiStyleHelper.BrandBlue, 185);
            btnSavePolicy.Location = new Point(250, 254);
            btnSavePolicy.Click += btnSaveDelinquencyPolicy_Click;

            Button btnReloadPolicy = MakeNeutralButton("Reload", 95);
            btnReloadPolicy.Location = new Point(445, 254);
            btnReloadPolicy.Click += (s, e) => LoadDelinquencyPolicyTab();

            card.Controls.AddRange(new Control[]
            {
                lblDesc, lGrace, nudPolicyGraceDays, lGraceHint,
                lType, cmbPolicyPenaltyType,
                lM1, nudPolicyMonth1Penalty, lM1Hint,
                lM2, nudPolicyMonth2Penalty, lM2Hint,
                lPull, nudPolicyPullOutMonths, lPullHint,
                btnSavePolicy, btnReloadPolicy
            });

            page.Controls.Add(card);
            page.Controls.Add(lblHeader);
            return page;
        }

        private void LoadDelinquencyPolicyTab()
        {
            if (nudPolicyGraceDays == null) return;
            LatePaymentPolicy p = DatabaseHelper.GetLatePaymentPolicy();
            nudPolicyGraceDays.Value = Math.Min(nudPolicyGraceDays.Maximum, Math.Max(nudPolicyGraceDays.Minimum, p.GracePeriodDays));
            cmbPolicyPenaltyType.SelectedItem = p.PenaltyType;
            if (cmbPolicyPenaltyType.SelectedIndex < 0) cmbPolicyPenaltyType.SelectedIndex = 0;
            nudPolicyMonth1Penalty.Value = Math.Min(nudPolicyMonth1Penalty.Maximum, Math.Max(nudPolicyMonth1Penalty.Minimum, p.Month1PenaltyPercent));
            nudPolicyMonth2Penalty.Value = Math.Min(nudPolicyMonth2Penalty.Maximum, Math.Max(nudPolicyMonth2Penalty.Minimum, p.Month2PenaltyPercent));
            nudPolicyPullOutMonths.Value = Math.Min(nudPolicyPullOutMonths.Maximum, Math.Max(nudPolicyPullOutMonths.Minimum, p.PullOutEligibleMonths));
        }

        private void btnSaveDelinquencyPolicy_Click(object sender, EventArgs e)
        {
            decimal m1 = nudPolicyMonth1Penalty.Value;
            decimal m2 = Math.Max(m1, nudPolicyMonth2Penalty.Value);
            nudPolicyMonth2Penalty.Value = m2;

            if (MessageBox.Show(
                $"Save and apply this Grace Period & Penalty Policy?\n\nGrace Period: {nudPolicyGraceDays.Value} day(s)\nMonth 1 Penalty: {m1:0.##} ({cmbPolicyPenaltyType.SelectedItem})\nMonth 2+ Penalty: {m2:0.##} ({cmbPolicyPenaltyType.SelectedItem})\nPull-Out Threshold: Month #{nudPolicyPullOutMonths.Value}",
                "Confirm Policy Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.SaveLatePaymentPolicy(
                    (int)nudPolicyGraceDays.Value,
                    cmbPolicyPenaltyType.SelectedItem?.ToString() ?? "Percent",
                    m1,
                    m2,
                    (int)nudPolicyPullOutMonths.Value);
                DatabaseHelper.RefreshDelinquencyStatus();
                DatabaseHelper.LogAudit("UPDATE_DELINQUENCY_POLICY", "SystemSettings", "Policy",
                    $"Grace={nudPolicyGraceDays.Value}d, M1={m1:0.##}, M2={m2:0.##}, PullOutMonth={nudPolicyPullOutMonths.Value}");
                MessageBox.Show("Grace period and tiered penalty policy saved and refreshed.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save policy: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class BrandOption
        {
            public int BrandID { get; set; }
            public string BrandName { get; set; }
            public override string ToString() => BrandName;
        }
    }
}
