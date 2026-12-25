<<<<<<< HEAD
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormInventory : Form
    {
        private bool isLoadingFilters = false;
        private int selectedItemId = 0;
        private decimal selectedCostPrice = 0m;
        private decimal selectedCashPrice = 0m;
        private ComboBox cmbEditCondition;

        public FormInventory()
        {
            InitializeComponent();
        }

        private void FormInventory_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            UiStyleHelper.StyleAllDataGridViews(this);
            UiStyleHelper.ApplyCardBorder(pnlBottomEdit);
            isLoadingFilters = true;
            try
            {
                LoadMasterDataDropdowns();

                if (cmbBrandFilter.Items.Count > 0) cmbBrandFilter.SelectedIndex = 0; 
                if (cmbTypeFilter.Items.Count > 0) cmbTypeFilter.SelectedIndex = 0;
            }
            finally
            {
                isLoadingFilters = false;
            }

            colItemID.DataPropertyName = "ItemID";
            colBrand.DataPropertyName = "Brand";
            colModel.DataPropertyName = "Model";
            colUnitType.DataPropertyName = "UnitType";
            colHP.DataPropertyName = "Horsepower";
            colInverter.DataPropertyName = "InverterStatus";
            colSerial.DataPropertyName = "SerialNumber";
            colCashPrice.DataPropertyName = "CashPrice";
            colStockQty.DataPropertyName = "StockQty";
            colLowThreshold.DataPropertyName = "LowStockThreshold";
            dgvInventory.AutoGenerateColumns = false;
            if (!dgvInventory.Columns.Contains("colReservedQty"))
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "colReservedQty",
                    DataPropertyName = "ReservedQty",
                    HeaderText = "Reserved",
                    ReadOnly = true,
                    FillWeight = 55
                });
            }
            if (!dgvInventory.Columns.Contains("colAvailableQty"))
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "colAvailableQty",
                    DataPropertyName = "AvailableQty",
                    HeaderText = "Available",
                    ReadOnly = true,
                    FillWeight = 55
                });
            }
            if (!dgvInventory.Columns.Contains("colConditionStatus"))
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "colConditionStatus",
                    DataPropertyName = "ConditionStatus",
                    HeaderText = "Condition",
                    ReadOnly = true,
                    FillWeight = 80
                });
            }
            if (!dgvInventory.Columns.Contains("colSellingPriceStatus"))
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "colSellingPriceStatus",
                    DataPropertyName = "SellingPriceStatus",
                    HeaderText = "Price Status",
                    ReadOnly = true,
                    FillWeight = 75
                });
            }

            colCashPrice.DefaultCellStyle.Format = "₱#,##0.00";
            cmbEditCondition = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new System.Drawing.Point(590, 37),
                Size = new System.Drawing.Size(175, 22),
                Enabled = UserSession.IsAdmin
            };
            cmbEditCondition.Items.AddRange(new object[] { "New", "Used - Inspected", "Needs Repair", "Refurbished", "Repossessed / Second-Hand", "Repossessed / Needs Repair", "Repossessed / Refurbished" });
            cmbEditCondition.SelectedIndex = 0;
            Label lblEditCondition = new Label
            {
                AutoSize = true,
                Location = new System.Drawing.Point(485, 40),
                Text = "Condition:"
            };
            pnlBottomEdit.Controls.Add(lblEditCondition);
            pnlBottomEdit.Controls.Add(cmbEditCondition);
            nudEditCashPrice.Enabled = UserSession.IsAdmin;
            lblEditCashPrice.Enabled = UserSession.IsAdmin;
            lblSelectedProduct.Text = UserSession.IsAdmin
                ? "Select a product to update its alert threshold or Selling Price approval."
                : "Select a product to update its alert threshold. Selling Price changes require an administrator.";

            LoadInventoryData();
        }

        private void LoadMasterDataDropdowns()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
