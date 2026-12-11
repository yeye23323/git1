using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormPurchaseOrders : Form
    {
        public FormPurchaseOrders()
        {
            InitializeComponent();
        }

        private void FormPurchaseOrders_Load(object sender, EventArgs e)
        {
            if (nudUnitCost.Controls.Count > 0)
                nudUnitCost.Controls[0].Enabled = false;

            try
            {
                DatabaseHelper.EnsureSupplierBrandsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing supplier brands table: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            InitCart();
            dgvPOs.CellFormatting += dgvPOs_CellFormatting;
            LoadSuppliersDropdown();
            LoadPurchaseOrders();
            UpdateItemTotalLabel();
        }

        private void LoadSuppliersDropdown()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT SupplierID, SupplierName FROM Suppliers ORDER BY SupplierName", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSupplier.DisplayMember = "SupplierName";
                    cmbSupplier.ValueMember = "SupplierID";
                    cmbSupplier.DataSource = dt;
                    if (dt.Rows.Count > 0)
                    {
                        cmbSupplier.SelectedIndex = 0;
                        LoadItemsBySupplier(Convert.ToInt32(dt.Rows[0]["SupplierID"]));
                    }
                    else
                    {
                        cmbItem.DataSource = null;
                        nudUnitCost.Value = 0;
                        UpdateItemTotalLabel();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CASCADING DROPDOWN: Filters AC models strictly to the selected supplier!
        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSupplier.SelectedItem is DataRowView drv && int.TryParse(drv["SupplierID"].ToString(), out int supplierId))
            {
                LoadItemsBySupplier(supplierId);
            }
        }

        private void LoadItemsBySupplier(int supplierId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT  cat.CatalogID,
                                ISNULL(inv.ItemID, -1) AS ItemID,
                                cat.Brand + ' ' + cat.ModelName + ' (' + cat.Horsepower + ' ' + cat.UnitType + ')' AS DisplayName,
                                cat.WholesaleCost AS CostPrice
                        FROM    SupplierCatalog cat
                        OUTER APPLY (
                            SELECT TOP 1 i.ItemID
                            FROM Inventory i
                            WHERE i.Brand = cat.Brand
                              AND i.Model = cat.ModelName
                              AND i.UnitType = cat.UnitType
                              AND i.Horsepower = cat.Horsepower
                        ) inv
                        WHERE   cat.SupplierID = @SupplierID

                        UNION ALL

                        SELECT  -i.ItemID AS CatalogID,
                                i.ItemID,
                                i.Brand + ' ' + i.Model + ' (' + i.Horsepower + ' ' + i.UnitType + ')' AS DisplayName,
                                i.CostPrice
                        FROM    Inventory i
                        WHERE   i.Brand IN (
                                    SELECT b.BrandName
                                    FROM SupplierBrands sb
                                    INNER JOIN Brands b ON sb.BrandID = b.BrandID
                                    WHERE sb.SupplierID = @SupplierID AND b.IsActive = 1
                                )
                          AND   NOT EXISTS (
                                    SELECT 1 FROM SupplierCatalog cat
                                    WHERE cat.SupplierID = @SupplierID
                                      AND cat.Brand = i.Brand
                                      AND cat.ModelName = i.Model
                                      AND cat.UnitType = i.UnitType
                                      AND cat.Horsepower = i.Horsepower
                                )
                        ORDER BY DisplayName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbItem.DisplayMember = "DisplayName";
                        cmbItem.ValueMember = "CatalogID";
                        cmbItem.DataSource = dt;
                        if (dt.Rows.Count > 0)
                        {
                            cmbItem.SelectedIndex = 0;
                            cmbItem_SelectedIndexChanged(null, null);
                        }
                        else
                        {
                            cmbItem.SelectedIndex = -1;
                            nudUnitCost.Value = 0;
                            UpdateItemTotalLabel();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading supplier models: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadPurchaseOrders()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT po.POID, po.PONumber, s.SupplierName,
                                            inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS ACUnit,
                                            poi.QuantityOrdered, poi.QuantityReceived,
                                            (poi.QuantityOrdered - poi.QuantityReceived) AS Variance,
                                            poi.UnitCost, poi.TotalCost,
                                            po.OrderDate, po.Status, po.ReceivedDate
                                     FROM PurchaseOrders po
                                     INNER JOIN Suppliers s ON po.SupplierID = s.SupplierID
                                     INNER JOIN PurchaseOrderItems poi ON po.POID = poi.POID
                                     INNER JOIN Inventory inv ON poi.ItemID = inv.ItemID
                                     ORDER BY po.POID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    colPOID.DataPropertyName = "POID";
                    colPONumber.DataPropertyName = "PONumber";
                    colSupplier.DataPropertyName = "SupplierName";
                    colACUnit.DataPropertyName = "ACUnit";
                    colQty.DataPropertyName = "QuantityOrdered";
                    colQtyReceived.DataPropertyName = "QuantityReceived";
                    colVariance.DataPropertyName = "Variance";
                    colCost.DataPropertyName = "UnitCost";
                    colTotal.DataPropertyName = "TotalCost";
                    colDate.DataPropertyName = "OrderDate";
                    colStatus.DataPropertyName = "Status";
                    colReceived.DataPropertyName = "ReceivedDate";

                    colCost.DefaultCellStyle.Format = "₱#,##0.00";
                    colTotal.DefaultCellStyle.Format = "₱#,##0.00";

                    dgvPOs.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading POs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPOs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colVariance.Index || e.Value == null || e.Value == DBNull.Value)
                return;

            if (int.TryParse(e.Value.ToString(), out int variance))
            {
                if (variance == 0)
                    e.CellStyle.ForeColor = System.Drawing.Color.ForestGreen;
                else if (variance > 0)
                    e.CellStyle.ForeColor = System.Drawing.Color.DarkOrange;
                else
                    e.CellStyle.ForeColor = System.Drawing.Color.RoyalBlue;
            }
        }

        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbItem.SelectedItem is DataRowView drv)
            {
                if (decimal.TryParse(drv["CostPrice"].ToString(), out decimal cost))
                {
                    nudUnitCost.Value = Math.Min(nudUnitCost.Maximum, Math.Max(nudUnitCost.Minimum, cost));
                }
            }
            UpdateItemTotalLabel();
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateItemTotalLabel();
        }

        private void nudQuantity_TextChanged(object sender, EventArgs e)
        {
            UpdateItemTotalLabel();
        }

        private void nudUnitCost_ValueChanged(object sender, EventArgs e)
        {
            UpdateItemTotalLabel();
        }

        private void UpdateItemTotalLabel()
        {
            if (cmbItem.SelectedIndex == -1 || cmbItem.SelectedItem == null)
            {
                lblItemTotal.Text = "₱0.00";
                return;
            }

            int qty = (int)nudQuantity.Value;
            if (int.TryParse(nudQuantity.Text, out int typedQty) &&
                typedQty >= nudQuantity.Minimum &&
                typedQty <= nudQuantity.Maximum)
            {
                qty = typedQty;
            }

            decimal total = qty * nudUnitCost.Value;
            lblItemTotal.Text = $"₱{total:N2}";
        }

        private string GenerateUniquePONumber(SqlConnection conn, SqlTransaction trans)
        {
            string basePrefix = "PO-" + DateTime.Now.ToString("yyMMdd-HHmmss");
            int suffix = 1;
            while (true)
            {
                string candidate = suffix == 1 ? basePrefix : $"{basePrefix}-{suffix}";
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM PurchaseOrders WHERE PONumber = @PONumber", conn, trans))
                {
                    cmd.Parameters.AddWithValue("@PONumber", candidate);
                    if ((int)cmd.ExecuteScalar() == 0)
                        return candidate;
                }
                suffix++;
            }
        }

        // 1. CREATE PURCHASE ORDER (Status = 'Ordered' -> Stock does NOT increase yet!)
        private void btnCreatePO_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Your cart is empty. Add at least one AC model.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int totalItems = cartTable.Rows.Count;
            decimal grandTotal = GetCartTotal();
            var createdPOs = new System.Collections.Generic.List<string>();

            var supplierGroups = new System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<DataRow>>();
            foreach (DataRow row in cartTable.Rows)
            {
                int supId = Convert.ToInt32(row["SupplierID"]);
                if (!supplierGroups.ContainsKey(supId))
                    supplierGroups[supId] = new System.Collections.Generic.List<DataRow>();
                supplierGroups[supId].Add(row);
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string insertPO = @"INSERT INTO PurchaseOrders (PONumber, SupplierID, OrderDate, TotalAmount, Status, Notes, CreatedBy)
                                        OUTPUT INSERTED.POID
                                        VALUES (@PONumber, @SupplierID, GETDATE(), @TotalAmount, 'Ordered', @Notes, @CreatedBy)";

                            string insertItem = @"INSERT INTO PurchaseOrderItems (POID, ItemID, QuantityOrdered, QuantityReceived, UnitCost)
                                          VALUES (@POID, @ItemID, @Qty, 0, @UnitCost)";

                            foreach (var group in supplierGroups)
                            {
                                int supplierId = group.Key;
                                var rows = group.Value;

                                decimal supplierTotal = 0m;
                                foreach (DataRow row in rows)
                                {
                                    supplierTotal += Convert.ToInt32(row["Qty"]) * Convert.ToDecimal(row["UnitCost"]);
                                }

                                string poNumber = GenerateUniquePONumber(conn, trans);
                                int poId;
                                using (SqlCommand cmdPO = new SqlCommand(insertPO, conn, trans))
                                {
                                    cmdPO.Parameters.AddWithValue("@PONumber", poNumber);
                                    cmdPO.Parameters.AddWithValue("@SupplierID", supplierId);
                                    cmdPO.Parameters.AddWithValue("@TotalAmount", supplierTotal);
                                    cmdPO.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
                                    cmdPO.Parameters.AddWithValue("@CreatedBy", UserSession.FullName ?? "Admin");
                                    poId = (int)cmdPO.ExecuteScalar();
                                }

                                foreach (DataRow row in rows)
                                {
                                    int itemId = Convert.ToInt32(row["ItemID"]);
                                    if (itemId == -1)
                                        itemId = EnsureInventoryItem(conn, trans, Convert.ToInt32(row["CatalogID"]));

                                    using (SqlCommand cmdItem = new SqlCommand(insertItem, conn, trans))
                                    {
                                        cmdItem.Parameters.AddWithValue("@POID", poId);
                                        cmdItem.Parameters.AddWithValue("@ItemID", itemId);
                                        cmdItem.Parameters.AddWithValue("@Qty", Convert.ToInt32(row["Qty"]));
                                        cmdItem.Parameters.AddWithValue("@UnitCost", Convert.ToDecimal(row["UnitCost"]));
                                        cmdItem.ExecuteNonQuery();
                                    }
                                }

                                createdPOs.Add(poNumber);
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

                MessageBox.Show(
                    $"Purchase Order(s) {string.Join(", ", createdPOs)} successfully placed!\n\nItems: {totalItems}\nTotal: ₱{grandTotal:N2}\n\nNotice: Physical inventory stock has NOT increased yet.\nStock will increase when you click 'Confirm Delivery / Goods Receipt' once the supplier arrives.",
                    "PO Placed (SAP MM Integration)", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cartTable.Clear();
                txtNotes.Clear();
                RefreshCartState();
                LoadPurchaseOrders();
                if (cmbSupplier.SelectedItem is DataRowView drv && int.TryParse(drv["SupplierID"].ToString(), out int currentSupId))
                    LoadItemsBySupplier(currentSupId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to create PO: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class DeliveryLineItem
        {
            public int POItemID { get; set; }
            public int ItemID { get; set; }
            public string UnitName { get; set; }
            public int QuantityOrdered { get; set; }
            public int PreviouslyReceived { get; set; }
            public int Remaining => Math.Max(0, QuantityOrdered - PreviouslyReceived);
            public int QuantityReceivingNow { get; set; }
        }

        // 2. GOODS RECEIPT (THIS IS WHERE PHYSICAL STOCK INCREASES!)
        private void btnReceiveGoods_Click(object sender, EventArgs e)
        {
            if (dgvPOs.CurrentRow == null)
            {
                MessageBox.Show("Please select a Purchase Order from the table to receive goods!", "Select Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int poId = Convert.ToInt32(dgvPOs.CurrentRow.Cells["colPOID"].Value);
                string poNumber = dgvPOs.CurrentRow.Cells["colPONumber"].Value?.ToString() ?? $"PO #{poId}";
                string status = dgvPOs.CurrentRow.Cells["colStatus"].Value?.ToString() ?? "";

                if (status == "Received")
                {
                    MessageBox.Show("This shipment has ALREADY been received! Stock was already incremented.", "Already Received", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var deliveryItems = new System.Collections.Generic.List<DeliveryLineItem>();
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string getItemsQuery = @"
                        SELECT poi.POItemID, poi.ItemID,
                               inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS ACUnit,
                               poi.QuantityOrdered, poi.QuantityReceived
                        FROM PurchaseOrderItems poi
                        INNER JOIN Inventory inv ON poi.ItemID = inv.ItemID
                        WHERE poi.POID = @POID
                        ORDER BY poi.POItemID";
                    using (SqlCommand cmdGet = new SqlCommand(getItemsQuery, conn))
                    {
                        cmdGet.Parameters.AddWithValue("@POID", poId);
                        using (SqlDataReader r = cmdGet.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                deliveryItems.Add(new DeliveryLineItem
                                {
                                    POItemID = Convert.ToInt32(r["POItemID"]),
                                    ItemID = Convert.ToInt32(r["ItemID"]),
                                    UnitName = r["ACUnit"]?.ToString() ?? "",
                                    QuantityOrdered = Convert.ToInt32(r["QuantityOrdered"]),
                                    PreviouslyReceived = Convert.ToInt32(r["QuantityReceived"])
                                });
                            }
                        }
                    }
                }

                if (deliveryItems.Count == 0)
                {
                    MessageBox.Show("No items were found for this Purchase Order.", "Goods Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool hasRemaining = false;
                foreach (var item in deliveryItems)
                {
                    if (item.Remaining > 0)
                    {
                        hasRemaining = true;
                        break;
                    }
                }

                if (!hasRemaining)
                {
                    MessageBox.Show("All items for this Purchase Order have already been received.", "Already Received", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!PromptDeliveryQuantities(poNumber, status, deliveryItems))
                    return;

                int totalQtyNow = 0;
                int itemsUpdated = 0;
                int totalOrderedAfter = 0;
                int totalReceivedAfter = 0;
                int shortUnitsAfter = 0;
                bool isBackOrder = false;

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string updateStock = "UPDATE Inventory SET StockQty = StockQty + @Qty WHERE ItemID = @ItemID";
                            string updatePOItem = "UPDATE PurchaseOrderItems SET QuantityReceived = QuantityReceived + @Qty WHERE POItemID = @POItemID";

                            foreach (var item in deliveryItems)
                            {
                                if (item.QuantityReceivingNow <= 0) continue;

                                using (SqlCommand cmdStock = new SqlCommand(updateStock, conn, trans))
                                {
                                    cmdStock.Parameters.AddWithValue("@Qty", item.QuantityReceivingNow);
                                    cmdStock.Parameters.AddWithValue("@ItemID", item.ItemID);
                                    cmdStock.ExecuteNonQuery();
                                }

                                using (SqlCommand cmdItem = new SqlCommand(updatePOItem, conn, trans))
                                {
                                    cmdItem.Parameters.AddWithValue("@Qty", item.QuantityReceivingNow);
                                    cmdItem.Parameters.AddWithValue("@POItemID", item.POItemID);
                                    cmdItem.ExecuteNonQuery();
                                }

                                totalQtyNow += item.QuantityReceivingNow;
                                itemsUpdated++;
                            }

                            string summaryQuery = @"
                                SELECT SUM(QuantityOrdered) AS TotalOrdered,
                                       SUM(QuantityReceived) AS TotalReceived,
                                       SUM(CASE WHEN QuantityReceived < QuantityOrdered THEN 1 ELSE 0 END) AS PendingItems,
                                       SUM(CASE WHEN QuantityReceived < QuantityOrdered THEN QuantityOrdered - QuantityReceived ELSE 0 END) AS ShortUnits
                                FROM PurchaseOrderItems
                                WHERE POID = @POID";
                            using (SqlCommand cmdSum = new SqlCommand(summaryQuery, conn, trans))
                            {
                                cmdSum.Parameters.AddWithValue("@POID", poId);
                                using (SqlDataReader r = cmdSum.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        totalOrderedAfter = r["TotalOrdered"] == DBNull.Value ? 0 : Convert.ToInt32(r["TotalOrdered"]);
                                        totalReceivedAfter = r["TotalReceived"] == DBNull.Value ? 0 : Convert.ToInt32(r["TotalReceived"]);
                                        int pendingItems = r["PendingItems"] == DBNull.Value ? 0 : Convert.ToInt32(r["PendingItems"]);
                                        shortUnitsAfter = r["ShortUnits"] == DBNull.Value ? 0 : Convert.ToInt32(r["ShortUnits"]);
                                        isBackOrder = pendingItems > 0;
                                    }
                                }
                            }

                            string existingNotes = null;
                            using (SqlCommand cmdNotes = new SqlCommand("SELECT Notes FROM PurchaseOrders WHERE POID = @POID", conn, trans))
                            {
                                cmdNotes.Parameters.AddWithValue("@POID", poId);
                                object val = cmdNotes.ExecuteScalar();
                                if (val != null && val != DBNull.Value)
                                    existingNotes = val.ToString();
                            }

                            string newStatus = isBackOrder ? "Back Order" : "Received";
                            string updatedNotes = BuildBackOrderNote(existingNotes, isBackOrder, totalReceivedAfter, totalOrderedAfter);

                            string updatePO = "UPDATE PurchaseOrders SET Status = @Status, ReceivedDate = GETDATE(), Notes = @Notes WHERE POID = @POID";
                            using (SqlCommand cmdPO = new SqlCommand(updatePO, conn, trans))
                            {
                                cmdPO.Parameters.AddWithValue("@Status", newStatus);
                                cmdPO.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(updatedNotes) ? (object)DBNull.Value : updatedNotes);
                                cmdPO.Parameters.AddWithValue("@POID", poId);
                                cmdPO.ExecuteNonQuery();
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

                int totalVariance = totalOrderedAfter - totalReceivedAfter;
                if (isBackOrder)
                {
                    MessageBox.Show(
                        $"Partial Delivery Recorded (Back Order)!\n\nAdded +{totalQtyNow} unit(s) across {itemsUpdated} item(s) to Inventory Stock.\nTotal Received: {totalReceivedAfter} of {totalOrderedAfter}\nVariance (Ordered - Received): {totalVariance} ({shortUnitsAfter} unit(s) remaining on Back Order).\nPO Status updated to 'Back Order'.",
                        "Back Order Recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (totalVariance < 0)
                {
                    MessageBox.Show(
                        $"Goods Receipt Confirmed (Over-delivery)!\n\nAdded +{totalQtyNow} unit(s) across {itemsUpdated} item(s) to Inventory Stock.\nTotal Ordered: {totalOrderedAfter}, Total Received: {totalReceivedAfter}\nVariance (Ordered - Received): {totalVariance} ({Math.Abs(totalVariance)} extra unit(s) received).\nPO Status updated to 'Received'.",
                        "Goods Receipt Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        $"Goods Receipt Confirmed!\n\nAdded +{totalQtyNow} unit(s) across {itemsUpdated} item(s) to Inventory Stock.\nVariance (Ordered - Received): {totalVariance}\nPO Status updated to 'Received'.",
                        "Goods Receipt Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadPurchaseOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Goods receipt failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int GetDeliveryInputQty(NumericUpDown nud)
        {
            if (int.TryParse(nud.Text.Trim(), out int typed) && typed >= 0)
                return (int)Math.Min(nud.Maximum, typed);
            return (int)nud.Value;
        }

        private bool PromptDeliveryQuantities(string poNumber, string currentStatus, System.Collections.Generic.List<DeliveryLineItem> items)
        {
            using (Form dlg = new Form())
            {
                dlg.Text = "Confirm Delivery / Goods Receipt";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                int rowHeight = 36;
                int visibleRows = Math.Min(items.Count, 6);
                int listHeight = Math.Max(rowHeight, visibleRows * rowHeight + 8);
                dlg.ClientSize = new System.Drawing.Size(720, 145 + listHeight);

                Label lblHeader = new Label();
                lblHeader.Left = 16;
                lblHeader.Top = 12;
                lblHeader.Width = 688;
                lblHeader.Height = 22;
                lblHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                lblHeader.Text = currentStatus == "Back Order" ? $"{poNumber}  (Back Order)" : poNumber;

                Label lblHint = new Label();
                lblHint.Left = 16;
                lblHint.Top = 36;
                lblHint.Width = 688;
                lblHint.Height = 18;
                lblHint.ForeColor = System.Drawing.Color.DimGray;
                lblHint.Text = "Input quantity received. Variance = Ordered - Total Received (0 = exact, + = short, - = over).";

                Label lblColUnit = new Label { Left = 16, Top = 62, Width = 216, Height = 20, Text = "AC Unit", Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColOrd = new Label { Left = 236, Top = 62, Width = 64, Height = 20, Text = "Ordered", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColPrev = new Label { Left = 306, Top = 62, Width = 96, Height = 20, Text = "Prev. Rcvd", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColNow = new Label { Left = 408, Top = 62, Width = 132, Height = 20, Text = "Qty Received Now", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColVar = new Label { Left = 546, Top = 62, Width = 136, Height = 20, Text = "Variance", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };

                Panel pnlRows = new Panel();
                pnlRows.Left = 12;
                pnlRows.Top = 84;
                pnlRows.Width = 696;
                pnlRows.Height = listHeight;
                pnlRows.AutoScroll = true;
                pnlRows.BorderStyle = BorderStyle.FixedSingle;

                Label lblPreview = new Label();
                lblPreview.Left = 16;
                lblPreview.Top = 92 + listHeight;
                lblPreview.Width = 450;
                lblPreview.Height = 36;
                lblPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

                Button btnConfirm = new Button();
                btnConfirm.Text = "Confirm Delivery";
                btnConfirm.Width = 130;
                btnConfirm.Height = 30;
                btnConfirm.Top = 94 + listHeight;
                btnConfirm.Left = 480;

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Width = 90;
                btnCancel.Height = 30;
                btnCancel.Top = 94 + listHeight;
                btnCancel.Left = 614;
                btnCancel.DialogResult = DialogResult.Cancel;

                var inputs = new System.Collections.Generic.List<(DeliveryLineItem Item, NumericUpDown Nud, Label LblVar)>();

                Action updatePreview = () =>
                {
                    int totalOrdered = 0;
                    int totalAfter = 0;
                    int totalNow = 0;
                    int shortUnits = 0;
                    bool hasShortage = false;
                    bool hasOverage = false;

                    foreach (var pair in inputs)
                    {
                        int now = GetDeliveryInputQty(pair.Nud);
                        int itemAfter = pair.Item.PreviouslyReceived + now;
                        int itemVariance = pair.Item.QuantityOrdered - itemAfter;

                        totalOrdered += pair.Item.QuantityOrdered;
                        totalNow += now;
                        totalAfter += itemAfter;

                        if (itemVariance == 0)
                        {
                            pair.LblVar.ForeColor = System.Drawing.Color.ForestGreen;
                            pair.LblVar.Text = "0";
                        }
                        else if (itemVariance > 0)
                        {
                            pair.LblVar.ForeColor = System.Drawing.Color.DarkOrange;
                            pair.LblVar.Text = $"{itemVariance} (Short)";
                            hasShortage = true;
                            shortUnits += itemVariance;
                        }
                        else
                        {
                            pair.LblVar.ForeColor = System.Drawing.Color.RoyalBlue;
                            pair.LblVar.Text = $"{itemVariance} (Over)";
                            hasOverage = true;
                        }
                    }

                    int totalVariance = totalOrdered - totalAfter;
                    if (totalNow <= 0)
                    {
                        lblPreview.ForeColor = System.Drawing.Color.Firebrick;
                        lblPreview.Text = "Enter at least 1 unit received.";
                    }
                    else if (hasShortage)
                    {
                        lblPreview.ForeColor = System.Drawing.Color.DarkOrange;
                        lblPreview.Text = $"Note: Back Order (Variance: {totalVariance}; {shortUnits} short)";
                    }
                    else if (hasOverage)
                    {
                        lblPreview.ForeColor = System.Drawing.Color.RoyalBlue;
                        lblPreview.Text = $"Status: Received (Over-delivery Variance: {totalVariance})";
                    }
                    else
                    {
                        lblPreview.ForeColor = System.Drawing.Color.ForestGreen;
                        lblPreview.Text = "Status: Received (Exact Match, Variance: 0)";
                    }
                };

                int y = 6;
                NumericUpDown firstEditable = null;
                foreach (var item in items)
                {
                    Label lblUnit = new Label
                    {
                        Left = 6,
                        Top = y + 4,
                        Width = 214,
                        Height = 22,
                        AutoEllipsis = true,
                        Text = item.UnitName
                    };
                    Label lblOrd = new Label
                    {
                        Left = 224,
                        Top = y + 4,
                        Width = 64,
                        Height = 22,
                        TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                        Text = item.QuantityOrdered.ToString()
                    };
                    Label lblPrev = new Label
                    {
                        Left = 294,
                        Top = y + 4,
                        Width = 96,
                        Height = 22,
                        TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                        Text = item.PreviouslyReceived.ToString()
                    };

                    NumericUpDown nud = new NumericUpDown
                    {
                        Left = 420,
                        Top = y + 1,
                        Width = 108,
                        Minimum = 0,
                        Maximum = Math.Max(100000, item.Remaining + 10000),
                        Value = item.Remaining,
                        Enabled = true
                    };
                    nud.ValueChanged += (s, e) => updatePreview();
                    nud.TextChanged += (s, e) => updatePreview();

                    Label lblVar = new Label
                    {
                        Left = 534,
                        Top = y + 4,
                        Width = 136,
                        Height = 22,
                        TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                        Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold)
                    };

                    if (firstEditable == null && (item.Remaining > 0 || items.Count == 1))
                        firstEditable = nud;

                    pnlRows.Controls.Add(lblUnit);
                    pnlRows.Controls.Add(lblOrd);
                    pnlRows.Controls.Add(lblPrev);
                    pnlRows.Controls.Add(nud);
                    pnlRows.Controls.Add(lblVar);
                    inputs.Add((item, nud, lblVar));

                    y += rowHeight;
                }

                updatePreview();

                btnConfirm.Click += (s, e) =>
                {
                    int sumNow = 0;
                    foreach (var pair in inputs)
                    {
                        int val = GetDeliveryInputQty(pair.Nud);
                        pair.Nud.Value = val;
                        pair.Item.QuantityReceivingNow = val;
                        sumNow += val;
                    }

                    if (sumNow <= 0)
                    {
                        MessageBox.Show("Please enter a received quantity greater than 0 for at least one item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };

                dlg.Controls.Add(lblHeader);
                dlg.Controls.Add(lblHint);
                dlg.Controls.Add(lblColUnit);
                dlg.Controls.Add(lblColOrd);
                dlg.Controls.Add(lblColPrev);
                dlg.Controls.Add(lblColNow);
                dlg.Controls.Add(lblColVar);
                dlg.Controls.Add(pnlRows);
                dlg.Controls.Add(lblPreview);
                dlg.Controls.Add(btnConfirm);
                dlg.Controls.Add(btnCancel);
                dlg.AcceptButton = btnConfirm;
                dlg.CancelButton = btnCancel;

                if (firstEditable != null)
                {
                    dlg.Shown += (s, e) =>
                    {
                        firstEditable.Focus();
                        firstEditable.Select(0, firstEditable.Text.Length);
                    };
                }

                return dlg.ShowDialog(this) == DialogResult.OK;
            }
        }

        private static string BuildBackOrderNote(string existingNotes, bool isBackOrder, int totalReceived, int totalOrdered)
        {
            string baseNotes = existingNotes ?? string.Empty;
            int markerIdx = baseNotes.IndexOf("[Back Order", StringComparison.OrdinalIgnoreCase);
            bool hadBackOrderTag = markerIdx >= 0;
            if (hadBackOrderTag)
            {
                baseNotes = baseNotes.Substring(0, markerIdx).Trim();
            }

            string tag = isBackOrder
                ? $"[Back Order: {totalReceived}/{totalOrdered} received, {totalOrdered - totalReceived} remaining]"
                : (hadBackOrderTag ? "[Back Order Fulfilled]" : string.Empty);

            string combined = string.IsNullOrEmpty(baseNotes)
                ? tag
                : (string.IsNullOrEmpty(tag) ? baseNotes : $"{baseNotes} {tag}");

            if (combined.Length > 300)
                combined = combined.Substring(0, 300);

            return combined;
        }
        private DataTable cartTable = new DataTable();
        private static readonly Random rng = new Random();

        private void InitCart()
        {
            cartTable.Columns.Add("SupplierID", typeof(int));
            cartTable.Columns.Add("Supplier", typeof(string));
            cartTable.Columns.Add("CatalogID", typeof(int));
            cartTable.Columns.Add("ItemID", typeof(int));
            cartTable.Columns.Add("Unit", typeof(string));
            cartTable.Columns.Add("Qty", typeof(int));
            cartTable.Columns.Add("UnitCost", typeof(decimal));
            cartTable.Columns.Add("Total", typeof(decimal), "Qty * UnitCost");

            RefreshCartState();
        }

        private decimal GetCartTotal()
        {
            object sum = cartTable.Compute("SUM(Total)", "");
            return sum == DBNull.Value ? 0m : Convert.ToDecimal(sum);
        }

        private void RefreshCartState()
        {
            btnViewCart.Text = $"View Cart ({cartTable.Rows.Count})";
            cmbSupplier.Enabled = cartTable.Rows.Count == 0;
            btnCreatePO.Enabled = cartTable.Rows.Count > 0;
        }

        // Creates the Inventory row (0 stock) for a catalog model that has none yet.
        // Runs inside the PO transaction, so it is rolled back if the PO fails.
        private int EnsureInventoryItem(SqlConnection conn, SqlTransaction trans, int catalogId)
        {
            string brand, model, utype, hp, inverter;
            decimal cost;

            string getCat = @"SELECT Brand, ModelName, UnitType, Horsepower, InverterStatus, WholesaleCost
                              FROM SupplierCatalog WHERE CatalogID = @CatalogID";
            using (SqlCommand cmdCat = new SqlCommand(getCat, conn, trans))
            {
                cmdCat.Parameters.AddWithValue("@CatalogID", catalogId);
                using (SqlDataReader r = cmdCat.ExecuteReader())
                {
                    if (!r.Read()) throw new Exception("Catalog item #" + catalogId + " was not found.");
                    brand = r["Brand"].ToString();
                    model = r["ModelName"].ToString();
                    utype = r["UnitType"].ToString();
                    hp = r["Horsepower"].ToString();
                    inverter = r["InverterStatus"].ToString();
                    cost = r["WholesaleCost"] == DBNull.Value ? 0m : Convert.ToDecimal(r["WholesaleCost"]);
                }
            }

            string brandCode = brand.Length >= 3 ? brand.Substring(0, 3).ToUpper() : brand.ToUpper();
            string hpClean = hp.Replace(" ", "").Replace("HP", "").Replace(".", "");
            string autoSerial = $"{brandCode}-{hpClean}-{rng.Next(1000, 9999)}";

            string insertInv = @"INSERT INTO Inventory
                                 (Brand, Model, UnitType, Horsepower, InverterStatus, SerialNumber, StockQty, CostPrice, CashPrice, InstallmentPrice)
                                 OUTPUT INSERTED.ItemID
                                 VALUES (@Brand, @Model, @UnitType, @HP, @Inv, @Serial, 0, @Cost, @Cost, @Cost)";
            using (SqlCommand cmdInv = new SqlCommand(insertInv, conn, trans))
            {
                cmdInv.Parameters.AddWithValue("@Brand", brand);
                cmdInv.Parameters.AddWithValue("@Model", model);
                cmdInv.Parameters.AddWithValue("@UnitType", utype);
                cmdInv.Parameters.AddWithValue("@HP", hp);
                cmdInv.Parameters.AddWithValue("@Inv", inverter);
                cmdInv.Parameters.AddWithValue("@Serial", autoSerial);
                cmdInv.Parameters.AddWithValue("@Cost", cost);
                return (int)cmdInv.ExecuteScalar();
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            DataRowView drv = cmbItem.SelectedItem as DataRowView;
            if (cmbSupplier.SelectedIndex == -1 || drv == null ||
                cmbSupplier.SelectedValue == null || !int.TryParse(cmbSupplier.SelectedValue.ToString(), out int supplierId))
            {
                MessageBox.Show("Please select both a Supplier and an AC Model.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qty = (int)nudQuantity.Value;
            decimal cost = nudUnitCost.Value;
            if (qty <= 0)
            {
                MessageBox.Show("Quantity must be at least 1.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int catalogId = Convert.ToInt32(drv["CatalogID"]);
            int itemId = Convert.ToInt32(drv["ItemID"]);

            string unitName = drv["DisplayName"].ToString();
            decimal subtotal = qty * cost;

            DataRow[] existing = cartTable.Select($"SupplierID = {supplierId} AND CatalogID = {catalogId}");
            if (existing.Length > 0)
            {
                existing[0]["Qty"] = (int)existing[0]["Qty"] + qty;
                existing[0]["UnitCost"] = cost;
            }
            else
            {
                cartTable.Rows.Add(supplierId, cmbSupplier.Text, catalogId, itemId, unitName, qty, cost);
            }

            nudQuantity.Value = 1;
            RefreshCartState();
            UpdateItemTotalLabel();

            MessageBox.Show(
                $"Added to cart successfully!\n\nItem: {unitName}\nQuantity: {qty}\nTotal: ₱{subtotal:N2}",
                "Added to Cart",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Your cart is empty.", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (Form f = new Form())
            {
                f.Text = "Purchase Cart";
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new System.Drawing.Size(720, 360);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;

                DataGridView grid = new DataGridView();
                grid.Dock = DockStyle.Fill;
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                grid.MultiSelect = false;
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.BackgroundColor = System.Drawing.Color.White;

                Panel bottom = new Panel();
                bottom.Dock = DockStyle.Bottom;
                bottom.Height = 50;

                Label lblTotal = new Label();
                lblTotal.AutoSize = true;
                lblTotal.Left = 12;
                lblTotal.Top = 16;
                lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

                Button btnEditQty = new Button();
                btnEditQty.Text = "Edit Quantity";
                btnEditQty.Width = 120;
                btnEditQty.Top = 10;
                btnEditQty.Left = 338;

                Button btnRemove = new Button();
                btnRemove.Text = "Remove Selected";
                btnRemove.Width = 130;
                btnRemove.Top = 10;
                btnRemove.Left = 470;
                

                Button btnClose = new Button();
                btnClose.Text = "Close";
                btnClose.Width = 90;
                btnClose.Top = 10;
                btnClose.Left = 612;
                
                btnClose.DialogResult = DialogResult.OK;

                Action updateTotal = () => lblTotal.Text = "Cart Total: ₱" + GetCartTotal().ToString("N2");
                updateTotal();

                btnEditQty.Click += (s, ev) =>
                {
                    if (grid.CurrentRow == null || !(grid.CurrentRow.DataBoundItem is DataRowView drv))
                    {
                        MessageBox.Show("Please select an item to edit.", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    DataRow row = drv.Row;
                    string unitName = row["Unit"]?.ToString() ?? string.Empty;
                    int currentQty = Convert.ToInt32(row["Qty"]);
                    int? updatedQty = PromptEditCartQuantity(unitName, currentQty);
                    if (updatedQty.HasValue && updatedQty.Value >= 1)
                    {
                        row["Qty"] = updatedQty.Value;
                        updateTotal();
                    }
                };

                btnRemove.Click += (s, ev) =>
                {
                    if (grid.CurrentRow == null) return;
                    DataRow row = ((DataRowView)grid.CurrentRow.DataBoundItem).Row;
                    cartTable.Rows.Remove(row);
                    updateTotal();
                    if (cartTable.Rows.Count == 0) f.Close();
                };

                bottom.Controls.Add(lblTotal);
                bottom.Controls.Add(btnEditQty);
                bottom.Controls.Add(btnRemove);
                bottom.Controls.Add(btnClose);

                // Add controls to the form BEFORE setting DataSource so BindingContext exists and columns auto-generate
                f.Controls.Add(grid);
                f.Controls.Add(bottom);
                f.CancelButton = btnClose;

                grid.DataSource = cartTable;
                if (grid.Columns.Contains("SupplierID")) grid.Columns["SupplierID"].Visible = false;
                if (grid.Columns.Contains("CatalogID")) grid.Columns["CatalogID"].Visible = false;
                if (grid.Columns.Contains("ItemID")) grid.Columns["ItemID"].Visible = false;
                if (grid.Columns.Contains("Unit")) grid.Columns["Unit"].HeaderText = "AC Unit";
                if (grid.Columns.Contains("UnitCost"))
                {
                    grid.Columns["UnitCost"].HeaderText = "Unit Cost";
                    grid.Columns["UnitCost"].DefaultCellStyle.Format = "₱#,##0.00";
                }
                if (grid.Columns.Contains("Total"))
                    grid.Columns["Total"].DefaultCellStyle.Format = "₱#,##0.00";

                f.ShowDialog(this);
            }

            RefreshCartState();
        }

        private int? PromptEditCartQuantity(string unitName, int currentQty)
        {
            using (Form editForm = new Form())
            {
                editForm.Text = "Edit Quantity";
                editForm.StartPosition = FormStartPosition.CenterParent;
                editForm.ClientSize = new System.Drawing.Size(340, 145);
                editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                editForm.MaximizeBox = false;
                editForm.MinimizeBox = false;

                Label lblUnit = new Label();
                lblUnit.Left = 16;
                lblUnit.Top = 14;
                lblUnit.Width = 308;
                lblUnit.Height = 22;
                lblUnit.AutoEllipsis = true;
                lblUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                lblUnit.Text = unitName;

                Label lblQty = new Label();
                lblQty.AutoSize = true;
                lblQty.Left = 16;
                lblQty.Top = 52;
                lblQty.Text = "Quantity:";

                NumericUpDown nudQty = new NumericUpDown();
                nudQty.Left = 95;
                nudQty.Top = 49;
                nudQty.Width = 229;
                nudQty.Minimum = 0;
                nudQty.Maximum = Math.Max(100000, currentQty);
                nudQty.Value = Math.Max(1, currentQty);

                Button btnSave = new Button();
                btnSave.Text = "Save";
                btnSave.Width = 90;
                btnSave.Top = 98;
                btnSave.Left = 136;

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Width = 90;
                btnCancel.Top = 98;
                btnCancel.Left = 234;
                btnCancel.DialogResult = DialogResult.Cancel;

                int? result = null;
                btnSave.Click += (s, ev) =>
                {
                    if (!int.TryParse(nudQty.Text.Trim(), out int parsedQty) || parsedQty < 1)
                    {
                        MessageBox.Show("Quantity must be at least 1.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        nudQty.Focus();
                        nudQty.Select(0, nudQty.Text.Length);
                        return;
                    }

                    nudQty.Value = Math.Min(nudQty.Maximum, parsedQty);
                    result = (int)nudQty.Value;
                    editForm.DialogResult = DialogResult.OK;
                    editForm.Close();
                };

                editForm.Controls.Add(lblUnit);
                editForm.Controls.Add(lblQty);
                editForm.Controls.Add(nudQty);
                editForm.Controls.Add(btnSave);
                editForm.Controls.Add(btnCancel);
                editForm.AcceptButton = btnSave;
                editForm.CancelButton = btnCancel;
                editForm.Shown += (s, ev) =>
                {
                    nudQty.Focus();
                    nudQty.Select(0, nudQty.Text.Length);
                };

                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    return result;
                }
                return null;
            }
        }

        private void cmbSupplier_DropDown(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count > 0)
            {
                BeginInvoke(new Action(() => cmbSupplier.DroppedDown = false));
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(this, dgvPOs, "PurchaseOrders", "Purchase Orders");
        }
    }
}
