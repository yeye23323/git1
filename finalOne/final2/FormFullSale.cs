<<<<<<< HEAD
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace test1
{
    public partial class FormFullSale : Form
    {
        private DataTable dtCustomers = new DataTable();
        private DataTable dtACUnits = new DataTable();
        private int selectedCustomerId = 0;
        private byte[] idFrontBytes = null;
        private byte[] idBackBytes = null;
        private int selectedItemId = 0;
        private decimal unitPrice = 0m;
        private readonly List<ServiceFeeOption> availableServiceFees = new List<ServiceFeeOption>();
        private List<ServiceFeeOption> selectedServiceFees = new List<ServiceFeeOption>();
        private decimal selectedTubingFeet;

        public FormFullSale()
        {
            InitializeComponent();
        }

        private void FormFullSale_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            dtpContractDate.Value = DateTime.Now;
            LoadValidIDTypes();
            LoadServiceAreas();
            LoadServiceFees();
            LoadWarrantyTemplates();
            LoadCustomers();
            LoadBrandFilter();
            LoadAvailableACUnits();
            LoadPaymentMethods();
            LoadTechnicians();
            cmbPaymentMethod_SelectedIndexChanged(null, null);
            UpdateTotalDueLabel();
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

        private decimal GetSelectedExtraFees()
        {
            decimal areaFee = cmbServiceArea.SelectedItem is AreaOption a ? a.DeliveryFee : 0m;
            return GetSelectedServiceFeeAmount() + areaFee;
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
            UpdateTotalDueLabel();
        }

        private string GetInstallationNotesWithFeeBreakdown()
        {
            return ServiceFeeSelectionDialog.ComposeInstallationNotes(txtInstallationNotes.Text, selectedServiceFees, selectedTubingFeet);
        }

        private decimal GetTotalDue()
        {
            return unitPrice <= 0m ? 0m : unitPrice + GetSelectedExtraFees();
        }

        private void UpdateTotalDueLabel()
        {
            decimal installationFee = GetSelectedServiceFeeAmount();
            decimal deliveryFee = cmbServiceArea.SelectedItem is AreaOption area ? area.DeliveryFee : 0m;
            string feeBreakdown = ServiceFeeSelectionDialog.FormatBreakdown(selectedServiceFees, selectedTubingFeet);
            decimal totalDue = GetTotalDue();

            lblTotalDueDisplay.Text = "₱" + totalDue.ToString("N2");
            if (unitPrice <= 0m)
            {
                lblCalculationBreakdown.Text = "Select a unit to see its price, fees, and cash payment total.";
                return;
            }

            lblCalculationBreakdown.Text =
                $"Unit selling price: ₱{unitPrice:N2}\r\n" +
                $"Installation / add-on fees: + ₱{installationFee:N2}\r\n" +
                (string.IsNullOrWhiteSpace(feeBreakdown) ? "  None selected\r\n" : feeBreakdown + "\r\n") +
                $"Delivery / service area fee: + ₱{deliveryFee:N2}\r\n" +
                $"Total cash payment: ₱{totalDue:N2}\r\n\r\n" +
                "No installment interest applies to a full-payment sale.";
        }

        private void cmbServiceArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTotalDueLabel();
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
                                                   inv.ConditionStatus, inv.SerialNumber, ISNULL(inv.CashPrice, 0) AS SalePrice, inv.StockQty,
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

                        cmbSelectACUnit.SelectedIndex = -1;
                        lblBrandDisplay.Text = "-";
                        lblHPDisplay.Text = "-";
                        lblSerialDisplay.Text = "-";
                        lblPriceDisplay.Text = "₱0.00";
                        lblTotalDueDisplay.Text = "₱0.00";
                        selectedItemId = 0;
                        unitPrice = 0m;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading AC stock: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPaymentMethods()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    cmbPaymentMethod.Items.Clear();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT MethodName FROM PaymentMethods WHERE IsActive = 1 ORDER BY MethodID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                            cmbPaymentMethod.Items.Add(row["MethodName"].ToString());
                    }
                    else
                    {
                        cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Check" });
                    }

                    int idx = cmbPaymentMethod.Items.IndexOf("Cash");
                    cmbPaymentMethod.SelectedIndex = idx >= 0 ? idx : 0;
                }
            }
            catch
            {
                if (cmbPaymentMethod.Items.Count == 0)
                    cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Check" });
                if (cmbPaymentMethod.SelectedIndex < 0) cmbPaymentMethod.SelectedIndex = 0;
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

                unitPrice = Convert.ToDecimal(row["SalePrice"]);
                lblPriceDisplay.Text = "₱" + unitPrice.ToString("N2");
                UpdateTotalDueLabel();
            }
        }

        private void cmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCash = cmbPaymentMethod.SelectedItem?.ToString()?.Equals("Cash", StringComparison.OrdinalIgnoreCase) ?? true;
            txtReceiptRef.Enabled = !isCash;
            txtReceiptRef.BackColor = isCash
                ? System.Drawing.Color.FromArgb(235, 235, 235)
                : System.Drawing.SystemColors.Window;
            txtReceiptRef.Text = isCash ? "(Auto-generated)" : "";
            lblReceipt.Text = isCash ? "Receipt / Ref #:" : "Receipt / Ref # *:";
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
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

            string paymentMethod = cmbPaymentMethod.SelectedItem != null ? cmbPaymentMethod.SelectedItem.ToString() : "Cash";
            bool isCash = paymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase);
            string receiptRef = isCash
                ? "CASH-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                : (string.IsNullOrWhiteSpace(txtReceiptRef.Text) ? "REF-" + DateTime.Now.ToString("yyyyMMddHHmmss") : txtReceiptRef.Text.Trim());

            decimal extraFees = GetSelectedExtraFees();
            decimal totalDue = GetTotalDue();
            string installationNotes = GetInstallationNotesWithFeeBreakdown();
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
                                UpdateTotalDueLabel();
                                trans.Rollback();
                                MessageBox.Show("The Selling Price changed while this sale was being prepared. Review the updated total and save again.", "Price Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                            // 2. Insert Completed Sales Contract (Fully Paid, queued for installation)
                            string assignedTech = (cmbTechnician.SelectedIndex > 0 && cmbTechnician.SelectedItem != null)
                                ? cmbTechnician.SelectedItem.ToString()
                                : null;

                            string insertContract = @"INSERT INTO SalesContracts
                                                     (CustomerID, ItemID, ContractDate, TotalAmount, DownPayment, RemainingBalance, TermsMonths, MonthlyAmortization, ContractStatus, InstallationNotes, AssignedTechnician, WarrantyTerms, ServiceFeeAmount, ServiceArea, CreatedAt, InstallationStatus)
                                                     OUTPUT INSERTED.ContractID
                                                     VALUES
                                                     (@CustomerID, @ItemID, @ContractDate, @TotalAmount, @TotalAmount, 0.00, 0, 0.00, 'Completed', @InstallationNotes, @AssignedTechnician, @WarrantyTerms, @ServiceFeeAmount, @ServiceArea, GETDATE(), 'Pending Installation')";

                            int contractId = 0;
                            using (SqlCommand cmdContract = new SqlCommand(insertContract, conn, trans))
                            {
                                cmdContract.Parameters.AddWithValue("@CustomerID", customerId);
                                cmdContract.Parameters.AddWithValue("@ItemID", selectedItemId);
                                cmdContract.Parameters.AddWithValue("@ContractDate", dtpContractDate.Value.Date);
                                cmdContract.Parameters.AddWithValue("@TotalAmount", totalDue);
                                cmdContract.Parameters.AddWithValue("@InstallationNotes", string.IsNullOrWhiteSpace(installationNotes) ? (object)DBNull.Value : installationNotes);
                                cmdContract.Parameters.AddWithValue("@AssignedTechnician", string.IsNullOrWhiteSpace(assignedTech) ? (object)DBNull.Value : assignedTech);
                                cmdContract.Parameters.AddWithValue("@WarrantyTerms", string.IsNullOrWhiteSpace(warrantyTerms) ? (object)DBNull.Value : warrantyTerms);
                                cmdContract.Parameters.AddWithValue("@ServiceFeeAmount", extraFees);
                                cmdContract.Parameters.AddWithValue("@ServiceArea", string.IsNullOrWhiteSpace(serviceArea) ? (object)DBNull.Value : serviceArea);
                                contractId = (int)cmdContract.ExecuteScalar();
                            }

                            // 3. Record Full Payment straight into PaymentTransactions (goes directly to Transaction Log)
                            string insertPay = @"INSERT INTO PaymentTransactions (ContractID, ScheduleID, PaymentDate, Amount, PaymentType, PaymentMethod, ReferenceReceipt, ReceivedBy)
                                                 VALUES (@ContractID, NULL, GETDATE(), @Amount, 'Full Payment', @PaymentMethod, @ReferenceReceipt, @ReceivedBy)";

                            using (SqlCommand cmdPay = new SqlCommand(insertPay, conn, trans))
                            {
                                cmdPay.Parameters.AddWithValue("@ContractID", contractId);
                                cmdPay.Parameters.AddWithValue("@Amount", totalDue);
                                cmdPay.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                                cmdPay.Parameters.AddWithValue("@ReferenceReceipt", receiptRef);
                                cmdPay.Parameters.AddWithValue("@ReceivedBy", UserSession.FullName ?? "Staff");
                                cmdPay.ExecuteNonQuery();
                            }

                            trans.Commit();

                            MessageBox.Show(
                                string.Format("Full Payment Sale #{0} completed!\n\nCustomer: {1}\nTotal Paid: ₱{2:N2}\nMethod: {3}\nRef #: {4}\n\nRecorded in Transaction Log and queued in 'Installations & Stock Issue'.",
                                    contractId, txtCustomerName.Text.Trim(), totalDue, paymentMethod, receiptRef),
                                "Full Payment Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            txtInstallationNotes.Clear();
                            LoadCustomers();
                            LoadBrandFilter();
                            LoadAvailableACUnits();
                            cmbPaymentMethod_SelectedIndexChanged(null, null);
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
                MessageBox.Show("Failed to complete sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
=======
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace test1
{
    public partial class FormFullSale : Form
    {
        private DataTable dtCustomers = new DataTable();
        private DataTable dtACUnits = new DataTable();
        private int selectedCustomerId = 0;
        private byte[] idFrontBytes = null;
        private byte[] idBackBytes = null;
        private int selectedItemId = 0;
        private decimal unitPrice = 0m;
        private readonly List<ServiceFeeOption> availableServiceFees = new List<ServiceFeeOption>();
        private List<ServiceFeeOption> selectedServiceFees = new List<ServiceFeeOption>();
        private decimal selectedTubingFeet;

        public FormFullSale()
        {
            InitializeComponent();
        }

        private void FormFullSale_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            dtpContractDate.Value = DateTime.Now;
            LoadValidIDTypes();
            LoadServiceAreas();
            LoadServiceFees();
            LoadWarrantyTemplates();
            LoadCustomers();
            LoadBrandFilter();
            LoadAvailableACUnits();
            LoadPaymentMethods();
            LoadTechnicians();
            cmbPaymentMethod_SelectedIndexChanged(null, null);
            UpdateTotalDueLabel();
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

        private decimal GetSelectedExtraFees()
        {
            decimal areaFee = cmbServiceArea.SelectedItem is AreaOption a ? a.DeliveryFee : 0m;
            return GetSelectedServiceFeeAmount() + areaFee;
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
            UpdateTotalDueLabel();
        }

        private string GetInstallationNotesWithFeeBreakdown()
        {
            return ServiceFeeSelectionDialog.ComposeInstallationNotes(txtInstallationNotes.Text, selectedServiceFees, selectedTubingFeet);
        }

        private decimal GetTotalDue()
        {
            return unitPrice <= 0m ? 0m : unitPrice + GetSelectedExtraFees();
        }

        private void UpdateTotalDueLabel()
        {
            decimal installationFee = GetSelectedServiceFeeAmount();
            decimal deliveryFee = cmbServiceArea.SelectedItem is AreaOption area ? area.DeliveryFee : 0m;
            string feeBreakdown = ServiceFeeSelectionDialog.FormatBreakdown(selectedServiceFees, selectedTubingFeet);
            decimal totalDue = GetTotalDue();

            lblTotalDueDisplay.Text = "₱" + totalDue.ToString("N2");
            if (unitPrice <= 0m)
            {
                lblCalculationBreakdown.Text = "Select a unit to see its price, fees, and cash payment total.";
                return;
            }

            lblCalculationBreakdown.Text =
                $"Unit selling price: ₱{unitPrice:N2}\r\n" +
                $"Installation / add-on fees: + ₱{installationFee:N2}\r\n" +
                (string.IsNullOrWhiteSpace(feeBreakdown) ? "  None selected\r\n" : feeBreakdown + "\r\n") +
                $"Delivery / service area fee: + ₱{deliveryFee:N2}\r\n" +
                $"Total cash payment: ₱{totalDue:N2}\r\n\r\n" +
                "No installment interest applies to a full-payment sale.";
        }

        private void cmbServiceArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTotalDueLabel();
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
                                                   inv.ConditionStatus, inv.SerialNumber, ISNULL(inv.CashPrice, 0) AS SalePrice, inv.StockQty,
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

                        cmbSelectACUnit.SelectedIndex = -1;
                        lblBrandDisplay.Text = "-";
                        lblHPDisplay.Text = "-";
                        lblSerialDisplay.Text = "-";
                        lblPriceDisplay.Text = "₱0.00";
                        lblTotalDueDisplay.Text = "₱0.00";
                        selectedItemId = 0;
                        unitPrice = 0m;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading AC stock: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPaymentMethods()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    cmbPaymentMethod.Items.Clear();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT MethodName FROM PaymentMethods WHERE IsActive = 1 ORDER BY MethodID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                            cmbPaymentMethod.Items.Add(row["MethodName"].ToString());
                    }
                    else
                    {
                        cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Check" });
                    }

                    int idx = cmbPaymentMethod.Items.IndexOf("Cash");
                    cmbPaymentMethod.SelectedIndex = idx >= 0 ? idx : 0;
                }
            }
            catch
            {
                if (cmbPaymentMethod.Items.Count == 0)
                    cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Check" });
                if (cmbPaymentMethod.SelectedIndex < 0) cmbPaymentMethod.SelectedIndex = 0;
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

                unitPrice = Convert.ToDecimal(row["SalePrice"]);
                lblPriceDisplay.Text = "₱" + unitPrice.ToString("N2");
                UpdateTotalDueLabel();
            }
        }

        private void cmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCash = cmbPaymentMethod.SelectedItem?.ToString()?.Equals("Cash", StringComparison.OrdinalIgnoreCase) ?? true;
            txtReceiptRef.Enabled = !isCash;
            txtReceiptRef.BackColor = isCash
                ? System.Drawing.Color.FromArgb(235, 235, 235)
                : System.Drawing.SystemColors.Window;
            txtReceiptRef.Text = isCash ? "(Auto-generated)" : "";
            lblReceipt.Text = isCash ? "Receipt / Ref #:" : "Receipt / Ref # *:";
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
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

            string paymentMethod = cmbPaymentMethod.SelectedItem != null ? cmbPaymentMethod.SelectedItem.ToString() : "Cash";
            bool isCash = paymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase);
            string receiptRef = isCash
                ? "CASH-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                : (string.IsNullOrWhiteSpace(txtReceiptRef.Text) ? "REF-" + DateTime.Now.ToString("yyyyMMddHHmmss") : txtReceiptRef.Text.Trim());

            decimal extraFees = GetSelectedExtraFees();
            decimal totalDue = GetTotalDue();
            string installationNotes = GetInstallationNotesWithFeeBreakdown();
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
                                UpdateTotalDueLabel();
                                trans.Rollback();
                                MessageBox.Show("The Selling Price changed while this sale was being prepared. Review the updated total and save again.", "Price Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                            // 2. Insert Completed Sales Contract (Fully Paid, queued for installation)
                            string assignedTech = (cmbTechnician.SelectedIndex > 0 && cmbTechnician.SelectedItem != null)
                                ? cmbTechnician.SelectedItem.ToString()
                                : null;

                            string insertContract = @"INSERT INTO SalesContracts
                                                     (CustomerID, ItemID, ContractDate, TotalAmount, DownPayment, RemainingBalance, TermsMonths, MonthlyAmortization, ContractStatus, InstallationNotes, AssignedTechnician, WarrantyTerms, ServiceFeeAmount, ServiceArea, CreatedAt, InstallationStatus)
                                                     OUTPUT INSERTED.ContractID
                                                     VALUES
                                                     (@CustomerID, @ItemID, @ContractDate, @TotalAmount, @TotalAmount, 0.00, 0, 0.00, 'Completed', @InstallationNotes, @AssignedTechnician, @WarrantyTerms, @ServiceFeeAmount, @ServiceArea, GETDATE(), 'Pending Installation')";

                            int contractId = 0;
                            using (SqlCommand cmdContract = new SqlCommand(insertContract, conn, trans))
                            {
                                cmdContract.Parameters.AddWithValue("@CustomerID", customerId);
                                cmdContract.Parameters.AddWithValue("@ItemID", selectedItemId);
                                cmdContract.Parameters.AddWithValue("@ContractDate", dtpContractDate.Value.Date);
                                cmdContract.Parameters.AddWithValue("@TotalAmount", totalDue);
                                cmdContract.Parameters.AddWithValue("@InstallationNotes", string.IsNullOrWhiteSpace(installationNotes) ? (object)DBNull.Value : installationNotes);
                                cmdContract.Parameters.AddWithValue("@AssignedTechnician", string.IsNullOrWhiteSpace(assignedTech) ? (object)DBNull.Value : assignedTech);
                                cmdContract.Parameters.AddWithValue("@WarrantyTerms", string.IsNullOrWhiteSpace(warrantyTerms) ? (object)DBNull.Value : warrantyTerms);
                                cmdContract.Parameters.AddWithValue("@ServiceFeeAmount", extraFees);
                                cmdContract.Parameters.AddWithValue("@ServiceArea", string.IsNullOrWhiteSpace(serviceArea) ? (object)DBNull.Value : serviceArea);
                                contractId = (int)cmdContract.ExecuteScalar();
                            }

                            // 3. Record Full Payment straight into PaymentTransactions (goes directly to Transaction Log)
                            string insertPay = @"INSERT INTO PaymentTransactions (ContractID, ScheduleID, PaymentDate, Amount, PaymentType, PaymentMethod, ReferenceReceipt, ReceivedBy)
                                                 VALUES (@ContractID, NULL, GETDATE(), @Amount, 'Full Payment', @PaymentMethod, @ReferenceReceipt, @ReceivedBy)";

                            using (SqlCommand cmdPay = new SqlCommand(insertPay, conn, trans))
                            {
                                cmdPay.Parameters.AddWithValue("@ContractID", contractId);
                                cmdPay.Parameters.AddWithValue("@Amount", totalDue);
                                cmdPay.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                                cmdPay.Parameters.AddWithValue("@ReferenceReceipt", receiptRef);
                                cmdPay.Parameters.AddWithValue("@ReceivedBy", UserSession.FullName ?? "Staff");
                                cmdPay.ExecuteNonQuery();
                            }

                            trans.Commit();

                            MessageBox.Show(
                                string.Format("Full Payment Sale #{0} completed!\n\nCustomer: {1}\nTotal Paid: ₱{2:N2}\nMethod: {3}\nRef #: {4}\n\nRecorded in Transaction Log and queued in 'Installations & Stock Issue'.",
                                    contractId, txtCustomerName.Text.Trim(), totalDue, paymentMethod, receiptRef),
                                "Full Payment Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            txtInstallationNotes.Clear();
                            LoadCustomers();
                            LoadBrandFilter();
                            LoadAvailableACUnits();
                            cmbPaymentMethod_SelectedIndexChanged(null, null);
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
                MessageBox.Show("Failed to complete sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