=======
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormInventory : Form
    {
        private bool isLoadingFilters = false;
        private int selectedItemId = 0;
        private decimal selectedCostPrice = 0m;
        private decimal selectedCashPrice = 0m;
        private ComboBox cmbEditCondition;

        public FormInventory()
        {
            InitializeComponent();
        }

        private void FormInventory_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            UiStyleHelper.StyleAllDataGridViews(this);
            UiStyleHelper.ApplyCardBorder(pnlBottomEdit);
            isLoadingFilters = true;
            try
            {
                LoadMasterDataDropdowns();

                if (cmbBrandFilter.Items.Count > 0) cmbBrandFilter.SelectedIndex = 0; 
                if (cmbTypeFilter.Items.Count > 0) cmbTypeFilter.SelectedIndex = 0;
            }
            finally
            {
                isLoadingFilters = false;
            }

            colItemID.DataPropertyName = "ItemID";
            colBrand.DataPropertyName = "Brand";
            colModel.DataPropertyName = "Model";
            colUnitType.DataPropertyName = "UnitType";
            colHP.DataPropertyName = "Horsepower";
            colInverter.DataPropertyName = "InverterStatus";
            colSerial.DataPropertyName = "SerialNumber";
            colCashPrice.DataPropertyName = "CashPrice";
            colStockQty.DataPropertyName = "StockQty";
            colLowThreshold.DataPropertyName = "LowStockThreshold";
            dgvInventory.AutoGenerateColumns = false;
            if (!dgvInventory.Columns.Contains("colReservedQty"))
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "colReservedQty",
                    DataPropertyName = "ReservedQty",
                    HeaderText = "Reserved",
                    ReadOnly = true,
                    FillWeight = 55
                });
            }
            if (!dgvInventory.Columns.Contains("colAvailableQty"))
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "colAvailableQty",
                    DataPropertyName = "AvailableQty",
                    HeaderText = "Available",
                    ReadOnly = true,
                    FillWeight = 55
                });
            }
            if (!dgvInventory.Columns.Contains("colConditionStatus"))
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
                {
                    Name = "colConditionStatus",
                    DataPropertyName = "ConditionStatus",
                    HeaderText = "Condition",
                    ReadOnly = true,
                    FillWeight = 80
                });
            }
            if (!dgvInventory.Columns.Contains("colSellingPriceStatus"))
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
                {
<<<<<<< HEAD
                    conn.Open();
                    string query = @"SELECT inv.ItemID, inv.Brand, inv.Model, inv.UnitType, inv.Horsepower,
                                            inv.InverterStatus, inv.SerialNumber, inv.CostPrice, inv.CashPrice,
                                            inv.StockQty, reservations.ReservedQty,
                                            CASE WHEN inv.StockQty > reservations.ReservedQty
                                                 THEN inv.StockQty - reservations.ReservedQty ELSE 0 END AS AvailableQty,
                                            inv.ConditionStatus, ISNULL(inv.LowStockThreshold, 5) AS LowStockThreshold,
                                            ISNULL(inv.IsSellingPriceApproved, 0) AS IsSellingPriceApproved,
                                            CASE WHEN ISNULL(inv.IsSellingPriceApproved, 0) = 1 THEN 'Approved' ELSE 'Price Pending' END AS SellingPriceStatus
                                     FROM Inventory inv
                                     CROSS APPLY
                                     (
                                         SELECT COUNT(*) AS ReservedQty
                                         FROM SalesContracts sc
                                         WHERE sc.ItemID = inv.ItemID
                                           AND sc.InstallationStatus = 'Pending Installation'
                                     ) reservations
                                     WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        query += @" AND (Model LIKE @search
                                      OR SerialNumber LIKE @search
                                      OR Brand LIKE @search
                                      OR UnitType LIKE @search
                                      OR Horsepower LIKE @search
                                      OR InverterStatus LIKE @search)";
                    }
                    if (cmbBrandFilter.SelectedIndex > 0 && cmbBrandFilter.SelectedItem != null)
                    {
                        query += " AND Brand = @brand";
                    }
                    if (cmbTypeFilter.SelectedIndex > 0 && cmbTypeFilter.SelectedItem != null)
                    {
                        query += " AND UnitType = @unitType";
                    }
                    if (chkInStockOnly.Checked)
                    {
                        query += " AND StockQty > 0";
                    }

                    query += " ORDER BY Brand, Horsepower";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                            cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                        if (cmbBrandFilter.SelectedIndex > 0 && cmbBrandFilter.SelectedItem != null)
                            cmd.Parameters.AddWithValue("@brand", cmbBrandFilter.SelectedItem.ToString());

                        if (cmbTypeFilter.SelectedIndex > 0 && cmbTypeFilter.SelectedItem != null)
                            cmd.Parameters.AddWithValue("@unitType", cmbTypeFilter.SelectedItem.ToString());

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvInventory.DataSource = dt;
                    }
                }
