<<<<<<< HEAD
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace test1
{
    public partial class FormNewSale : Form
    {
        private DataTable dtCustomers = new DataTable();
        private DataTable dtACUnits = new DataTable();
        private int selectedCustomerId = 0;
        private byte[] idFrontBytes = null;
        private byte[] idBackBytes = null;
        private int selectedItemId = 0;
        private decimal unitPrice = 0m;
        private decimal defaultDownPaymentPercent = 16.67m;
        private int defaultTermsMonths = 6;
        private System.Collections.Generic.List<InstallmentPlanInfo> activePlans = new System.Collections.Generic.List<InstallmentPlanInfo>();
        private readonly List<ServiceFeeOption> availableServiceFees = new List<ServiceFeeOption>();
        private List<ServiceFeeOption> selectedServiceFees = new List<ServiceFeeOption>();
        private decimal selectedTubingFeet;

        public FormNewSale()
        {
            InitializeComponent();
        }

        private void FormNewSale_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            UiStyleHelper.StyleAllDataGridViews(this);
            LoadInstallmentSettings(applyToCurrentUnit: false);

            dtpContractDate.Value = DateTime.Now;
            LoadValidIDTypes();
            LoadServiceAreas();
            LoadServiceFees();
            LoadWarrantyTemplates();
            LoadCustomers();
            LoadBrandFilter();
            LoadAvailableACUnits();
            LoadTechnicians();
        }

        private void LoadInstallmentSettings(bool applyToCurrentUnit)
        {
            DatabaseHelper.GetInstallmentDefaults(
                out defaultDownPaymentPercent,
                out defaultTermsMonths);

            activePlans = DatabaseHelper.GetActiveInstallmentPlans();
            PopulateTermsDropdown();

            if (applyToCurrentUnit && selectedItemId > 0 && unitPrice > 0m)
            {
                ApplyAutoDownPayment();
            }

            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private void PopulateTermsDropdown()
        {
            cmbTerms.Items.Clear();
            int defaultIdx = 0;
            for (int i = 0; i < activePlans.Count; i++)
            {
                cmbTerms.Items.Add(activePlans[i]);
                if (activePlans[i].Months == defaultTermsMonths)
                    defaultIdx = i;
            }

            if (cmbTerms.Items.Count > 0)
            {
                cmbTerms.SelectedIndex = defaultIdx;
            }
            UpdateInterestRateLabel();
        }

        private void ApplyAutoDownPayment()
        {
            decimal totalUnit = GetEffectiveUnitPrice();
            decimal autoDp = Math.Round(totalUnit * (defaultDownPaymentPercent / 100m), 2);
            autoDp = Math.Min(nudDownPayment.Maximum, Math.Max(nudDownPayment.Minimum, Math.Min(totalUnit, autoDp)));
            nudDownPayment.Value = autoDp;
        }

        private sealed class AreaOption
        {
            public string AreaLabel { get; set; }
            public decimal DeliveryFee { get; set; }
            public override string ToString() => DeliveryFee > 0 ? $"{AreaLabel} (+₱{DeliveryFee:N2})" : AreaLabel;
        }

        private sealed class WarrantyOption
        {
            public string Summary { get; set; }
            public string Display { get; set; }
            public override string ToString() => Display;
        }

        private void LoadValidIDTypes()
        {
            cmbIdType.Items.Clear();
            cmbIdType.Items.Add("-- ID Type --");
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT IDTypeName FROM ValidIDTypes WHERE IsActive = 1 ORDER BY IDTypeName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) cmbIdType.Items.Add(r["IDTypeName"].ToString());
                    }
                }
            }
            catch { }
            cmbIdType.SelectedIndex = 0;
        }

        private void LoadServiceAreas()
        {
            cmbServiceArea.Items.Clear();
            cmbServiceArea.Items.Add(new AreaOption { AreaLabel = "-- (Unspecified Area) --", DeliveryFee = 0m });
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT AreaName + ', ' + CityMunicipality AS AreaLabel, DeliveryFee FROM ServiceAreas WHERE IsActive = 1 ORDER BY CityMunicipality, AreaName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            cmbServiceArea.Items.Add(new AreaOption
                            {
                                AreaLabel = r["AreaLabel"].ToString(),
                                DeliveryFee = r["DeliveryFee"] == DBNull.Value ? 0m : Convert.ToDecimal(r["DeliveryFee"])
                            });
                        }
                    }
                }
            }
            catch { }
            cmbServiceArea.SelectedIndex = 0;
        }

        private void LoadServiceFees()
        {
            availableServiceFees.Clear();
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT ServiceName, DefaultAmount, UnitLabel FROM ServiceFees WHERE IsActive = 1 ORDER BY DefaultAmount, ServiceName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            availableServiceFees.Add(new ServiceFeeOption
                            {
                                Name = r["ServiceName"].ToString(),
                                UnitAmount = r["DefaultAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(r["DefaultAmount"]),
                                UnitLabel = r["UnitLabel"] == DBNull.Value ? "per job" : r["UnitLabel"].ToString()
                            });
                        }
                    }
                }
            }
            catch { }

            if (availableServiceFees.Count == 0)
                availableServiceFees.Add(new ServiceFeeOption { Name = "Free Standard Installation", UnitAmount = 0m, UnitLabel = "per unit" });

            selectedServiceFees.Clear();
            foreach (ServiceFeeOption option in availableServiceFees)
            {
                if (option.IsInstallation)
                {
                    selectedServiceFees.Add(option);
                    break;
                }
            }
            selectedTubingFeet = 0m;
            UpdateServiceFeeButtonText();
        }

        private void LoadWarrantyTemplates()
        {
            cmbWarranty.Items.Clear();
            cmbWarranty.Items.Add(new WarrantyOption { Display = "-- (No Warranty Template) --", Summary = "" });
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT TemplateName, PartsServiceMonths, CompressorMonths, Description FROM WarrantyTemplates WHERE IsActive = 1 ORDER BY TemplateName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string tName = r["TemplateName"].ToString();
                            string desc = r["Description"]?.ToString();
                            string summary = !string.IsNullOrWhiteSpace(desc)
                                ? $"{tName}: {desc}"
                                : $"{tName} ({r["PartsServiceMonths"]}mo Parts / {r["CompressorMonths"]}mo Compressor)";
                            cmbWarranty.Items.Add(new WarrantyOption { Display = tName, Summary = summary });
                        }
                    }
                }
            }
            catch { }
            cmbWarranty.SelectedIndex = cmbWarranty.Items.Count > 1 ? 1 : 0;
        }

        private decimal GetSelectedServiceFeeAmount()
        {
            return ServiceFeeSelectionDialog.CalculateTotal(selectedServiceFees, selectedTubingFeet);
        }

        private void UpdateServiceFeeButtonText()
        {
            btnSelectServiceFees.Text = "Choose Fees (₱" + GetSelectedServiceFeeAmount().ToString("N2") + ")";
        }

        private void btnSelectServiceFees_Click(object sender, EventArgs e)
        {
            using (var dialog = new ServiceFeeSelectionDialog(availableServiceFees, selectedServiceFees, selectedTubingFeet))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                selectedServiceFees = dialog.SelectedFees;
                selectedTubingFeet = dialog.TubingFeet;
            }
            UpdateServiceFeeButtonText();
            if (selectedItemId > 0 && unitPrice > 0m) ApplyAutoDownPayment();
            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private string GetInstallationNotesWithFeeBreakdown()
        {
            return ServiceFeeSelectionDialog.ComposeInstallationNotes(txtInstallationNotes.Text, selectedServiceFees, selectedTubingFeet);
        }

        private decimal GetSelectedDeliveryFee()
        {
            return cmbServiceArea.SelectedItem is AreaOption a ? a.DeliveryFee : 0m;
        }

        private decimal GetEffectiveUnitPrice()
        {
            if (unitPrice <= 0m) return 0m;
            return unitPrice + GetSelectedServiceFeeAmount() + GetSelectedDeliveryFee();
        }

        private void cmbServiceArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectedItemId > 0 && unitPrice > 0m) ApplyAutoDownPayment();
            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private void LoadTechnicians()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    cmbTechnician.Items.Clear();
                    cmbTechnician.Items.Add("-- (Unassigned) --");
                    using (SqlCommand cmd = new SqlCommand("SELECT FullName FROM Technicians WHERE IsActive = 1 ORDER BY FullName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            cmbTechnician.Items.Add(r["FullName"].ToString());
                    }
                    cmbTechnician.SelectedIndex = cmbTechnician.Items.Count > 1 ? 1 : 0;
                }
            }
            catch
            {
                if (cmbTechnician.Items.Count == 0)
                {
                    cmbTechnician.Items.Add("-- (Unassigned) --");
                    cmbTechnician.SelectedIndex = 0;
                }
            }
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT CustomerID, FullName, ContactNumber, Email, InstallationAddress, ValidIDType, ValidIDInfo, ServiceArea
                                     FROM Customers
                                     ORDER BY FullName ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        dtCustomers = new DataTable();
                        da.Fill(dtCustomers);

                        cmbCustomerList.Items.Clear();
                        cmbCustomerList.Items.Add("-- (New / Walk-in Customer) --");

                        foreach (DataRow row in dtCustomers.Rows)
                        {
                            cmbCustomerList.Items.Add(row["FullName"].ToString() + " (#" + row["CustomerID"].ToString() + ")");
                        }

                        cmbCustomerList.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBrandFilter()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT DISTINCT inv.Brand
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
                                     ORDER BY inv.Brand";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dtBrands = new DataTable();
                        da.Fill(dtBrands);

                        cmbBrandFilter.Items.Clear();
                        cmbBrandFilter.Items.Add("-- (All Brands) --");
                        foreach (DataRow row in dtBrands.Rows)
                        {
                            cmbBrandFilter.Items.Add(row["Brand"].ToString());
                        }

                        cmbBrandFilter.SelectedIndex = -1; 
                    }
                }
            }
            catch
            {
            }
        }

        private void cmbBrandFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedBrand = null;
            if (cmbBrandFilter.SelectedIndex > 0)
            {
                selectedBrand = cmbBrandFilter.SelectedItem.ToString();
            }

            LoadAvailableACUnits(selectedBrand);
        }

        private void LoadAvailableACUnits(string brandFilter = null)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT inv.ItemID, inv.Brand, inv.Model, inv.UnitType, inv.Horsepower, inv.InverterStatus,
                                            inv.ConditionStatus, inv.SerialNumber, inv.CashPrice, inv.StockQty,
                                            inv.StockQty - reservations.ReservedQty AS AvailableQty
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
                                                        AND inv.ConditionStatus IN ('New', 'Used - Inspected', 'Refurbished', 'Repossessed / Second-Hand', 'Repossessed / Refurbished')";

                                     if (!string.IsNullOrWhiteSpace(brandFilter))
                    {
                        query += " AND Brand = @Brand";
                    }

                    query += " ORDER BY Brand, Horsepower";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(brandFilter))
                        {
                            cmd.Parameters.AddWithValue("@Brand", brandFilter);
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        dtACUnits = new DataTable();
                        da.Fill(dtACUnits);

                        cmbSelectACUnit.Items.Clear();
                        foreach (DataRow row in dtACUnits.Rows)
                        {
                            string condition = row["ConditionStatus"]?.ToString();
                            string conditionLabel = condition == "Repossessed / Second-Hand" ? " [SECOND-HAND]" :
                                condition == "Repossessed / Refurbished" ? " [REPOSSESSED / REFURBISHED]" : "";
                            string display = string.Format("{0} {1}{2} ({3} {4}) - [Available: {5}]",
                                row["Brand"], row["Model"], conditionLabel, row["Horsepower"], row["UnitType"], row["AvailableQty"]);
                            cmbSelectACUnit.Items.Add(display);
                        }

                        // Auto-widen the dropdown so long names are never cut off
                        if (cmbSelectACUnit.Items.Count > 0)
                        {
                            int maxWidth = cmbSelectACUnit.Width;
                            using (System.Drawing.Graphics g = cmbSelectACUnit.CreateGraphics())
                            {
                                foreach (string item in cmbSelectACUnit.Items)
                                {
                                    int w = (int)g.MeasureString(item, cmbSelectACUnit.Font).Width + 20;
                                    if (w > maxWidth) maxWidth = w;
                                }
                            }
                            cmbSelectACUnit.DropDownWidth = maxWidth;
                        }

                        cmbSelectACUnit.SelectedIndex = -1; // Start blank until user picks a model
                        lblBrandDisplay.Text = "-";
                        lblHPDisplay.Text = "-";
                        lblSerialDisplay.Text = "-";
                        lblPriceDisplay.Text = "₱0.00";
                        selectedItemId = 0;
                        unitPrice = 0m;
                        dgvSchedulePreview.DataSource = null;
                        UpdateSummaryLabels(nudDownPayment.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading AC stock: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIdPhotos_Click(object sender, EventArgs e)
        {
            bool allowEdit = selectedCustomerId <= 0;
            string idType = cmbIdType.SelectedIndex > 0 ? cmbIdType.SelectedItem.ToString() : "Unspecified";
            string title = allowEdit
                ? "Upload Valid ID Photos (Front & Back)"
                : $"Valid ID Photos — {txtCustomerName.Text.Trim()}";
            if (CustomerIdPhotoHelper.ShowUploadOrEditDialog(this, title, $"ID Type: {idType}", ref idFrontBytes, ref idBackBytes, allowEdit))
            {
                btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(idFrontBytes, idBackBytes, readOnly: !allowEdit);
            }
        }

        private void cmbCustomerList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCustomerList.SelectedIndex <= 0)
            {
                selectedCustomerId = 0;
                idFrontBytes = null;
                idBackBytes = null;
                txtCustomerName.Clear();
                txtContactNumber.Clear();
                txtEmail.Clear();
                txtAddress.Clear();

                // Unlock fields – white background, editable
                txtCustomerName.ReadOnly = false;
                txtContactNumber.ReadOnly = false;
                txtEmail.ReadOnly = false;
                txtAddress.ReadOnly = false;
                cmbIdType.Enabled = true;
                cmbIdType.SelectedIndex = 0;
                cmbServiceArea.SelectedIndex = 0;
                btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(null, null, readOnly: false);

                txtCustomerName.BackColor = System.Drawing.SystemColors.Window;
                txtContactNumber.BackColor = System.Drawing.SystemColors.Window;
                txtEmail.BackColor = System.Drawing.SystemColors.Window;
                txtAddress.BackColor = System.Drawing.SystemColors.Window;
            }
=======
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace test1
{
    public partial class FormNewSale : Form
    {
        private DataTable dtCustomers = new DataTable();
        private DataTable dtACUnits = new DataTable();
        private int selectedCustomerId = 0;
        private byte[] idFrontBytes = null;
        private byte[] idBackBytes = null;
        private int selectedItemId = 0;
        private decimal unitPrice = 0m;
        private decimal defaultDownPaymentPercent = 16.67m;
        private int defaultTermsMonths = 6;
        private System.Collections.Generic.List<InstallmentPlanInfo> activePlans = new System.Collections.Generic.List<InstallmentPlanInfo>();
        private readonly List<ServiceFeeOption> availableServiceFees = new List<ServiceFeeOption>();
        private List<ServiceFeeOption> selectedServiceFees = new List<ServiceFeeOption>();
        private decimal selectedTubingFeet;

        public FormNewSale()
        {
            InitializeComponent();
        }

        private void FormNewSale_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            UiStyleHelper.StyleAllDataGridViews(this);
            LoadInstallmentSettings(applyToCurrentUnit: false);

            dtpContractDate.Value = DateTime.Now;
            LoadValidIDTypes();
            LoadServiceAreas();
            LoadServiceFees();
            LoadWarrantyTemplates();
            LoadCustomers();
            LoadBrandFilter();
            LoadAvailableACUnits();
            LoadTechnicians();
        }

        private void LoadInstallmentSettings(bool applyToCurrentUnit)
        {
            DatabaseHelper.GetInstallmentDefaults(
                out defaultDownPaymentPercent,
                out defaultTermsMonths);

            activePlans = DatabaseHelper.GetActiveInstallmentPlans();
            PopulateTermsDropdown();

            if (applyToCurrentUnit && selectedItemId > 0 && unitPrice > 0m)
            {
                ApplyAutoDownPayment();
            }

            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private void PopulateTermsDropdown()
        {
            cmbTerms.Items.Clear();
            int defaultIdx = 0;
            for (int i = 0; i < activePlans.Count; i++)
            {
                cmbTerms.Items.Add(activePlans[i]);
                if (activePlans[i].Months == defaultTermsMonths)
                    defaultIdx = i;
            }

            if (cmbTerms.Items.Count > 0)
            {
                cmbTerms.SelectedIndex = defaultIdx;
            }
            UpdateInterestRateLabel();
        }

        private void ApplyAutoDownPayment()
        {
            decimal totalUnit = GetEffectiveUnitPrice();
            decimal autoDp = Math.Round(totalUnit * (defaultDownPaymentPercent / 100m), 2);
            autoDp = Math.Min(nudDownPayment.Maximum, Math.Max(nudDownPayment.Minimum, Math.Min(totalUnit, autoDp)));
            nudDownPayment.Value = autoDp;
        }

        private sealed class AreaOption
        {
            public string AreaLabel { get; set; }
            public decimal DeliveryFee { get; set; }
            public override string ToString() => DeliveryFee > 0 ? $"{AreaLabel} (+₱{DeliveryFee:N2})" : AreaLabel;
        }

        private sealed class WarrantyOption
        {
            public string Summary { get; set; }
            public string Display { get; set; }
            public override string ToString() => Display;
        }

        private void LoadValidIDTypes()
        {
            cmbIdType.Items.Clear();
            cmbIdType.Items.Add("-- ID Type --");
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT IDTypeName FROM ValidIDTypes WHERE IsActive = 1 ORDER BY IDTypeName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) cmbIdType.Items.Add(r["IDTypeName"].ToString());
                    }
                }
            }
            catch { }
            cmbIdType.SelectedIndex = 0;
        }

        private void LoadServiceAreas()
        {
            cmbServiceArea.Items.Clear();
            cmbServiceArea.Items.Add(new AreaOption { AreaLabel = "-- (Unspecified Area) --", DeliveryFee = 0m });
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT AreaName + ', ' + CityMunicipality AS AreaLabel, DeliveryFee FROM ServiceAreas WHERE IsActive = 1 ORDER BY CityMunicipality, AreaName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            cmbServiceArea.Items.Add(new AreaOption
                            {
                                AreaLabel = r["AreaLabel"].ToString(),
                                DeliveryFee = r["DeliveryFee"] == DBNull.Value ? 0m : Convert.ToDecimal(r["DeliveryFee"])
                            });
                        }
                    }
                }
            }
            catch { }
            cmbServiceArea.SelectedIndex = 0;
        }

        private void LoadServiceFees()
        {
            availableServiceFees.Clear();
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT ServiceName, DefaultAmount, UnitLabel FROM ServiceFees WHERE IsActive = 1 ORDER BY DefaultAmount, ServiceName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            availableServiceFees.Add(new ServiceFeeOption
                            {
                                Name = r["ServiceName"].ToString(),
                                UnitAmount = r["DefaultAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(r["DefaultAmount"]),
                                UnitLabel = r["UnitLabel"] == DBNull.Value ? "per job" : r["UnitLabel"].ToString()
                            });
                        }
                    }
                }
            }
            catch { }

            if (availableServiceFees.Count == 0)
                availableServiceFees.Add(new ServiceFeeOption { Name = "Free Standard Installation", UnitAmount = 0m, UnitLabel = "per unit" });

            selectedServiceFees.Clear();
            foreach (ServiceFeeOption option in availableServiceFees)
            {
                if (option.IsInstallation)
                {
                    selectedServiceFees.Add(option);
                    break;
                }
            }
            selectedTubingFeet = 0m;
            UpdateServiceFeeButtonText();
        }

        private void LoadWarrantyTemplates()
        {
            cmbWarranty.Items.Clear();
            cmbWarranty.Items.Add(new WarrantyOption { Display = "-- (No Warranty Template) --", Summary = "" });
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT TemplateName, PartsServiceMonths, CompressorMonths, Description FROM WarrantyTemplates WHERE IsActive = 1 ORDER BY TemplateName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string tName = r["TemplateName"].ToString();
                            string desc = r["Description"]?.ToString();
                            string summary = !string.IsNullOrWhiteSpace(desc)
                                ? $"{tName}: {desc}"
                                : $"{tName} ({r["PartsServiceMonths"]}mo Parts / {r["CompressorMonths"]}mo Compressor)";
                            cmbWarranty.Items.Add(new WarrantyOption { Display = tName, Summary = summary });
                        }
                    }
                }
            }
            catch { }
            cmbWarranty.SelectedIndex = cmbWarranty.Items.Count > 1 ? 1 : 0;
        }

        private decimal GetSelectedServiceFeeAmount()
        {
            return ServiceFeeSelectionDialog.CalculateTotal(selectedServiceFees, selectedTubingFeet);
        }

        private void UpdateServiceFeeButtonText()
        {
            btnSelectServiceFees.Text = "Choose Fees (₱" + GetSelectedServiceFeeAmount().ToString("N2") + ")";
        }

        private void btnSelectServiceFees_Click(object sender, EventArgs e)
        {
            using (var dialog = new ServiceFeeSelectionDialog(availableServiceFees, selectedServiceFees, selectedTubingFeet))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                selectedServiceFees = dialog.SelectedFees;
                selectedTubingFeet = dialog.TubingFeet;
            }
            UpdateServiceFeeButtonText();
            if (selectedItemId > 0 && unitPrice > 0m) ApplyAutoDownPayment();
            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private string GetInstallationNotesWithFeeBreakdown()
        {
            return ServiceFeeSelectionDialog.ComposeInstallationNotes(txtInstallationNotes.Text, selectedServiceFees, selectedTubingFeet);
        }

        private decimal GetSelectedDeliveryFee()
        {
            return cmbServiceArea.SelectedItem is AreaOption a ? a.DeliveryFee : 0m;
        }

        private decimal GetEffectiveUnitPrice()
        {
            if (unitPrice <= 0m) return 0m;
            return unitPrice + GetSelectedServiceFeeAmount() + GetSelectedDeliveryFee();
        }

        private void cmbServiceArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectedItemId > 0 && unitPrice > 0m) ApplyAutoDownPayment();
            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private void LoadTechnicians()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    cmbTechnician.Items.Clear();
                    cmbTechnician.Items.Add("-- (Unassigned) --");
                    using (SqlCommand cmd = new SqlCommand("SELECT FullName FROM Technicians WHERE IsActive = 1 ORDER BY FullName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            cmbTechnician.Items.Add(r["FullName"].ToString());
                    }
                    cmbTechnician.SelectedIndex = cmbTechnician.Items.Count > 1 ? 1 : 0;
                }
            }
            catch
            {
                if (cmbTechnician.Items.Count == 0)
                {
                    cmbTechnician.Items.Add("-- (Unassigned) --");
                    cmbTechnician.SelectedIndex = 0;
                }
            }
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT CustomerID, FullName, ContactNumber, Email, InstallationAddress, ValidIDType, ValidIDInfo, ServiceArea
                                     FROM Customers
                                     ORDER BY FullName ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        dtCustomers = new DataTable();
                        da.Fill(dtCustomers);

                        cmbCustomerList.Items.Clear();
                        cmbCustomerList.Items.Add("-- (New / Walk-in Customer) --");

                        foreach (DataRow row in dtCustomers.Rows)
                        {
                            cmbCustomerList.Items.Add(row["FullName"].ToString() + " (#" + row["CustomerID"].ToString() + ")");
                        }

                        cmbCustomerList.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBrandFilter()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT DISTINCT inv.Brand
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
                                     ORDER BY inv.Brand";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dtBrands = new DataTable();
                        da.Fill(dtBrands);

                        cmbBrandFilter.Items.Clear();
                        cmbBrandFilter.Items.Add("-- (All Brands) --");
                        foreach (DataRow row in dtBrands.Rows)
                        {
                            cmbBrandFilter.Items.Add(row["Brand"].ToString());
                        }

                        cmbBrandFilter.SelectedIndex = -1; 
                    }
                }
            }
            catch
            {
            }
        }

        private void cmbBrandFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedBrand = null;
            if (cmbBrandFilter.SelectedIndex > 0)
            {
                selectedBrand = cmbBrandFilter.SelectedItem.ToString();
            }

            LoadAvailableACUnits(selectedBrand);
        }

        private void LoadAvailableACUnits(string brandFilter = null)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT inv.ItemID, inv.Brand, inv.Model, inv.UnitType, inv.Horsepower, inv.InverterStatus,
                                            inv.ConditionStatus, inv.SerialNumber, inv.CashPrice, inv.StockQty,
                                            inv.StockQty - reservations.ReservedQty AS AvailableQty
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
                                                        AND inv.ConditionStatus IN ('New', 'Used - Inspected', 'Refurbished', 'Repossessed / Second-Hand', 'Repossessed / Refurbished')";

                                     if (!string.IsNullOrWhiteSpace(brandFilter))
                    {
                        query += " AND Brand = @Brand";
                    }

                    query += " ORDER BY Brand, Horsepower";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(brandFilter))
                        {
                            cmd.Parameters.AddWithValue("@Brand", brandFilter);
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        dtACUnits = new DataTable();
                        da.Fill(dtACUnits);

                        cmbSelectACUnit.Items.Clear();
                        foreach (DataRow row in dtACUnits.Rows)
                        {
                            string condition = row["ConditionStatus"]?.ToString();
                            string conditionLabel = condition == "Repossessed / Second-Hand" ? " [SECOND-HAND]" :
                                condition == "Repossessed / Refurbished" ? " [REPOSSESSED / REFURBISHED]" : "";
                            string display = string.Format("{0} {1}{2} ({3} {4}) - [Available: {5}]",
                                row["Brand"], row["Model"], conditionLabel, row["Horsepower"], row["UnitType"], row["AvailableQty"]);
                            cmbSelectACUnit.Items.Add(display);
                        }

                        // Auto-widen the dropdown so long names are never cut off
                        if (cmbSelectACUnit.Items.Count > 0)
                        {
                            int maxWidth = cmbSelectACUnit.Width;
                            using (System.Drawing.Graphics g = cmbSelectACUnit.CreateGraphics())
                            {
                                foreach (string item in cmbSelectACUnit.Items)
                                {
                                    int w = (int)g.MeasureString(item, cmbSelectACUnit.Font).Width + 20;
                                    if (w > maxWidth) maxWidth = w;
                                }
                            }
                            cmbSelectACUnit.DropDownWidth = maxWidth;
                        }

                        cmbSelectACUnit.SelectedIndex = -1; // Start blank until user picks a model
                        lblBrandDisplay.Text = "-";
                        lblHPDisplay.Text = "-";
                        lblSerialDisplay.Text = "-";
                        lblPriceDisplay.Text = "₱0.00";
                        selectedItemId = 0;
                        unitPrice = 0m;
                        dgvSchedulePreview.DataSource = null;
                        UpdateSummaryLabels(nudDownPayment.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading AC stock: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIdPhotos_Click(object sender, EventArgs e)
        {
            bool allowEdit = selectedCustomerId <= 0;
            string idType = cmbIdType.SelectedIndex > 0 ? cmbIdType.SelectedItem.ToString() : "Unspecified";
            string title = allowEdit
                ? "Upload Valid ID Photos (Front & Back)"
                : $"Valid ID Photos — {txtCustomerName.Text.Trim()}";
            if (CustomerIdPhotoHelper.ShowUploadOrEditDialog(this, title, $"ID Type: {idType}", ref idFrontBytes, ref idBackBytes, allowEdit))
            {
                btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(idFrontBytes, idBackBytes, readOnly: !allowEdit);
            }
        }

        private void cmbCustomerList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCustomerList.SelectedIndex <= 0)
            {
                selectedCustomerId = 0;
                idFrontBytes = null;
                idBackBytes = null;
                txtCustomerName.Clear();
                txtContactNumber.Clear();
                txtEmail.Clear();
                txtAddress.Clear();

                // Unlock fields – white background, editable
                txtCustomerName.ReadOnly = false;
                txtContactNumber.ReadOnly = false;
                txtEmail.ReadOnly = false;
                txtAddress.ReadOnly = false;
                cmbIdType.Enabled = true;
                cmbIdType.SelectedIndex = 0;
                cmbServiceArea.SelectedIndex = 0;
                btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(null, null, readOnly: false);

                txtCustomerName.BackColor = System.Drawing.SystemColors.Window;
                txtContactNumber.BackColor = System.Drawing.SystemColors.Window;
                txtEmail.BackColor = System.Drawing.SystemColors.Window;
                txtAddress.BackColor = System.Drawing.SystemColors.Window;
            }
            else
            {
                int index = cmbCustomerList.SelectedIndex - 1;
                if (index >= 0 && index < dtCustomers.Rows.Count)
                {
                    DataRow row = dtCustomers.Rows[index];
                    selectedCustomerId = Convert.ToInt32(row["CustomerID"]);
                    txtCustomerName.Text = row["FullName"].ToString();
                    txtContactNumber.Text = row["ContactNumber"].ToString();
                    txtEmail.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
                    txtAddress.Text = row["InstallationAddress"].ToString();

                    idFrontBytes = null;
                    idBackBytes = null;
                    try
                    {
                        using (var conn = DatabaseHelper.GetConnection())
                        {
                            conn.Open();
                            using (var cmd = new SqlCommand("SELECT ValidIDFront, ValidIDBack FROM Customers WHERE CustomerID = @ID", conn))
                            {
                                cmd.Parameters.AddWithValue("@ID", selectedCustomerId);
                                using (var r = cmd.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        idFrontBytes = r["ValidIDFront"] == DBNull.Value ? null : (byte[])r["ValidIDFront"];
                                        idBackBytes = r["ValidIDBack"] == DBNull.Value ? null : (byte[])r["ValidIDBack"];
                                    }
                                }
                            }
                        }
                    }
                    catch { }

                    string storedType = row["ValidIDType"] == DBNull.Value ? "" : row["ValidIDType"].ToString();
                    int typeIdx = !string.IsNullOrWhiteSpace(storedType) ? cmbIdType.FindStringExact(storedType) : 0;
                    cmbIdType.SelectedIndex = typeIdx >= 0 ? typeIdx : 0;
                    btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(idFrontBytes, idBackBytes, readOnly: true);

                    string area = row["ServiceArea"]?.ToString() ?? "";
                    cmbServiceArea.SelectedIndex = 0;
                    for (int i = 1; i < cmbServiceArea.Items.Count; i++)
                    {
                        if (cmbServiceArea.Items[i] is AreaOption ao && ao.AreaLabel.Equals(area, StringComparison.OrdinalIgnoreCase))
                        {
                            cmbServiceArea.SelectedIndex = i;
                            break;
                        }
                    }

                    // Lock fields – grey background signals read-only
                    txtCustomerName.ReadOnly = true;
                    txtContactNumber.ReadOnly = true;
                    txtEmail.ReadOnly = true;
                    txtAddress.ReadOnly = true;
                    cmbIdType.Enabled = false;

                    System.Drawing.Color locked = System.Drawing.Color.FromArgb(235, 235, 235);
                    txtCustomerName.BackColor = locked;
                    txtContactNumber.BackColor = locked;
                    txtEmail.BackColor = locked;
                    txtAddress.BackColor = locked;
                }
            }
        }

        private void cmbSelectACUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelectACUnit.SelectedIndex >= 0 && cmbSelectACUnit.SelectedIndex < dtACUnits.Rows.Count)
            {
                DataRow row = dtACUnits.Rows[cmbSelectACUnit.SelectedIndex];
                selectedItemId = Convert.ToInt32(row["ItemID"]);
                lblBrandDisplay.Text = row["Brand"].ToString() + " (" + row["UnitType"].ToString() + ")";
                lblHPDisplay.Text = row["Horsepower"].ToString() + " (" + row["InverterStatus"].ToString() + ")";
                lblSerialDisplay.Text = string.IsNullOrWhiteSpace(row["SerialNumber"].ToString()) ? "Auto-assigned" : row["SerialNumber"].ToString();

                unitPrice = row["CashPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(row["CashPrice"]);
                lblPriceDisplay.Text = "₱" + unitPrice.ToString("N2");

                ApplyAutoDownPayment();
                dgvSchedulePreview.DataSource = null;
                UpdateSummaryLabels(GetCurrentDownPayment());
            }
        }

        private void nudDownPayment_ValueChanged(object sender, EventArgs e)
        {
            UpdateSummaryLabels(nudDownPayment.Value);
        }

        private void nudDownPayment_TextChanged(object sender, EventArgs e)
        {
            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private void cmbTerms_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateInterestRateLabel();
            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private void UpdateInterestRateLabel()
        {
            lblInterestRate.Text = cmbTerms.SelectedItem is InstallmentPlanInfo plan
                ? $"Term interest: {plan.TotalInterestRate:0.##}%"
                : "Term interest: N/A";
        }

        private decimal GetCurrentDownPayment()
        {
            string raw = nudDownPayment.Text.Replace(",", "").Trim();
            if (string.IsNullOrEmpty(raw)) return 0m;
            return decimal.TryParse(raw, out decimal val) ? Math.Max(0m, val) : nudDownPayment.Value;
        }
        private decimal GetTotalPayable(decimal balance)
        {
            decimal ratePercent = cmbTerms.SelectedItem is InstallmentPlanInfo plan ? plan.TotalInterestRate : 0m;
            return balance + (balance * (ratePercent / 100m));
        }

        private void UpdateSummaryLabels(decimal downPayment)
        {
            decimal installationFee = GetSelectedServiceFeeAmount();
            decimal deliveryFee = GetSelectedDeliveryFee();
            string feeBreakdown = ServiceFeeSelectionDialog.FormatBreakdown(selectedServiceFees, selectedTubingFeet);
            decimal effectiveUnit = GetEffectiveUnitPrice();
            decimal balance = Math.Max(0m, effectiveUnit - downPayment);
            int months = GetSelectedMonths();
            decimal interestRate = cmbTerms.SelectedItem is InstallmentPlanInfo plan ? plan.TotalInterestRate : 0m;
            decimal totalPayable = GetTotalPayable(balance);
            decimal interestAmount = totalPayable - balance;
            decimal monthlyDue = months > 0 ? Math.Round(totalPayable / months, 2) : 0m;
            decimal finalPayment = months > 0 ? totalPayable - (monthlyDue * (months - 1)) : 0m;
            decimal contractTotal = downPayment + totalPayable;

            lblRemainingBalance.Text = "₱" + totalPayable.ToString("N2");
            lblMonthlyDue.Text = "₱" + monthlyDue.ToString("N2") + " / month";
            if (unitPrice <= 0m)
            {
                lblCalculationBreakdown.Text = "Select a unit to see its price, fees, interest, and payment breakdown.";
                return;
            }

            lblCalculationBreakdown.Text =
                $"Unit price: ₱{unitPrice:N2}\r\n" +
                $"Installation / add-on fees: + ₱{installationFee:N2}\r\n" +
                (string.IsNullOrWhiteSpace(feeBreakdown) ? "  None selected\r\n" : feeBreakdown + "\r\n") +
                $"Delivery fee: + ₱{deliveryFee:N2}\r\n" +
                $"Sale price: ₱{effectiveUnit:N2}\r\n" +
                $"Down payment: - ₱{downPayment:N2}\r\n" +
                $"Financed principal: ₱{balance:N2}\r\n" +
                $"Term interest ({months} months at {interestRate:0.##}% total): ₱{balance:N2} × {interestRate:0.##}% = ₱{interestAmount:N2}\r\n" +
                $"Installment total: ₱{totalPayable:N2}\r\n" +
                $"Monthly payment: ₱{totalPayable:N2} ÷ {months} = ₱{monthlyDue:N2}\r\n" +
                $"Final scheduled payment (rounding adjustment): ₱{finalPayment:N2}\r\n" +
                $"Total contract including down payment: ₱{contractTotal:N2}";
        }

        private void GenerateSchedulePreview()
        {
            decimal downPayment = GetCurrentDownPayment();
            decimal effectiveUnit = GetEffectiveUnitPrice();
            decimal balance = Math.Max(0m, effectiveUnit - downPayment);
            int months = GetSelectedMonths();
            decimal totalPayable = GetTotalPayable(balance);
            decimal monthlyDue = months > 0 ? Math.Round(totalPayable / months, 2) : 0m;

            UpdateSummaryLabels(downPayment);

            DataTable dt = new DataTable();
            dt.Columns.Add("Month #", typeof(string));
            dt.Columns.Add("Due Date", typeof(string));
            dt.Columns.Add("Amount Due", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            DateTime startDate = dtpContractDate.Value;
            for (int i = 1; i <= months; i++)
            {
                DateTime dueDate = startDate.AddMonths(i);

                // Last month absorbs rounding so the preview adds up to totalPayable
                decimal amountDue = i == months
                    ? totalPayable - (monthlyDue * (months - 1))
                    : monthlyDue;

                dt.Rows.Add("Month " + i, dueDate.ToString("MMM dd, yyyy"), "₱" + amountDue.ToString("N2"), "Scheduled");
            }

            dgvSchedulePreview.DataSource = dt;
        }

        private int GetSelectedMonths()
        {
            if (cmbTerms.SelectedItem is InstallmentPlanInfo plan && plan.Months > 0)
                return plan.Months;

            if (cmbTerms.SelectedItem == null) return 6;
            string selected = cmbTerms.SelectedItem.ToString();
            string digits = "";
            foreach (char c in selected)
            {
                if (char.IsDigit(c)) digits += c;
                else if (digits.Length > 0) break;
            }

            return int.TryParse(digits, out int m) && m > 0 ? m : 6;
        }

        private void btnPreviewSchedule_Click(object sender, EventArgs e)
        {
            if (selectedItemId <= 0)
            {
                MessageBox.Show("Please select an AC unit first.", "Select AC Unit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GenerateSchedulePreview();
        }

        private void btnSaveContract_Click(object sender, EventArgs e)
        {
            //validate contact number format
            if (!Regex.IsMatch(txtContactNumber.Text.Trim(), @"^09[0-9]{9}$"))
            {
                MessageBox.Show("Contact number must be 11 digits, numbers only, and start with 09 (e.g. 09171234567).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNumber.Focus();
                return;
            }

            if (selectedItemId <= 0)
            {
                MessageBox.Show("Please select an AC unit from the inventory.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please specify the customer name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Please specify the contact number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNumber.Focus();
                return;
            }

            decimal downPayment = GetCurrentDownPayment();
            decimal extraFees = GetSelectedServiceFeeAmount() + GetSelectedDeliveryFee();
            string installationNotes = GetInstallationNotesWithFeeBreakdown();
            decimal effectiveUnit = GetEffectiveUnitPrice();
            decimal principalBalance = Math.Max(0m, effectiveUnit - downPayment);
            int months = GetSelectedMonths();
            decimal totalInterestRate = cmbTerms.SelectedItem is InstallmentPlanInfo selectedPlan ? selectedPlan.TotalInterestRate : 0m;
            decimal totalPayable = GetTotalPayable(principalBalance);
            decimal contractTotal = downPayment + totalPayable;
            decimal monthlyAmortization = months > 0 ? Math.Round(totalPayable / months, 2) : 0m;

            string serviceArea = cmbServiceArea.SelectedIndex > 0 && cmbServiceArea.SelectedItem is AreaOption ao ? ao.AreaLabel : null;
            string warrantyTerms = cmbWarranty.SelectedItem is WarrantyOption wo && !string.IsNullOrWhiteSpace(wo.Summary) ? wo.Summary : null;
            string validIdType = cmbIdType.Enabled && cmbIdType.SelectedIndex > 0 ? cmbIdType.SelectedItem.ToString() : null;
            string combinedValidId = CustomerIdPhotoHelper.BuildIdSummary(validIdType, idFrontBytes, idBackBytes);
            string custEmail = txtEmail.Text.Trim();

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            bool productFound = false;
                            bool isPriceApproved = false;
                            bool hasCashPrice = false;
                            bool isSellableCondition = false;
                            int availableStock = 0;
                            decimal currentCashPrice = 0m;
                            using (SqlCommand cmdPrice = new SqlCommand(@"SELECT inv.CashPrice, inv.IsSellingPriceApproved, inv.ConditionStatus,
                                                                                inv.StockQty - reservations.ReservedQty AS AvailableStock
                                                                         FROM Inventory inv WITH (UPDLOCK, HOLDLOCK)
                                                                         CROSS APPLY
                                                                         (
                                                                             SELECT COUNT(*) AS ReservedQty
                                                                             FROM SalesContracts sc
                                                                             WHERE sc.ItemID = inv.ItemID
                                                                               AND sc.InstallationStatus = 'Pending Installation'
                                                                         ) reservations
                                                                         WHERE inv.ItemID = @ItemID", conn, trans))
                            {
                                cmdPrice.Parameters.AddWithValue("@ItemID", selectedItemId);
                                using (SqlDataReader priceReader = cmdPrice.ExecuteReader())
                                {
                                    if (priceReader.Read())
                                    {
                                        productFound = true;
                                        availableStock = Convert.ToInt32(priceReader["AvailableStock"]);
                                        isPriceApproved = Convert.ToBoolean(priceReader["IsSellingPriceApproved"]);
                                        string conditionStatus = priceReader["ConditionStatus"]?.ToString();
                                        isSellableCondition = conditionStatus == "New" || conditionStatus == "Used - Inspected" || conditionStatus == "Refurbished" || conditionStatus == "Repossessed / Second-Hand" || conditionStatus == "Repossessed / Refurbished";
                                        hasCashPrice = priceReader["CashPrice"] != DBNull.Value;
                                        if (hasCashPrice)
                                            currentCashPrice = Convert.ToDecimal(priceReader["CashPrice"]);
                                    }
                                }
                            }

                            if (!productFound || availableStock <= 0)
                            {
                                trans.Rollback();
                                MessageBox.Show("This product has no unreserved stock available. Another sale may have reserved the remaining unit(s).", "Stock Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (!isPriceApproved || !isSellableCondition || !hasCashPrice || currentCashPrice <= 0m)
                            {
                                trans.Rollback();
                                MessageBox.Show("This product is pending administrator Selling Price approval and cannot be sold.", "Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (currentCashPrice != unitPrice)
                            {
                                unitPrice = currentCashPrice;
                                lblPriceDisplay.Text = "₱" + unitPrice.ToString("N2");
                                dgvSchedulePreview.DataSource = null;
                                UpdateSummaryLabels(GetCurrentDownPayment());
                                trans.Rollback();
                                MessageBox.Show("The Selling Price changed while this sale was being prepared. Review the updated totals and save again.", "Price Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            // 1. Ensure Customer exists
                            int customerId = selectedCustomerId;
                            if (customerId <= 0)
                            {
                                string insertCust = @"INSERT INTO Customers (FullName, ContactNumber, Email, InstallationAddress, ValidIDType, ValidIDInfo, ValidIDFront, ValidIDBack, ServiceArea, DateRegistered, CustomerStatus)
                                                     OUTPUT INSERTED.CustomerID
                                                     VALUES (@FullName, @ContactNumber, @Email, @InstallationAddress, @ValidIDType, @ValidIDInfo, @ValidIDFront, @ValidIDBack, @ServiceArea, GETDATE(), 'Active')";

                                using (SqlCommand cmdCust = new SqlCommand(insertCust, conn, trans))
                                {
                                    cmdCust.Parameters.AddWithValue("@FullName", txtCustomerName.Text.Trim());
                                    cmdCust.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                                    cmdCust.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(custEmail) ? (object)DBNull.Value : custEmail);
                                    cmdCust.Parameters.AddWithValue("@InstallationAddress", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                                    cmdCust.Parameters.AddWithValue("@ValidIDType", string.IsNullOrWhiteSpace(validIdType) ? (object)DBNull.Value : validIdType);
                                    cmdCust.Parameters.AddWithValue("@ValidIDInfo", string.IsNullOrWhiteSpace(combinedValidId) ? (object)DBNull.Value : combinedValidId);
                                    cmdCust.Parameters.Add("@ValidIDFront", SqlDbType.VarBinary, -1).Value = (object)idFrontBytes ?? DBNull.Value;
                                    cmdCust.Parameters.Add("@ValidIDBack", SqlDbType.VarBinary, -1).Value = (object)idBackBytes ?? DBNull.Value;
                                    cmdCust.Parameters.AddWithValue("@ServiceArea", string.IsNullOrWhiteSpace(serviceArea) ? (object)DBNull.Value : serviceArea);
                                    customerId = (int)cmdCust.ExecuteScalar();
                                }
                            }

                            // 2. Insert Sales Contract (Note: Stock is NOT deducted yet per SAP SD; deducts upon installation!)
                            string assignedTech = (cmbTechnician.SelectedIndex > 0 && cmbTechnician.SelectedItem != null)
                                ? cmbTechnician.SelectedItem.ToString()
                                : null;

                            string insertContract = @"INSERT INTO SalesContracts
                                                     (CustomerID, ItemID, ContractDate, TotalAmount, DownPayment, RemainingBalance, TermsMonths, MonthlyAmortization, FinancedPrincipal, OriginalInterestRate, ContractStatus, InstallationNotes, AssignedTechnician, WarrantyTerms, ServiceFeeAmount, ServiceArea, CreatedAt, InstallationStatus)
                                                     OUTPUT INSERTED.ContractID
                                                     VALUES
                                                     (@CustomerID, @ItemID, @ContractDate, @TotalAmount, @DownPayment, @RemainingBalance, @TermsMonths, @MonthlyAmortization, @FinancedPrincipal, @OriginalInterestRate, 'Active', @InstallationNotes, @AssignedTechnician, @WarrantyTerms, @ServiceFeeAmount, @ServiceArea, GETDATE(), 'Pending Installation')";

                            int contractId = 0;
                            using (SqlCommand cmdContract = new SqlCommand(insertContract, conn, trans))
                            {
                                cmdContract.Parameters.AddWithValue("@CustomerID", customerId);
                                cmdContract.Parameters.AddWithValue("@ItemID", selectedItemId);
                                cmdContract.Parameters.AddWithValue("@ContractDate", dtpContractDate.Value.Date);
                                cmdContract.Parameters.AddWithValue("@TotalAmount", contractTotal);
                                cmdContract.Parameters.AddWithValue("@DownPayment", downPayment);
                                cmdContract.Parameters.AddWithValue("@RemainingBalance", totalPayable);
                                cmdContract.Parameters.AddWithValue("@TermsMonths", months);
                                cmdContract.Parameters.AddWithValue("@MonthlyAmortization", monthlyAmortization);
                                cmdContract.Parameters.AddWithValue("@FinancedPrincipal", principalBalance);
                                cmdContract.Parameters.AddWithValue("@OriginalInterestRate", totalInterestRate);
                                cmdContract.Parameters.AddWithValue("@InstallationNotes", string.IsNullOrWhiteSpace(installationNotes) ? (object)DBNull.Value : installationNotes);
                                cmdContract.Parameters.AddWithValue("@AssignedTechnician", string.IsNullOrWhiteSpace(assignedTech) ? (object)DBNull.Value : assignedTech);
                                cmdContract.Parameters.AddWithValue("@WarrantyTerms", string.IsNullOrWhiteSpace(warrantyTerms) ? (object)DBNull.Value : warrantyTerms);
                                cmdContract.Parameters.AddWithValue("@ServiceFeeAmount", extraFees);
                                cmdContract.Parameters.AddWithValue("@ServiceArea", string.IsNullOrWhiteSpace(serviceArea) ? (object)DBNull.Value : serviceArea);

                                contractId = (int)cmdContract.ExecuteScalar();
                            }

                            // 3. Generate Installment Schedule rows
                            DateTime startDate = dtpContractDate.Value.Date;
                            for (int i = 1; i <= months; i++)
                            {
                                DateTime dueDate = startDate.AddMonths(i);
                                // Keep the schedule total equal to the exact totalPayable.
                                // The final month absorbs any currency rounding difference.
                                decimal amountDue = i == months
                                    ? totalPayable - (monthlyAmortization * (months - 1))
                                    : monthlyAmortization;
                                string insertSched = @"INSERT INTO InstallmentSchedule (ContractID, MonthNumber, DueDate, AmountDue, AmountPaid, Status)
                                                      VALUES (@ContractID, @MonthNumber, @DueDate, @AmountDue, 0.00, 'UNPAID')";

                                using (SqlCommand cmdSched = new SqlCommand(insertSched, conn, trans))
                                {
                                    cmdSched.Parameters.AddWithValue("@ContractID", contractId);
                                    cmdSched.Parameters.AddWithValue("@MonthNumber", i);
                                    cmdSched.Parameters.AddWithValue("@DueDate", dueDate);
                                    cmdSched.Parameters.AddWithValue("@AmountDue", amountDue);
                                    cmdSched.ExecuteNonQuery();
                                }
                            }

                            // 4. Record down payment transaction if > 0
                            if (downPayment > 0)
                            {
                                string insertDownPayment = @"INSERT INTO PaymentTransactions (ContractID, ScheduleID, PaymentDate, Amount, PaymentType, PaymentMethod, ReferenceReceipt, ReceivedBy)
                                                            VALUES (@ContractID, NULL, GETDATE(), @Amount, 'Down Payment', 'Cash', 'DOWN-PAYMENT', @ReceivedBy)";

                                using (SqlCommand cmdDown = new SqlCommand(insertDownPayment, conn, trans))
                                {
                                    cmdDown.Parameters.AddWithValue("@ContractID", contractId);
                                    cmdDown.Parameters.AddWithValue("@Amount", downPayment);
                                    cmdDown.Parameters.AddWithValue("@ReceivedBy", UserSession.FullName ?? "Staff");
                                    cmdDown.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();

                            MessageBox.Show(
                                string.Format("Installment Contract #{0} successfully created!\n\nCustomer: {1}\nContract Total: ₱{2:N2}\nDown Payment: ₱{3:N2}\nRemaining Balance: ₱{4:N2}\n\nA Job Order has been queued in 'Job Orders & Installation'. Physical stock will deduct when the technician confirms installation.",
                                    contractId, txtCustomerName.Text.Trim(), contractTotal, downPayment, totalPayable),
                                "Contract Created", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh available stock
                            txtInstallationNotes.Clear();
                            nudDownPayment.Value = 0;
                            LoadInstallmentSettings(applyToCurrentUnit: false);
                            LoadCustomers();
                            LoadBrandFilter();
                            LoadAvailableACUnits();
                        }
                        catch (Exception exInner)
                        {
                            trans.Rollback();
                            throw exInner;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save installment contract: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblRemainingBalance_Click(object sender, EventArgs e)
        {

        }

    }

    internal sealed class ServiceFeeOption
    {
        public string Name { get; set; }
        public decimal UnitAmount { get; set; }
        public string UnitLabel { get; set; }

        public bool IsPerFoot => !string.IsNullOrWhiteSpace(UnitLabel) &&
            (UnitLabel.IndexOf("foot", StringComparison.OrdinalIgnoreCase) >= 0 ||
             UnitLabel.IndexOf("feet", StringComparison.OrdinalIgnoreCase) >= 0 ||
             UnitLabel.Trim().Equals("ft", StringComparison.OrdinalIgnoreCase) ||
             UnitLabel.IndexOf("per ft", StringComparison.OrdinalIgnoreCase) >= 0 ||
             UnitLabel.IndexOf("/ft", StringComparison.OrdinalIgnoreCase) >= 0);

        public bool IsInstallation => !string.IsNullOrWhiteSpace(Name) &&
            Name.IndexOf("installation", StringComparison.OrdinalIgnoreCase) >= 0;

        public decimal CalculateAmount(decimal feet)
        {
            return UnitAmount * (IsPerFoot ? feet : 1m);
        }

        public override string ToString()
        {
            return UnitAmount > 0m
                ? Name + " (+₱" + UnitAmount.ToString("N2") + " " + (UnitLabel ?? "per job") + ")"
                : Name;
        }
    }

    internal sealed class ServiceFeeSelectionDialog : Form
    {
        private readonly CheckedListBox feeList = new CheckedListBox();
        private readonly NumericUpDown feetInput = new NumericUpDown();
        private readonly Label feetLabel = new Label();
        private readonly Label totalLabel = new Label();
        private readonly List<ServiceFeeOption> options;

        public List<ServiceFeeOption> SelectedFees { get; private set; }
        public decimal TubingFeet { get; private set; }

        public ServiceFeeSelectionDialog(List<ServiceFeeOption> availableFees, List<ServiceFeeOption> currentFees, decimal currentFeet)
        {
            options = availableFees ?? new List<ServiceFeeOption>();
            SelectedFees = new List<ServiceFeeOption>();

            Text = "Installation and Add-on Fees";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ClientSize = new Size(540, 430);

            Label instructions = new Label
            {
                Text = "Choose one installation option and any applicable add-ons. Fees are added together.",
                Location = new Point(15, 15),
                Size = new Size(510, 34)
            };
            feeList.Location = new Point(15, 55);
            feeList.Size = new Size(510, 285);
            feeList.CheckOnClick = true;
            feeList.IntegralHeight = false;
            feeList.ItemCheck += FeeList_ItemCheck;
            foreach (ServiceFeeOption fee in options)
                feeList.Items.Add(fee);

            bool hasPerFootFee = false;
            foreach (ServiceFeeOption fee in options)
                hasPerFootFee |= fee.IsPerFoot;
            feetLabel.Text = "Tubing length (feet):";
            feetLabel.Location = new Point(15, 355);
            feetLabel.Size = new Size(140, 24);
            feetLabel.Visible = hasPerFootFee;
            feetInput.Location = new Point(155, 352);
            feetInput.Size = new Size(100, 24);
            feetInput.Minimum = 0;
            feetInput.Maximum = 10000;
            feetInput.DecimalPlaces = 2;
            feetInput.Increment = 1m;
            feetInput.ThousandsSeparator = true;
            feetInput.Value = Math.Min(feetInput.Maximum, Math.Max(feetInput.Minimum, currentFeet));
            feetInput.Visible = hasPerFootFee;
            feetInput.ValueChanged += (sender, e) => UpdateTotalLabel();

            totalLabel.Text = "Total: ₱0.00";
            totalLabel.Location = new Point(15, 387);
            totalLabel.AutoSize = true;
            Button accept = new Button { Text = "Apply Fees", Location = new Point(335, 382), Size = new Size(95, 30) };
            Button cancel = new Button { Text = "Cancel", Location = new Point(435, 382), Size = new Size(90, 30), DialogResult = DialogResult.Cancel };
            accept.Click += Accept_Click;
            Controls.AddRange(new Control[] { instructions, feeList, feetLabel, feetInput, totalLabel, accept, cancel });
            AcceptButton = accept;
            CancelButton = cancel;

            bool hasCurrentSelection = currentFees != null && currentFees.Count > 0;
            if (hasCurrentSelection)
            {
                for (int i = 0; i < options.Count; i++)
                {
                    foreach (ServiceFeeOption current in currentFees)
                    {
                        if (string.Equals(options[i].Name, current.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            feeList.SetItemChecked(i, true);
                            break;
                        }
                    }
                }
            }
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
            else
            {
                for (int i = 0; i < options.Count; i++)
                {
<<<<<<< HEAD
                    DataRow row = dtCustomers.Rows[index];
                    selectedCustomerId = Convert.ToInt32(row["CustomerID"]);
                    txtCustomerName.Text = row["FullName"].ToString();
                    txtContactNumber.Text = row["ContactNumber"].ToString();
                    txtEmail.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
                    txtAddress.Text = row["InstallationAddress"].ToString();

                    idFrontBytes = null;
                    idBackBytes = null;
                    try
                    {
                        using (var conn = DatabaseHelper.GetConnection())
                        {
                            conn.Open();
                            using (var cmd = new SqlCommand("SELECT ValidIDFront, ValidIDBack FROM Customers WHERE CustomerID = @ID", conn))
                            {
                                cmd.Parameters.AddWithValue("@ID", selectedCustomerId);
                                using (var r = cmd.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        idFrontBytes = r["ValidIDFront"] == DBNull.Value ? null : (byte[])r["ValidIDFront"];
                                        idBackBytes = r["ValidIDBack"] == DBNull.Value ? null : (byte[])r["ValidIDBack"];
                                    }
                                }
                            }
                        }
                    }
                    catch { }

                    string storedType = row["ValidIDType"] == DBNull.Value ? "" : row["ValidIDType"].ToString();
                    int typeIdx = !string.IsNullOrWhiteSpace(storedType) ? cmbIdType.FindStringExact(storedType) : 0;
                    cmbIdType.SelectedIndex = typeIdx >= 0 ? typeIdx : 0;
                    btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(idFrontBytes, idBackBytes, readOnly: true);

                    string area = row["ServiceArea"]?.ToString() ?? "";
                    cmbServiceArea.SelectedIndex = 0;
                    for (int i = 1; i < cmbServiceArea.Items.Count; i++)
                    {
                        if (cmbServiceArea.Items[i] is AreaOption ao && ao.AreaLabel.Equals(area, StringComparison.OrdinalIgnoreCase))
                        {
                            cmbServiceArea.SelectedIndex = i;
                            break;
                        }
                    }

                    // Lock fields – grey background signals read-only
                    txtCustomerName.ReadOnly = true;
                    txtContactNumber.ReadOnly = true;
                    txtEmail.ReadOnly = true;
                    txtAddress.ReadOnly = true;
                    cmbIdType.Enabled = false;

                    System.Drawing.Color locked = System.Drawing.Color.FromArgb(235, 235, 235);
                    txtCustomerName.BackColor = locked;
                    txtContactNumber.BackColor = locked;
                    txtEmail.BackColor = locked;
                    txtAddress.BackColor = locked;
                }
            }
        }

        private void cmbSelectACUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelectACUnit.SelectedIndex >= 0 && cmbSelectACUnit.SelectedIndex < dtACUnits.Rows.Count)
            {
                DataRow row = dtACUnits.Rows[cmbSelectACUnit.SelectedIndex];
                selectedItemId = Convert.ToInt32(row["ItemID"]);
                lblBrandDisplay.Text = row["Brand"].ToString() + " (" + row["UnitType"].ToString() + ")";
                lblHPDisplay.Text = row["Horsepower"].ToString() + " (" + row["InverterStatus"].ToString() + ")";
                lblSerialDisplay.Text = string.IsNullOrWhiteSpace(row["SerialNumber"].ToString()) ? "Auto-assigned" : row["SerialNumber"].ToString();

                unitPrice = row["CashPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(row["CashPrice"]);
                lblPriceDisplay.Text = "₱" + unitPrice.ToString("N2");

                ApplyAutoDownPayment();
                dgvSchedulePreview.DataSource = null;
                UpdateSummaryLabels(GetCurrentDownPayment());
            }
        }

        private void nudDownPayment_ValueChanged(object sender, EventArgs e)
        {
            UpdateSummaryLabels(nudDownPayment.Value);
        }

        private void nudDownPayment_TextChanged(object sender, EventArgs e)
        {
            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private void cmbTerms_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateInterestRateLabel();
            UpdateSummaryLabels(GetCurrentDownPayment());
        }

        private void UpdateInterestRateLabel()
        {
            lblInterestRate.Text = cmbTerms.SelectedItem is InstallmentPlanInfo plan
                ? $"Term interest: {plan.TotalInterestRate:0.##}%"
                : "Term interest: N/A";
        }

        private decimal GetCurrentDownPayment()
        {
            string raw = nudDownPayment.Text.Replace(",", "").Trim();
            if (string.IsNullOrEmpty(raw)) return 0m;
            return decimal.TryParse(raw, out decimal val) ? Math.Max(0m, val) : nudDownPayment.Value;
        }
        private decimal GetTotalPayable(decimal balance)
        {
            decimal ratePercent = cmbTerms.SelectedItem is InstallmentPlanInfo plan ? plan.TotalInterestRate : 0m;
            return balance + (balance * (ratePercent / 100m));
        }

        private void UpdateSummaryLabels(decimal downPayment)
        {
            decimal installationFee = GetSelectedServiceFeeAmount();
            decimal deliveryFee = GetSelectedDeliveryFee();
            string feeBreakdown = ServiceFeeSelectionDialog.FormatBreakdown(selectedServiceFees, selectedTubingFeet);
            decimal effectiveUnit = GetEffectiveUnitPrice();
            decimal balance = Math.Max(0m, effectiveUnit - downPayment);
            int months = GetSelectedMonths();
            decimal interestRate = cmbTerms.SelectedItem is InstallmentPlanInfo plan ? plan.TotalInterestRate : 0m;
            decimal totalPayable = GetTotalPayable(balance);
            decimal interestAmount = totalPayable - balance;
            decimal monthlyDue = months > 0 ? Math.Round(totalPayable / months, 2) : 0m;
            decimal finalPayment = months > 0 ? totalPayable - (monthlyDue * (months - 1)) : 0m;
            decimal contractTotal = downPayment + totalPayable;

            lblRemainingBalance.Text = "₱" + totalPayable.ToString("N2");
            lblMonthlyDue.Text = "₱" + monthlyDue.ToString("N2") + " / month";
            if (unitPrice <= 0m)
            {
                lblCalculationBreakdown.Text = "Select a unit to see its price, fees, interest, and payment breakdown.";
                return;
            }

            lblCalculationBreakdown.Text =
                $"Unit price: ₱{unitPrice:N2}\r\n" +
                $"Installation / add-on fees: + ₱{installationFee:N2}\r\n" +
                (string.IsNullOrWhiteSpace(feeBreakdown) ? "  None selected\r\n" : feeBreakdown + "\r\n") +
                $"Delivery fee: + ₱{deliveryFee:N2}\r\n" +
                $"Sale price: ₱{effectiveUnit:N2}\r\n" +
                $"Down payment: - ₱{downPayment:N2}\r\n" +
                $"Financed principal: ₱{balance:N2}\r\n" +
                $"Term interest ({months} months at {interestRate:0.##}% total): ₱{balance:N2} × {interestRate:0.##}% = ₱{interestAmount:N2}\r\n" +
                $"Installment total: ₱{totalPayable:N2}\r\n" +
                $"Monthly payment: ₱{totalPayable:N2} ÷ {months} = ₱{monthlyDue:N2}\r\n" +
                $"Final scheduled payment (rounding adjustment): ₱{finalPayment:N2}\r\n" +
                $"Total contract including down payment: ₱{contractTotal:N2}";
        }

        private void GenerateSchedulePreview()
        {
            decimal downPayment = GetCurrentDownPayment();
            decimal effectiveUnit = GetEffectiveUnitPrice();
            decimal balance = Math.Max(0m, effectiveUnit - downPayment);
            int months = GetSelectedMonths();
            decimal totalPayable = GetTotalPayable(balance);
            decimal monthlyDue = months > 0 ? Math.Round(totalPayable / months, 2) : 0m;

            UpdateSummaryLabels(downPayment);

            DataTable dt = new DataTable();
            dt.Columns.Add("Month #", typeof(string));
            dt.Columns.Add("Due Date", typeof(string));
            dt.Columns.Add("Amount Due", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            DateTime startDate = dtpContractDate.Value;
            for (int i = 1; i <= months; i++)
            {
                DateTime dueDate = startDate.AddMonths(i);

                // Last month absorbs rounding so the preview adds up to totalPayable
                decimal amountDue = i == months
                    ? totalPayable - (monthlyDue * (months - 1))
                    : monthlyDue;

                dt.Rows.Add("Month " + i, dueDate.ToString("MMM dd, yyyy"), "₱" + amountDue.ToString("N2"), "Scheduled");
            }

            dgvSchedulePreview.DataSource = dt;
        }

        private int GetSelectedMonths()
        {
            if (cmbTerms.SelectedItem is InstallmentPlanInfo plan && plan.Months > 0)
                return plan.Months;

            if (cmbTerms.SelectedItem == null) return 6;
            string selected = cmbTerms.SelectedItem.ToString();
            string digits = "";
            foreach (char c in selected)
            {
                if (char.IsDigit(c)) digits += c;
                else if (digits.Length > 0) break;
            }

            return int.TryParse(digits, out int m) && m > 0 ? m : 6;
        }

        private void btnPreviewSchedule_Click(object sender, EventArgs e)
        {
            if (selectedItemId <= 0)
            {
                MessageBox.Show("Please select an AC unit first.", "Select AC Unit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GenerateSchedulePreview();
        }

        private void btnSaveContract_Click(object sender, EventArgs e)
        {
            //validate contact number format
            if (!Regex.IsMatch(txtContactNumber.Text.Trim(), @"^09[0-9]{9}$"))
            {
                MessageBox.Show("Contact number must be 11 digits, numbers only, and start with 09 (e.g. 09171234567).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNumber.Focus();
                return;
            }

            if (selectedItemId <= 0)
            {
                MessageBox.Show("Please select an AC unit from the inventory.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please specify the customer name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Please specify the contact number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNumber.Focus();
                return;
            }

            decimal downPayment = GetCurrentDownPayment();
            decimal extraFees = GetSelectedServiceFeeAmount() + GetSelectedDeliveryFee();
            string installationNotes = GetInstallationNotesWithFeeBreakdown();
            decimal effectiveUnit = GetEffectiveUnitPrice();
            decimal principalBalance = Math.Max(0m, effectiveUnit - downPayment);
            int months = GetSelectedMonths();
            decimal totalInterestRate = cmbTerms.SelectedItem is InstallmentPlanInfo selectedPlan ? selectedPlan.TotalInterestRate : 0m;
            decimal totalPayable = GetTotalPayable(principalBalance);
            decimal contractTotal = downPayment + totalPayable;
            decimal monthlyAmortization = months > 0 ? Math.Round(totalPayable / months, 2) : 0m;

            string serviceArea = cmbServiceArea.SelectedIndex > 0 && cmbServiceArea.SelectedItem is AreaOption ao ? ao.AreaLabel : null;
            string warrantyTerms = cmbWarranty.SelectedItem is WarrantyOption wo && !string.IsNullOrWhiteSpace(wo.Summary) ? wo.Summary : null;
            string validIdType = cmbIdType.Enabled && cmbIdType.SelectedIndex > 0 ? cmbIdType.SelectedItem.ToString() : null;
            string combinedValidId = CustomerIdPhotoHelper.BuildIdSummary(validIdType, idFrontBytes, idBackBytes);
            string custEmail = txtEmail.Text.Trim();

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            bool productFound = false;
                            bool isPriceApproved = false;
                            bool hasCashPrice = false;
                            bool isSellableCondition = false;
                            int availableStock = 0;
                            decimal currentCashPrice = 0m;
                            using (SqlCommand cmdPrice = new SqlCommand(@"SELECT inv.CashPrice, inv.IsSellingPriceApproved, inv.ConditionStatus,
                                                                                inv.StockQty - reservations.ReservedQty AS AvailableStock
                                                                         FROM Inventory inv WITH (UPDLOCK, HOLDLOCK)
                                                                         CROSS APPLY
                                                                         (
                                                                             SELECT COUNT(*) AS ReservedQty
                                                                             FROM SalesContracts sc
                                                                             WHERE sc.ItemID = inv.ItemID
                                                                               AND sc.InstallationStatus = 'Pending Installation'
                                                                         ) reservations
                                                                         WHERE inv.ItemID = @ItemID", conn, trans))
                            {
                                cmdPrice.Parameters.AddWithValue("@ItemID", selectedItemId);
                                using (SqlDataReader priceReader = cmdPrice.ExecuteReader())
                                {
                                    if (priceReader.Read())
                                    {
                                        productFound = true;
                                        availableStock = Convert.ToInt32(priceReader["AvailableStock"]);
                                        isPriceApproved = Convert.ToBoolean(priceReader["IsSellingPriceApproved"]);
                                        string conditionStatus = priceReader["ConditionStatus"]?.ToString();
                                        isSellableCondition = conditionStatus == "New" || conditionStatus == "Used - Inspected" || conditionStatus == "Refurbished" || conditionStatus == "Repossessed / Second-Hand" || conditionStatus == "Repossessed / Refurbished";
                                        hasCashPrice = priceReader["CashPrice"] != DBNull.Value;
                                        if (hasCashPrice)
                                            currentCashPrice = Convert.ToDecimal(priceReader["CashPrice"]);
                                    }
                                }
                            }

                            if (!productFound || availableStock <= 0)
                            {
                                trans.Rollback();
                                MessageBox.Show("This product has no unreserved stock available. Another sale may have reserved the remaining unit(s).", "Stock Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (!isPriceApproved || !isSellableCondition || !hasCashPrice || currentCashPrice <= 0m)
                            {
                                trans.Rollback();
                                MessageBox.Show("This product is pending administrator Selling Price approval and cannot be sold.", "Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (currentCashPrice != unitPrice)
                            {
                                unitPrice = currentCashPrice;
                                lblPriceDisplay.Text = "₱" + unitPrice.ToString("N2");
                                dgvSchedulePreview.DataSource = null;
                                UpdateSummaryLabels(GetCurrentDownPayment());
                                trans.Rollback();
                                MessageBox.Show("The Selling Price changed while this sale was being prepared. Review the updated totals and save again.", "Price Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            // 1. Ensure Customer exists
                            int customerId = selectedCustomerId;
                            if (customerId <= 0)
                            {
                                string insertCust = @"INSERT INTO Customers (FullName, ContactNumber, Email, InstallationAddress, ValidIDType, ValidIDInfo, ValidIDFront, ValidIDBack, ServiceArea, DateRegistered, CustomerStatus)
                                                     OUTPUT INSERTED.CustomerID
                                                     VALUES (@FullName, @ContactNumber, @Email, @InstallationAddress, @ValidIDType, @ValidIDInfo, @ValidIDFront, @ValidIDBack, @ServiceArea, GETDATE(), 'Active')";

                                using (SqlCommand cmdCust = new SqlCommand(insertCust, conn, trans))
                                {
                                    cmdCust.Parameters.AddWithValue("@FullName", txtCustomerName.Text.Trim());
                                    cmdCust.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                                    cmdCust.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(custEmail) ? (object)DBNull.Value : custEmail);
                                    cmdCust.Parameters.AddWithValue("@InstallationAddress", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                                    cmdCust.Parameters.AddWithValue("@ValidIDType", string.IsNullOrWhiteSpace(validIdType) ? (object)DBNull.Value : validIdType);
                                    cmdCust.Parameters.AddWithValue("@ValidIDInfo", string.IsNullOrWhiteSpace(combinedValidId) ? (object)DBNull.Value : combinedValidId);
                                    cmdCust.Parameters.Add("@ValidIDFront", SqlDbType.VarBinary, -1).Value = (object)idFrontBytes ?? DBNull.Value;
                                    cmdCust.Parameters.Add("@ValidIDBack", SqlDbType.VarBinary, -1).Value = (object)idBackBytes ?? DBNull.Value;
                                    cmdCust.Parameters.AddWithValue("@ServiceArea", string.IsNullOrWhiteSpace(serviceArea) ? (object)DBNull.Value : serviceArea);
                                    customerId = (int)cmdCust.ExecuteScalar();
                                }
                            }

                            // 2. Insert Sales Contract (Note: Stock is NOT deducted yet per SAP SD; deducts upon installation!)
                            string assignedTech = (cmbTechnician.SelectedIndex > 0 && cmbTechnician.SelectedItem != null)
                                ? cmbTechnician.SelectedItem.ToString()
                                : null;

                            string insertContract = @"INSERT INTO SalesContracts
                                                     (CustomerID, ItemID, ContractDate, TotalAmount, DownPayment, RemainingBalance, TermsMonths, MonthlyAmortization, FinancedPrincipal, OriginalInterestRate, ContractStatus, InstallationNotes, AssignedTechnician, WarrantyTerms, ServiceFeeAmount, ServiceArea, CreatedAt, InstallationStatus)
                                                     OUTPUT INSERTED.ContractID
                                                     VALUES
                                                     (@CustomerID, @ItemID, @ContractDate, @TotalAmount, @DownPayment, @RemainingBalance, @TermsMonths, @MonthlyAmortization, @FinancedPrincipal, @OriginalInterestRate, 'Active', @InstallationNotes, @AssignedTechnician, @WarrantyTerms, @ServiceFeeAmount, @ServiceArea, GETDATE(), 'Pending Installation')";

                            int contractId = 0;
                            using (SqlCommand cmdContract = new SqlCommand(insertContract, conn, trans))
                            {
                                cmdContract.Parameters.AddWithValue("@CustomerID", customerId);
                                cmdContract.Parameters.AddWithValue("@ItemID", selectedItemId);
                                cmdContract.Parameters.AddWithValue("@ContractDate", dtpContractDate.Value.Date);
                                cmdContract.Parameters.AddWithValue("@TotalAmount", contractTotal);
                                cmdContract.Parameters.AddWithValue("@DownPayment", downPayment);
                                cmdContract.Parameters.AddWithValue("@RemainingBalance", totalPayable);
                                cmdContract.Parameters.AddWithValue("@TermsMonths", months);
                                cmdContract.Parameters.AddWithValue("@MonthlyAmortization", monthlyAmortization);
                                cmdContract.Parameters.AddWithValue("@FinancedPrincipal", principalBalance);
                                cmdContract.Parameters.AddWithValue("@OriginalInterestRate", totalInterestRate);
                                cmdContract.Parameters.AddWithValue("@InstallationNotes", string.IsNullOrWhiteSpace(installationNotes) ? (object)DBNull.Value : installationNotes);
                                cmdContract.Parameters.AddWithValue("@AssignedTechnician", string.IsNullOrWhiteSpace(assignedTech) ? (object)DBNull.Value : assignedTech);
                                cmdContract.Parameters.AddWithValue("@WarrantyTerms", string.IsNullOrWhiteSpace(warrantyTerms) ? (object)DBNull.Value : warrantyTerms);
                                cmdContract.Parameters.AddWithValue("@ServiceFeeAmount", extraFees);
                                cmdContract.Parameters.AddWithValue("@ServiceArea", string.IsNullOrWhiteSpace(serviceArea) ? (object)DBNull.Value : serviceArea);

                                contractId = (int)cmdContract.ExecuteScalar();
                            }

                            // 3. Generate Installment Schedule rows
                            DateTime startDate = dtpContractDate.Value.Date;
                            for (int i = 1; i <= months; i++)
                            {
                                DateTime dueDate = startDate.AddMonths(i);
                                // Keep the schedule total equal to the exact totalPayable.
                                // The final month absorbs any currency rounding difference.
                                decimal amountDue = i == months
                                    ? totalPayable - (monthlyAmortization * (months - 1))
                                    : monthlyAmortization;
                                string insertSched = @"INSERT INTO InstallmentSchedule (ContractID, MonthNumber, DueDate, AmountDue, AmountPaid, Status)
                                                      VALUES (@ContractID, @MonthNumber, @DueDate, @AmountDue, 0.00, 'UNPAID')";

                                using (SqlCommand cmdSched = new SqlCommand(insertSched, conn, trans))
                                {
                                    cmdSched.Parameters.AddWithValue("@ContractID", contractId);
                                    cmdSched.Parameters.AddWithValue("@MonthNumber", i);
                                    cmdSched.Parameters.AddWithValue("@DueDate", dueDate);
                                    cmdSched.Parameters.AddWithValue("@AmountDue", amountDue);
                                    cmdSched.ExecuteNonQuery();
                                }
                            }

                            // 4. Record down payment transaction if > 0
                            if (downPayment > 0)
                            {
                                string insertDownPayment = @"INSERT INTO PaymentTransactions (ContractID, ScheduleID, PaymentDate, Amount, PaymentType, PaymentMethod, ReferenceReceipt, ReceivedBy)
                                                            VALUES (@ContractID, NULL, GETDATE(), @Amount, 'Down Payment', 'Cash', 'DOWN-PAYMENT', @ReceivedBy)";

                                using (SqlCommand cmdDown = new SqlCommand(insertDownPayment, conn, trans))
                                {
                                    cmdDown.Parameters.AddWithValue("@ContractID", contractId);
                                    cmdDown.Parameters.AddWithValue("@Amount", downPayment);
                                    cmdDown.Parameters.AddWithValue("@ReceivedBy", UserSession.FullName ?? "Staff");
                                    cmdDown.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();

                            MessageBox.Show(
                                string.Format("Installment Contract #{0} successfully created!\n\nCustomer: {1}\nContract Total: ₱{2:N2}\nDown Payment: ₱{3:N2}\nRemaining Balance: ₱{4:N2}\n\nA Job Order has been queued in 'Job Orders & Installation'. Physical stock will deduct when the technician confirms installation.",
                                    contractId, txtCustomerName.Text.Trim(), contractTotal, downPayment, totalPayable),
                                "Contract Created", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh available stock
                            txtInstallationNotes.Clear();
                            nudDownPayment.Value = 0;
                            LoadInstallmentSettings(applyToCurrentUnit: false);
                            LoadCustomers();
                            LoadBrandFilter();
                            LoadAvailableACUnits();
                        }
                        catch (Exception exInner)
                        {
                            trans.Rollback();
                            throw exInner;
                        }
=======
                    if (options[i].IsInstallation)
                    {
                        feeList.SetItemChecked(i, true);
                        break;
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
                    }
                }
            }
            UpdateTotalLabel();
        }

        private void FeeList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked && feeList.Items[e.Index] is ServiceFeeOption selected && selected.IsInstallation)
            {
                for (int i = 0; i < feeList.Items.Count; i++)
                {
                    if (i != e.Index && feeList.Items[i] is ServiceFeeOption other && other.IsInstallation && feeList.GetItemChecked(i))
                        feeList.SetItemChecked(i, false);
                }
            }

            if (IsHandleCreated)
                BeginInvoke((MethodInvoker)UpdateTotalLabel);
        }

        private void UpdateTotalLabel()
        {
            var selected = new List<ServiceFeeOption>();
            for (int i = 0; i < feeList.Items.Count; i++)
            {
                if (feeList.GetItemChecked(i))
                    selected.Add((ServiceFeeOption)feeList.Items[i]);
            }
            totalLabel.Text = "Total: ₱" + CalculateTotal(selected, feetInput.Value).ToString("N2");
        }

<<<<<<< HEAD
        private void lblRemainingBalance_Click(object sender, EventArgs e)
        {

        }

    }

    internal sealed class ServiceFeeOption
    {
        public string Name { get; set; }
        public decimal UnitAmount { get; set; }
        public string UnitLabel { get; set; }

        public bool IsPerFoot => !string.IsNullOrWhiteSpace(UnitLabel) &&
            (UnitLabel.IndexOf("foot", StringComparison.OrdinalIgnoreCase) >= 0 ||
             UnitLabel.IndexOf("feet", StringComparison.OrdinalIgnoreCase) >= 0 ||
             UnitLabel.Trim().Equals("ft", StringComparison.OrdinalIgnoreCase) ||
             UnitLabel.IndexOf("per ft", StringComparison.OrdinalIgnoreCase) >= 0 ||
             UnitLabel.IndexOf("/ft", StringComparison.OrdinalIgnoreCase) >= 0);

        public bool IsInstallation => !string.IsNullOrWhiteSpace(Name) &&
            Name.IndexOf("installation", StringComparison.OrdinalIgnoreCase) >= 0;

        public decimal CalculateAmount(decimal feet)
        {
            return UnitAmount * (IsPerFoot ? feet : 1m);
        }

        public override string ToString()
        {
            return UnitAmount > 0m
                ? Name + " (+₱" + UnitAmount.ToString("N2") + " " + (UnitLabel ?? "per job") + ")"
                : Name;
        }
    }

    internal sealed class ServiceFeeSelectionDialog : Form
    {
        private readonly CheckedListBox feeList = new CheckedListBox();
        private readonly NumericUpDown feetInput = new NumericUpDown();
        private readonly Label feetLabel = new Label();
        private readonly Label totalLabel = new Label();
        private readonly List<ServiceFeeOption> options;

        public List<ServiceFeeOption> SelectedFees { get; private set; }
        public decimal TubingFeet { get; private set; }

        public ServiceFeeSelectionDialog(List<ServiceFeeOption> availableFees, List<ServiceFeeOption> currentFees, decimal currentFeet)
        {
            options = availableFees ?? new List<ServiceFeeOption>();
            SelectedFees = new List<ServiceFeeOption>();

            Text = "Installation and Add-on Fees";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ClientSize = new Size(540, 430);

            Label instructions = new Label
            {
                Text = "Choose one installation option and any applicable add-ons. Fees are added together.",
                Location = new Point(15, 15),
                Size = new Size(510, 34)
            };
            feeList.Location = new Point(15, 55);
            feeList.Size = new Size(510, 285);
            feeList.CheckOnClick = true;
            feeList.IntegralHeight = false;
            feeList.ItemCheck += FeeList_ItemCheck;
            foreach (ServiceFeeOption fee in options)
                feeList.Items.Add(fee);

            bool hasPerFootFee = false;
            foreach (ServiceFeeOption fee in options)
                hasPerFootFee |= fee.IsPerFoot;
            feetLabel.Text = "Tubing length (feet):";
            feetLabel.Location = new Point(15, 355);
            feetLabel.Size = new Size(140, 24);
            feetLabel.Visible = hasPerFootFee;
            feetInput.Location = new Point(155, 352);
            feetInput.Size = new Size(100, 24);
            feetInput.Minimum = 0;
            feetInput.Maximum = 10000;
            feetInput.DecimalPlaces = 2;
            feetInput.Increment = 1m;
            feetInput.ThousandsSeparator = true;
            feetInput.Value = Math.Min(feetInput.Maximum, Math.Max(feetInput.Minimum, currentFeet));
            feetInput.Visible = hasPerFootFee;
            feetInput.ValueChanged += (sender, e) => UpdateTotalLabel();

            totalLabel.Text = "Total: ₱0.00";
            totalLabel.Location = new Point(15, 387);
            totalLabel.AutoSize = true;
            Button accept = new Button { Text = "Apply Fees", Location = new Point(335, 382), Size = new Size(95, 30) };
            Button cancel = new Button { Text = "Cancel", Location = new Point(435, 382), Size = new Size(90, 30), DialogResult = DialogResult.Cancel };
            accept.Click += Accept_Click;
            Controls.AddRange(new Control[] { instructions, feeList, feetLabel, feetInput, totalLabel, accept, cancel });
            AcceptButton = accept;
            CancelButton = cancel;

            bool hasCurrentSelection = currentFees != null && currentFees.Count > 0;
            if (hasCurrentSelection)
            {
                for (int i = 0; i < options.Count; i++)
                {
                    foreach (ServiceFeeOption current in currentFees)
                    {
                        if (string.Equals(options[i].Name, current.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            feeList.SetItemChecked(i, true);
                            break;
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < options.Count; i++)
                {
                    if (options[i].IsInstallation)
                    {
                        feeList.SetItemChecked(i, true);
                        break;
                    }
                }
            }
            UpdateTotalLabel();
        }

        private void FeeList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked && feeList.Items[e.Index] is ServiceFeeOption selected && selected.IsInstallation)
            {
                for (int i = 0; i < feeList.Items.Count; i++)
                {
                    if (i != e.Index && feeList.Items[i] is ServiceFeeOption other && other.IsInstallation && feeList.GetItemChecked(i))
                        feeList.SetItemChecked(i, false);
                }
            }

            if (IsHandleCreated)
                BeginInvoke((MethodInvoker)UpdateTotalLabel);
        }

        private void UpdateTotalLabel()
        {
            var selected = new List<ServiceFeeOption>();
            for (int i = 0; i < feeList.Items.Count; i++)
            {
                if (feeList.GetItemChecked(i))
                    selected.Add((ServiceFeeOption)feeList.Items[i]);
            }
            totalLabel.Text = "Total: ₱" + CalculateTotal(selected, feetInput.Value).ToString("N2");
        }

        private void Accept_Click(object sender, EventArgs e)
        {
            var selected = new List<ServiceFeeOption>();
            bool hasPerFoot = false;
            for (int i = 0; i < feeList.Items.Count; i++)
            {
                if (!feeList.GetItemChecked(i)) continue;
                var fee = (ServiceFeeOption)feeList.Items[i];
                selected.Add(fee);
                hasPerFoot |= fee.IsPerFoot;
            }

            if (hasPerFoot && feetInput.Value <= 0m)
            {
                MessageBox.Show(this, "Enter the measured tubing length in feet before applying a per-foot fee.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                feetInput.Focus();
                return;
            }

            SelectedFees = selected;
            TubingFeet = feetInput.Value;
            DialogResult = DialogResult.OK;
            Close();
        }

        public static decimal CalculateTotal(List<ServiceFeeOption> fees, decimal feet)
        {
            decimal total = 0m;
            if (fees == null) return total;
            foreach (ServiceFeeOption fee in fees)
                total += fee.CalculateAmount(feet);
            return total;
        }

        public static string FormatBreakdown(List<ServiceFeeOption> fees, decimal feet)
        {
            var lines = new List<string>();
            if (fees != null)
            {
                foreach (ServiceFeeOption fee in fees)
                {
                    string amount = fee.IsPerFoot
                        ? feet.ToString("0.##") + " ft × ₱" + fee.UnitAmount.ToString("N2") + "/ft = ₱" + fee.CalculateAmount(feet).ToString("N2")
                        : "₱" + fee.UnitAmount.ToString("N2");
                    lines.Add("  " + fee.Name + ": " + amount);
                }
            }
            return string.Join("\r\n", lines.ToArray());
        }

        public static string ComposeInstallationNotes(string existingNotes, List<ServiceFeeOption> fees, decimal feet)
        {
            string notes = existingNotes == null ? "" : existingNotes.Trim();
            string breakdown = FormatBreakdown(fees, feet);
            if (string.IsNullOrWhiteSpace(breakdown)) return notes;
            string feeNotes = "Installation / add-on fees:\r\n" + breakdown;
            return string.IsNullOrWhiteSpace(notes) ? feeNotes : notes + "\r\n\r\n" + feeNotes;
        }
    }
}
=======
        private void Accept_Click(object sender, EventArgs e)
        {
            var selected = new List<ServiceFeeOption>();
            bool hasPerFoot = false;
            for (int i = 0; i < feeList.Items.Count; i++)
            {
                if (!feeList.GetItemChecked(i)) continue;
                var fee = (ServiceFeeOption)feeList.Items[i];
                selected.Add(fee);
                hasPerFoot |= fee.IsPerFoot;
            }

            if (hasPerFoot && feetInput.Value <= 0m)
            {
                MessageBox.Show(this, "Enter the measured tubing length in feet before applying a per-foot fee.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                feetInput.Focus();
                return;
            }

            SelectedFees = selected;
            TubingFeet = feetInput.Value;
            DialogResult = DialogResult.OK;
            Close();
        }

        public static decimal CalculateTotal(List<ServiceFeeOption> fees, decimal feet)
        {
            decimal total = 0m;
            if (fees == null) return total;
            foreach (ServiceFeeOption fee in fees)
                total += fee.CalculateAmount(feet);
            return total;
        }

        public static string FormatBreakdown(List<ServiceFeeOption> fees, decimal feet)
        {
            var lines = new List<string>();
            if (fees != null)
            {
                foreach (ServiceFeeOption fee in fees)
                {
                    string amount = fee.IsPerFoot
                        ? feet.ToString("0.##") + " ft × ₱" + fee.UnitAmount.ToString("N2") + "/ft = ₱" + fee.CalculateAmount(feet).ToString("N2")
                        : "₱" + fee.UnitAmount.ToString("N2");
                    lines.Add("  " + fee.Name + ": " + amount);
                }
            }
            return string.Join("\r\n", lines.ToArray());
        }

        public static string ComposeInstallationNotes(string existingNotes, List<ServiceFeeOption> fees, decimal feet)
        {
            string notes = existingNotes == null ? "" : existingNotes.Trim();
            string breakdown = FormatBreakdown(fees, feet);
            if (string.IsNullOrWhiteSpace(breakdown)) return notes;
            string feeNotes = "Installation / add-on fees:\r\n" + breakdown;
            return string.IsNullOrWhiteSpace(notes) ? feeNotes : notes + "\r\n\r\n" + feeNotes;
        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