=======
                    Name = "colSellingPriceStatus",
                    DataPropertyName = "SellingPriceStatus",
                    HeaderText = "Price Status",
                    ReadOnly = true,
                    FillWeight = 75
                });
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
            }

<<<<<<< HEAD
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void cmbBrandFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void cmbTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void chkInStockOnly_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            isLoadingFilters = true;
            try
            {
                txtSearch.Clear();
                chkInStockOnly.Checked = false;
                LoadMasterDataDropdowns();
                if (cmbBrandFilter.Items.Count > 0) cmbBrandFilter.SelectedIndex = 0;
                if (cmbTypeFilter.Items.Count > 0) cmbTypeFilter.SelectedIndex = 0;
            }
            finally
            {
                isLoadingFilters = false;
            }
            LoadInventoryData();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(this, dgvInventory, "Inventory", "Inventory");
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvInventory.CurrentRow == null) return;
            try
            {
                DataRow row = ((DataRowView)dgvInventory.CurrentRow.DataBoundItem).Row;
                selectedItemId = Convert.ToInt32(row["ItemID"]);
                selectedCostPrice = row["CostPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(row["CostPrice"]);
                selectedCashPrice = row["CashPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(row["CashPrice"]);
                string priceStatus = Convert.ToBoolean(row["IsSellingPriceApproved"]) ? "Approved" : "Price Pending";
                lblSelectedProduct.Text = $"Editing: {row["Brand"]} {row["Model"]} ({row["Horsepower"]} {row["UnitType"]}) — {priceStatus}";

                int threshold = row["LowStockThreshold"] == DBNull.Value ? 5 : Convert.ToInt32(row["LowStockThreshold"]);
                nudEditThreshold.Value = Math.Min(nudEditThreshold.Maximum, Math.Max(nudEditThreshold.Minimum, threshold));

                decimal cash = selectedCashPrice;
                nudEditCashPrice.Value = Math.Min(nudEditCashPrice.Maximum, Math.Max(nudEditCashPrice.Minimum, cash));
                string condition = row["ConditionStatus"]?.ToString() ?? "New";
                cmbEditCondition.SelectedItem = cmbEditCondition.Items.Contains(condition) ? condition : "New";
            }
            catch { }
        }

        private void dgvInventory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
            if (!int.TryParse(row.Cells["colStockQty"].Value?.ToString(), out int stock)) return;
            int threshold = int.TryParse(row.Cells["colLowThreshold"].Value?.ToString(), out int th) ? th : 5;

            if (stock <= 0)
            {
                e.CellStyle.BackColor = System.Drawing.Color.MistyRose;
                e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            }
            else if (stock <= threshold)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
                e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
            }
        }

        private void btnSaveProductSettings_Click(object sender, EventArgs e)
        {
            if (selectedItemId <= 0)
            {
                MessageBox.Show("Please click an AC product row in the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal newCashPrice = nudEditCashPrice.Value;
            bool needsRepair = cmbEditCondition.SelectedItem?.ToString().Contains("Needs Repair") == true;
            if (UserSession.IsAdmin && !needsRepair && newCashPrice > 0m && newCashPrice <= selectedCostPrice && MessageBox.Show(
                "The Selling Price is equal to or below Cost Price. Save and approve it anyway?",
                "Price At or Below Cost", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = UserSession.IsAdmin
                        ? @"UPDATE Inventory
                            SET LowStockThreshold = @Threshold,
                                CashPrice = @CashPrice,
                                ConditionStatus = @Condition,
                                IsSellingPriceApproved = CASE WHEN @Condition NOT IN ('Needs Repair', 'Repossessed / Needs Repair') AND @CashPrice > 0 THEN 1 ELSE 0 END
                            WHERE ItemID = @ItemID"
                        : @"UPDATE Inventory
                            SET LowStockThreshold = @Threshold
                            WHERE ItemID = @ItemID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Threshold", (int)nudEditThreshold.Value);
                        if (UserSession.IsAdmin)
                        {
                            cmd.Parameters.AddWithValue("@CashPrice", newCashPrice);
                            cmd.Parameters.AddWithValue("@Condition", cmbEditCondition.SelectedItem?.ToString() ?? "New");
                        }
                        cmd.Parameters.AddWithValue("@ItemID", selectedItemId);
                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The selected inventory product could not be updated.");
                    }
                }

                string auditDetails = UserSession.IsAdmin
                    ? $"Threshold={nudEditThreshold.Value}; Selling Price changed from ₱{selectedCashPrice:N2} to ₱{newCashPrice:N2}; approved by {UserSession.Username} at {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
                    : $"Threshold={nudEditThreshold.Value}";
                DatabaseHelper.LogAudit(
                    UserSession.IsAdmin ? "APPROVE_OR_UPDATE_INVENTORY_SELLING_PRICE" : "UPDATE_INVENTORY_THRESHOLD",
                    "Inventory",
                    selectedItemId.ToString(),
                    auditDetails);

                LoadInventoryData();
                MessageBox.Show(
                    UserSession.IsAdmin
                        ? "Product threshold and Selling Price saved. The product is approved for sale."
                        : "Product alert threshold saved. Selling Price changes and approvals are admin-only.",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update product settings: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
=======
            colCashPrice.DefaultCellStyle.Format = "₱#,##0.00";
            cmbEditCondition = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new System.Drawing.Point(590, 37),
                Size = new System.Drawing.Size(175, 22),
                Enabled = UserSession.IsAdmin
            };
            cmbEditCondition.Items.AddRange(new object[] { "New", "Used - Inspected", "Needs Repair", "Refurbished", "Repossessed / Second-Hand", "Repossessed / Needs Repair", "Repossessed / Refurbished" });
            cmbEditCondition.SelectedIndex = 0;
            Label lblEditCondition = new Label
            {
                AutoSize = true,
                Location = new System.Drawing.Point(485, 40),
                Text = "Condition:"
            };
            pnlBottomEdit.Controls.Add(lblEditCondition);
            pnlBottomEdit.Controls.Add(cmbEditCondition);
            nudEditCashPrice.Enabled = UserSession.IsAdmin;
            lblEditCashPrice.Enabled = UserSession.IsAdmin;
            lblSelectedProduct.Text = UserSession.IsAdmin
                ? "Select a product to update its alert threshold or Selling Price approval."
                : "Select a product to update its alert threshold. Selling Price changes require an administrator.";

            LoadInventoryData();
        }

        private void LoadMasterDataDropdowns()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Brands
                    using (SqlCommand cmd = new SqlCommand("SELECT BrandName FROM Brands WHERE IsActive = 1 ORDER BY BrandName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        cmbBrandFilter.Items.Clear();
                        cmbBrandFilter.Items.Add("All Brands");
                        while (r.Read())
                        {
                            cmbBrandFilter.Items.Add(r["BrandName"].ToString());
                        }
                    }

                    // Unit Types
                    using (SqlCommand cmd = new SqlCommand("SELECT TypeName FROM UnitTypes ORDER BY TypeName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        cmbTypeFilter.Items.Clear();
                        cmbTypeFilter.Items.Add("All Types");
                        while (r.Read())
                        {
                            cmbTypeFilter.Items.Add(r["TypeName"].ToString());
                        }
                    }
                }
            }
            catch
            {
                // Keep designer fallback items if DB lookup fails
            }
        }

        public void LoadInventoryData()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT inv.ItemID, inv.Brand, inv.Model, inv.UnitType, inv.Horsepower,
                                            inv.InverterStatus, inv.SerialNumber, inv.CostPrice, inv.CashPrice,
                                            inv.StockQty, reservations.ReservedQty,
                                            CASE WHEN inv.StockQty > reservations.ReservedQty
                                                 THEN inv.StockQty - reservations.ReservedQty ELSE 0 END AS AvailableQty,
                                            inv.ConditionStatus, ISNULL(inv.LowStockThreshold, 5) AS LowStockThreshold,
                                            ISNULL(inv.IsSellingPriceApproved, 0) AS IsSellingPriceApproved,
                                            CASE WHEN ISNULL(inv.IsSellingPriceApproved, 0) = 1 THEN 'Approved' ELSE 'Price Pending' END AS SellingPriceStatus
                                     FROM Inventory inv
                                     CROSS APPLY
                                     (
                                         SELECT COUNT(*) AS ReservedQty
                                         FROM SalesContracts sc
                                         WHERE sc.ItemID = inv.ItemID
                                           AND sc.InstallationStatus = 'Pending Installation'
                                     ) reservations
                                     WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        query += @" AND (Model LIKE @search
                                      OR SerialNumber LIKE @search
                                      OR Brand LIKE @search
                                      OR UnitType LIKE @search
                                      OR Horsepower LIKE @search
                                      OR InverterStatus LIKE @search)";
                    }
                    if (cmbBrandFilter.SelectedIndex > 0 && cmbBrandFilter.SelectedItem != null)
                    {
                        query += " AND Brand = @brand";
                    }
                    if (cmbTypeFilter.SelectedIndex > 0 && cmbTypeFilter.SelectedItem != null)
                    {
                        query += " AND UnitType = @unitType";
                    }
                    if (chkInStockOnly.Checked)
                    {
                        query += " AND StockQty > 0";
                    }

                    query += " ORDER BY Brand, Horsepower";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                            cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                        if (cmbBrandFilter.SelectedIndex > 0 && cmbBrandFilter.SelectedItem != null)
                            cmd.Parameters.AddWithValue("@brand", cmbBrandFilter.SelectedItem.ToString());

                        if (cmbTypeFilter.SelectedIndex > 0 && cmbTypeFilter.SelectedItem != null)
                            cmd.Parameters.AddWithValue("@unitType", cmbTypeFilter.SelectedItem.ToString());

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvInventory.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void cmbBrandFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void cmbTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void chkInStockOnly_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            isLoadingFilters = true;
            try
            {
                txtSearch.Clear();
                chkInStockOnly.Checked = false;
                LoadMasterDataDropdowns();
                if (cmbBrandFilter.Items.Count > 0) cmbBrandFilter.SelectedIndex = 0;
                if (cmbTypeFilter.Items.Count > 0) cmbTypeFilter.SelectedIndex = 0;
            }
            finally
            {
                isLoadingFilters = false;
            }
            LoadInventoryData();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(this, dgvInventory, "Inventory", "Inventory");
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvInventory.CurrentRow == null) return;
            try
            {
                DataRow row = ((DataRowView)dgvInventory.CurrentRow.DataBoundItem).Row;
                selectedItemId = Convert.ToInt32(row["ItemID"]);
                selectedCostPrice = row["CostPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(row["CostPrice"]);
                selectedCashPrice = row["CashPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(row["CashPrice"]);
                string priceStatus = Convert.ToBoolean(row["IsSellingPriceApproved"]) ? "Approved" : "Price Pending";
                lblSelectedProduct.Text = $"Editing: {row["Brand"]} {row["Model"]} ({row["Horsepower"]} {row["UnitType"]}) — {priceStatus}";

                int threshold = row["LowStockThreshold"] == DBNull.Value ? 5 : Convert.ToInt32(row["LowStockThreshold"]);
                nudEditThreshold.Value = Math.Min(nudEditThreshold.Maximum, Math.Max(nudEditThreshold.Minimum, threshold));

                decimal cash = selectedCashPrice;
                nudEditCashPrice.Value = Math.Min(nudEditCashPrice.Maximum, Math.Max(nudEditCashPrice.Minimum, cash));
                string condition = row["ConditionStatus"]?.ToString() ?? "New";
                cmbEditCondition.SelectedItem = cmbEditCondition.Items.Contains(condition) ? condition : "New";
            }
            catch { }
        }

        private void dgvInventory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
            if (!int.TryParse(row.Cells["colStockQty"].Value?.ToString(), out int stock)) return;
            int threshold = int.TryParse(row.Cells["colLowThreshold"].Value?.ToString(), out int th) ? th : 5;

            if (stock <= 0)
            {
                e.CellStyle.BackColor = System.Drawing.Color.MistyRose;
                e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            }
            else if (stock <= threshold)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
                e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
            }
        }

        private void btnSaveProductSettings_Click(object sender, EventArgs e)
        {
            if (selectedItemId <= 0)
            {
                MessageBox.Show("Please click an AC product row in the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal newCashPrice = nudEditCashPrice.Value;
            bool needsRepair = cmbEditCondition.SelectedItem?.ToString().Contains("Needs Repair") == true;
            if (UserSession.IsAdmin && !needsRepair && newCashPrice > 0m && newCashPrice <= selectedCostPrice && MessageBox.Show(
                "The Selling Price is equal to or below Cost Price. Save and approve it anyway?",
                "Price At or Below Cost", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = UserSession.IsAdmin
                        ? @"UPDATE Inventory
                            SET LowStockThreshold = @Threshold,
                                CashPrice = @CashPrice,
                                ConditionStatus = @Condition,
                                IsSellingPriceApproved = CASE WHEN @Condition NOT IN ('Needs Repair', 'Repossessed / Needs Repair') AND @CashPrice > 0 THEN 1 ELSE 0 END
                            WHERE ItemID = @ItemID"
                        : @"UPDATE Inventory
                            SET LowStockThreshold = @Threshold
                            WHERE ItemID = @ItemID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Threshold", (int)nudEditThreshold.Value);
                        if (UserSession.IsAdmin)
                        {
                            cmd.Parameters.AddWithValue("@CashPrice", newCashPrice);
                            cmd.Parameters.AddWithValue("@Condition", cmbEditCondition.SelectedItem?.ToString() ?? "New");
                        }
                        cmd.Parameters.AddWithValue("@ItemID", selectedItemId);
                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The selected inventory product could not be updated.");
                    }
                }

                string auditDetails = UserSession.IsAdmin
                    ? $"Threshold={nudEditThreshold.Value}; Selling Price changed from ₱{selectedCashPrice:N2} to ₱{newCashPrice:N2}; approved by {UserSession.Username} at {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
                    : $"Threshold={nudEditThreshold.Value}";
                DatabaseHelper.LogAudit(
                    UserSession.IsAdmin ? "APPROVE_OR_UPDATE_INVENTORY_SELLING_PRICE" : "UPDATE_INVENTORY_THRESHOLD",
                    "Inventory",
                    selectedItemId.ToString(),
                    auditDetails);

                LoadInventoryData();
                MessageBox.Show(
                    UserSession.IsAdmin
                        ? "Product threshold and Selling Price saved. The product is approved for sale."
                        : "Product alert threshold saved. Selling Price changes and approvals are admin-only.",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update product settings: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
