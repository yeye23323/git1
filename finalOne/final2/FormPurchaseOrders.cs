<<<<<<< HEAD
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
            UiStyleHelper.StyleAllDataGridViews(this);
            if (nudUnitCost.Controls.Count > 0)
                nudUnitCost.Controls[0].Enabled = false;

            try
            {
                DatabaseHelper.EnsureEnterpriseSchema();
                DatabaseHelper.EnsureSupplierBrandsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing procurement data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            InitCart();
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
                          AND   ISNULL(cat.IsActive, 1) = 1
                          AND   cat.Brand IN (
                                    SELECT b.BrandName
                                    FROM SupplierBrands sb
                                    INNER JOIN Brands b ON sb.BrandID = b.BrandID
                                    WHERE sb.SupplierID = @SupplierID AND ISNULL(b.IsActive, 1) = 1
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
                                            poi.QuantityOrdered, poi.QuantityReceived, poi.UnitCost, poi.TotalCost,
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
            public decimal CostPrice { get; set; }
            public decimal CashPrice { get; set; }
            public bool IsSellingPriceApproved { get; set; }
        }

        private sealed class ReceivedPriceItem
        {
            public int ItemID { get; set; }
            public string UnitName { get; set; }
            public int QuantityReceivedNow { get; set; }
            public decimal CostPrice { get; set; }
            public decimal CashPrice { get; set; }
        }

        private sealed class CashPriceUpdate
        {
            public int ItemID { get; set; }
            public string UnitName { get; set; }
            public decimal CostPrice { get; set; }
            public decimal OriginalCashPrice { get; set; }
            public decimal CashPrice { get; set; }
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
                                      poi.QuantityOrdered, poi.QuantityReceived,
                                      ISNULL(inv.CostPrice, 0) AS CostPrice,
                                      ISNULL(inv.CashPrice, 0) AS CashPrice,
                                      ISNULL(inv.IsSellingPriceApproved, 0) AS IsSellingPriceApproved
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
                                        PreviouslyReceived = Convert.ToInt32(r["QuantityReceived"]),
                                        CostPrice = Convert.ToDecimal(r["CostPrice"]),
                                        CashPrice = Convert.ToDecimal(r["CashPrice"]),
                                        IsSellingPriceApproved = Convert.ToBoolean(r["IsSellingPriceApproved"])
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
                                       SUM(CASE WHEN QuantityReceived < QuantityOrdered THEN 1 ELSE 0 END) AS PendingItems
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

                if (isBackOrder)
                {
                    int remaining = totalOrderedAfter - totalReceivedAfter;
                    MessageBox.Show(
                        $"Partial Delivery Recorded (Back Order)!\n\nAdded +{totalQtyNow} unit(s) across {itemsUpdated} item(s) to Inventory Stock.\nTotal Received: {totalReceivedAfter} of {totalOrderedAfter} ({remaining} unit(s) on Back Order).\nPO Status updated to 'Back Order'.",
                        "Back Order Recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        $"Goods Receipt Confirmed!\n\nAdded +{totalQtyNow} unit(s) across {itemsUpdated} item(s) to Inventory Stock.\nPO Status updated to 'Received'.",
                        "Goods Receipt Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadPurchaseOrders();
                var pendingPriceItems = BuildReceivedPriceItems(deliveryItems);
                if (pendingPriceItems.Count > 0)
                {
                    if (UserSession.IsAdmin)
                    {
                        PromptCashPriceUpdate(pendingPriceItems);
                    }
                    else
                    {
                        MessageBox.Show(
                            $"{pendingPriceItems.Count} received product(s) are pending admin Selling Price approval and cannot be sold until approved. An administrator can set the price in Inventory.",
                            "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Goods receipt failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private System.Collections.Generic.List<ReceivedPriceItem> BuildReceivedPriceItems(System.Collections.Generic.List<DeliveryLineItem> deliveryItems)
        {
            var receivedItems = new System.Collections.Generic.List<ReceivedPriceItem>();
            foreach (var item in deliveryItems)
            {
                if (item.QuantityReceivingNow <= 0 || item.IsSellingPriceApproved)
                    continue;

                ReceivedPriceItem existing = receivedItems.Find(x => x.ItemID == item.ItemID);
                if (existing == null)
                {
                    receivedItems.Add(new ReceivedPriceItem
                    {
                        ItemID = item.ItemID,
                        UnitName = item.UnitName,
                        QuantityReceivedNow = item.QuantityReceivingNow,
                        CostPrice = item.CostPrice,
                        CashPrice = item.CashPrice
                    });
                }
                else
                {
                    existing.QuantityReceivedNow += item.QuantityReceivingNow;
                }
            }

            return receivedItems;
        }

        private void PromptCashPriceUpdate(System.Collections.Generic.List<ReceivedPriceItem> items)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Only administrators can set or approve Selling Prices. These products remain unavailable for sale until approved.", "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (items.Count == 0)
                return;

            DialogResult openPriceReview = MessageBox.Show(
                $"Would you like to review the selling price for the {items.Count} product(s) received in this delivery now?\n\nFor new products, the current Selling Price may still equal the supplier Cost Price. You can update prices now or stay in Purchase Orders and change them later in Inventory.",
                "Review Selling Prices",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (openPriceReview != DialogResult.Yes)
                return;

            using (Form dlg = new Form())
            {
                dlg.Text = "Set Selling Prices";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ClientSize = new System.Drawing.Size(780, 430);

                Label lblHint = new Label
                {
                    Left = 14,
                    Top = 12,
                    Width = 750,
                    Height = 32,
                    Text = "Selling Price is the customer-facing price. Cost Price is shown for reference. Only products received in this delivery are listed."
                };

                var table = new DataTable();
                table.Columns.Add("ItemID", typeof(int));
                table.Columns.Add("Product", typeof(string));
                table.Columns.Add("QtyReceivedNow", typeof(int));
                table.Columns.Add("CostPrice", typeof(decimal));
                table.Columns.Add("OriginalCashPrice", typeof(decimal));
                table.Columns.Add("CashPrice", typeof(decimal));

                foreach (var item in items)
                    table.Rows.Add(item.ItemID, item.UnitName, item.QuantityReceivedNow, item.CostPrice, item.CashPrice, item.CashPrice);

                DataGridView grid = new DataGridView
                {
                    Left = 14,
                    Top = 50,
                    Width = 750,
                    Height = 245,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    AutoGenerateColumns = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
                };

                DataGridViewTextBoxColumn itemIdColumn = new DataGridViewTextBoxColumn
                {
                    Name = "ItemID",
                    DataPropertyName = "ItemID",
                    Visible = false
                };
                DataGridViewTextBoxColumn productColumn = new DataGridViewTextBoxColumn
                {
                    Name = "Product",
                    DataPropertyName = "Product",
                    HeaderText = "Product",
                    ReadOnly = true
                };
                DataGridViewTextBoxColumn quantityColumn = new DataGridViewTextBoxColumn
                {
                    Name = "QtyReceivedNow",
                    DataPropertyName = "QtyReceivedNow",
                    HeaderText = "Qty Received",
                    ReadOnly = true
                };
                DataGridViewTextBoxColumn costPriceColumn = new DataGridViewTextBoxColumn
                {
                    Name = "CostPrice",
                    DataPropertyName = "CostPrice",
                    HeaderText = "Cost Price (₱)",
                    ReadOnly = true
                };
                costPriceColumn.DefaultCellStyle.Format = "N2";
                DataGridViewTextBoxColumn cashPriceColumn = new DataGridViewTextBoxColumn
                {
                    Name = "CashPrice",
                    DataPropertyName = "CashPrice",
                    HeaderText = "Selling Price (₱)",
                    ReadOnly = true
                };
                cashPriceColumn.DefaultCellStyle.Format = "N2";

                grid.Columns.AddRange(new DataGridViewColumn[]
                {
                    itemIdColumn, productColumn, quantityColumn, costPriceColumn, cashPriceColumn
                });
                grid.DataSource = table;

                Label lblOurCashPrice = new Label
                {
                    Left = 14,
                    Top = 318,
                    Width = 130,
                    Height = 22,
                    Text = "Selling Price (₱):"
                };
                TextBox txtOurCashPrice = new TextBox
                {
                    Left = 145,
                    Top = 314,
                    Width = 165,
                    Height = 24
                };
                Button btnApplyCashPrice = new Button
                {
                    Text = "Apply to Selected Product",
                    Width = 180,
                    Height = 28,
                    Left = 325,
                    Top = 312
                };
                Label lblPriceStatus = new Label
                {
                    Left = 14,
                    Top = 348,
                    Width = 750,
                    Height = 18,
                    Text = "Select a product, enter the price, then click Apply before selecting another."
                };

                grid.SelectionChanged += (s, e) =>
                {
                    if (grid.CurrentRow != null && grid.CurrentRow.Cells["CashPrice"].Value != null)
                        txtOurCashPrice.Text = Convert.ToDecimal(grid.CurrentRow.Cells["CashPrice"].Value).ToString("N2");
                };
                if (grid.Rows.Count > 0)
                {
                    grid.CurrentCell = grid.Rows[0].Cells["Product"];
                    grid.Rows[0].Selected = true;
                    txtOurCashPrice.Text = Convert.ToDecimal(grid.Rows[0].Cells["CashPrice"].Value).ToString("N2");
                }

                Func<bool> applySelectedCashPrice = () =>
                {
                    if (grid.CurrentRow == null || !(grid.CurrentRow.DataBoundItem is DataRowView selectedRow))
                    {
                        MessageBox.Show("Select a product before applying its cash price.", "Select Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (!decimal.TryParse(txtOurCashPrice.Text.Trim(), out decimal cashPrice) || cashPrice <= 0m)
                    {
                        MessageBox.Show("Enter a selling price greater than zero.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtOurCashPrice.Focus();
                        return false;
                    }

                    selectedRow.Row["CashPrice"] = cashPrice;
                    txtOurCashPrice.Text = cashPrice.ToString("N2");
                    string productName = selectedRow.Row["Product"].ToString();
                    lblPriceStatus.Text = $"Selling price for {productName} is ready to save.";
                    return true;
                };
                btnApplyCashPrice.Click += (s, e) => applySelectedCashPrice();

                Button btnSave = new Button
                {
                    Text = "Save Prices",
                    Width = 120,
                    Height = 32,
                    Left = 630,
                    Top = 380,
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right
                };
                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Width = 90,
                    Height = 32,
                    Left = 530,
                    Top = 380,
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    DialogResult = DialogResult.Cancel
                };

                btnSave.Click += (s, e) =>
                {
                    try
                    {
                        if (!UserSession.IsAdmin)
                        {
                            MessageBox.Show("Only administrators can set or approve Selling Prices.", "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (!applySelectedCashPrice())
                            return;

                        var updates = new System.Collections.Generic.List<CashPriceUpdate>();
                        foreach (DataRow row in table.Rows)
                        {
                            if (!decimal.TryParse(row["CashPrice"]?.ToString(), out decimal cashPrice) || cashPrice <= 0m)
                            {
                                MessageBox.Show("Enter a selling price greater than zero for every listed product.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            updates.Add(new CashPriceUpdate
                            {
                                ItemID = Convert.ToInt32(row["ItemID"]),
                                UnitName = row["Product"].ToString(),
                                CostPrice = Convert.ToDecimal(row["CostPrice"]),
                                OriginalCashPrice = Convert.ToDecimal(row["OriginalCashPrice"]),
                                CashPrice = cashPrice
                            });
                        }

                        bool priceAtOrBelowCost = false;
                        foreach (var update in updates)
                        {
                            if (update.CashPrice <= update.CostPrice)
                            {
                                priceAtOrBelowCost = true;
                                break;
                            }
                        }
                        if (priceAtOrBelowCost && MessageBox.Show(
                            "One or more selling prices are equal to or below cost. Save them anyway?",
                            "Price Below Cost",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning) != DialogResult.Yes)
                            return;

                        using (SqlConnection conn = DatabaseHelper.GetConnection())
                        {
                            conn.Open();
                            using (SqlTransaction trans = conn.BeginTransaction())
                            {
                                try
                                {
                                    foreach (var update in updates)
                                    {
                                        using (SqlCommand cmd = new SqlCommand(@"UPDATE Inventory
                                                                                 SET CashPrice = @CashPrice,
                                                                                     IsSellingPriceApproved = 1
                                                                                 WHERE ItemID = @ItemID
                                                                                   AND IsSellingPriceApproved = 0", conn, trans))
                                        {
                                            cmd.Parameters.AddWithValue("@CashPrice", update.CashPrice);
                                            cmd.Parameters.AddWithValue("@ItemID", update.ItemID);
                                            if (cmd.ExecuteNonQuery() != 1)
                                                throw new InvalidOperationException($"Could not approve the Selling Price for {update.UnitName}; refresh Inventory and try again.");
                                        }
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

                        foreach (var update in updates)
                        {
                            DatabaseHelper.LogAudit(
                                "APPROVE_INVENTORY_SELLING_PRICE",
                                "Inventory",
                                update.ItemID.ToString(),
                                $"Selling Price changed from ₱{update.OriginalCashPrice:N2} to ₱{update.CashPrice:N2} and approved by {UserSession.Username} at {DateTime.Now:yyyy-MM-dd HH:mm:ss} after goods receipt");
                        }

                        MessageBox.Show("Selling prices have been saved.", "Prices Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to save selling prices: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.Add(lblHint);
                dlg.Controls.Add(grid);
                dlg.Controls.Add(lblOurCashPrice);
                dlg.Controls.Add(txtOurCashPrice);
                dlg.Controls.Add(btnApplyCashPrice);
                dlg.Controls.Add(lblPriceStatus);
                dlg.Controls.Add(btnCancel);
                dlg.Controls.Add(btnSave);
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;
                dlg.ShowDialog(this);
            }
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
                dlg.ClientSize = new System.Drawing.Size(560, 152 + listHeight);

                Label lblHeader = new Label();
                lblHeader.Left = 16;
                lblHeader.Top = 10;
                lblHeader.Width = 528;
                lblHeader.Height = 22;
                lblHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                lblHeader.Text = currentStatus == "Back Order" ? $"{poNumber}  (Back Order)" : poNumber;

                Label lblHint = new Label();
                lblHint.Left = 16;
                lblHint.Top = 34;
                lblHint.Width = 528;
                lblHint.Height = 18;
                lblHint.ForeColor = System.Drawing.Color.DimGray;
                lblHint.Text = "Input quantity received. If received is less than ordered, the PO is marked as Back Order.";

                Label lblColUnit = new Label { Left = 16, Top = 58, Width = 250, Height = 18, Text = "AC Unit", Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColOrd = new Label { Left = 272, Top = 58, Width = 60, Height = 18, Text = "Ordered", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColPrev = new Label { Left = 338, Top = 58, Width = 65, Height = 18, Text = "Prev.", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColNow = new Label { Left = 414, Top = 58, Width = 120, Height = 18, Text = "Qty Received Now", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };

                Panel pnlRows = new Panel();
                pnlRows.Left = 12;
                pnlRows.Top = 86;
                pnlRows.Width = 536;
                pnlRows.Height = listHeight;
                pnlRows.AutoScroll = true;
                pnlRows.BorderStyle = BorderStyle.FixedSingle;

                Label lblPreview = new Label();
                lblPreview.Left = 16;
                lblPreview.Top = 96 + listHeight;
                lblPreview.Width = 300;
                lblPreview.Height = 36;
                lblPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

                Button btnConfirm = new Button();
                btnConfirm.Text = "Confirm Delivery";
                btnConfirm.Width = 135;
                btnConfirm.Height = 30;
                btnConfirm.Top = 98 + listHeight;
                btnConfirm.Left = 313;

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Width = 90;
                btnCancel.Height = 30;
                btnCancel.Top = 98 + listHeight;
                btnCancel.Left = 454;
                btnCancel.DialogResult = DialogResult.Cancel;

                var inputs = new System.Collections.Generic.List<(DeliveryLineItem Item, NumericUpDown Nud)>();

                Action updatePreview = () =>
                {
                    int totalOrdered = 0;
                    int totalAfter = 0;
                    int totalNow = 0;
                    foreach (var item in items)
                    {
                        totalOrdered += item.QuantityOrdered;
                        totalAfter += item.PreviouslyReceived;
                    }
                    foreach (var pair in inputs)
                    {
                        int now = (int)pair.Nud.Value;
                        totalNow += now;
                        totalAfter += now;
                    }

                    if (totalNow <= 0)
                    {
                        lblPreview.ForeColor = System.Drawing.Color.Firebrick;
                        lblPreview.Text = "Enter at least 1 unit received.";
                    }
                    else if (totalAfter < totalOrdered)
                    {
                        lblPreview.ForeColor = System.Drawing.Color.DarkOrange;
                        lblPreview.Text = $"Note: Back Order ({totalOrdered - totalAfter} unit(s) remaining)";
                    }
                    else
                    {
                        lblPreview.ForeColor = System.Drawing.Color.ForestGreen;
                        lblPreview.Text = "Status: Received (Full Delivery)";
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
                        Width = 248,
                        Height = 22,
                        AutoEllipsis = true,
                        Text = item.UnitName
                    };
                    Label lblOrd = new Label
                    {
                        Left = 260,
                        Top = y + 4,
                        Width = 56,
                        Height = 22,
                        TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                        Text = item.QuantityOrdered.ToString()
                    };
                    Label lblPrev = new Label
                    {
                        Left = 324,
                        Top = y + 4,
                        Width = 60,
                        Height = 22,
                        TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                        Text = item.PreviouslyReceived.ToString()
                    };

                    NumericUpDown nud = new NumericUpDown
                    {
                        Left = 412,
                        Top = y + 1,
                        Width = 100,
                        Minimum = 0,
                        Maximum = item.Remaining,
                        Value = item.Remaining,
                        Enabled = item.Remaining > 0
                    };
                    nud.ValueChanged += (s, e) => updatePreview();

                    if (item.Remaining > 0 && firstEditable == null)
                        firstEditable = nud;

                    pnlRows.Controls.Add(lblUnit);
                    pnlRows.Controls.Add(lblOrd);
                    pnlRows.Controls.Add(lblPrev);
                    pnlRows.Controls.Add(nud);
                    inputs.Add((item, nud));

                    y += rowHeight;
                }

                updatePreview();

                btnConfirm.Click += (s, e) =>
                {
                    int sumNow = 0;
                    foreach (var pair in inputs)
                    {
                        int val = (int)pair.Nud.Value;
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

            int defaultThreshold = DatabaseHelper.GetDefaultLowStockThreshold();
            string insertInv = @"INSERT INTO Inventory
                                 (Brand, Model, UnitType, Horsepower, InverterStatus, SerialNumber, StockQty, CostPrice, CashPrice, InstallmentPrice, LowStockThreshold, IsSellingPriceApproved)
                                 OUTPUT INSERTED.ItemID
                                 VALUES (@Brand, @Model, @UnitType, @HP, @Inv, @Serial, 0, @Cost, @Cost, @Cost, @Threshold, 0)";
            using (SqlCommand cmdInv = new SqlCommand(insertInv, conn, trans))
            {
                cmdInv.Parameters.AddWithValue("@Brand", brand);
                cmdInv.Parameters.AddWithValue("@Model", model);
                cmdInv.Parameters.AddWithValue("@UnitType", utype);
                cmdInv.Parameters.AddWithValue("@HP", hp);
                cmdInv.Parameters.AddWithValue("@Inv", inverter);
                cmdInv.Parameters.AddWithValue("@Serial", autoSerial);
                cmdInv.Parameters.AddWithValue("@Cost", cost);
                cmdInv.Parameters.AddWithValue("@Threshold", defaultThreshold);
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
                UiStyleHelper.StyleDataGridView(grid);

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
                    if (updatedQty.HasValue)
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
                nudQty.Minimum = 1;
                nudQty.Maximum = Math.Max(100000, currentQty);
                nudQty.Value = Math.Max(1, currentQty);

                Button btnSave = new Button();
                btnSave.Text = "Save";
                btnSave.Width = 90;
                btnSave.Top = 98;
                btnSave.Left = 136;
                btnSave.DialogResult = DialogResult.OK;

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Width = 90;
                btnCancel.Top = 98;
                btnCancel.Left = 234;
                btnCancel.DialogResult = DialogResult.Cancel;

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
                    return (int)nudQty.Value;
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

        private void btnCancelPO_Click(object sender, EventArgs e)
        {
            if (dgvPOs.CurrentRow == null)
            {
                MessageBox.Show("Please select a Purchase Order to cancel.", "Select PO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int poId = Convert.ToInt32(dgvPOs.CurrentRow.Cells["colPOID"].Value);
            string poNumber = dgvPOs.CurrentRow.Cells["colPONumber"].Value?.ToString() ?? $"PO #{poId}";
            string status = dgvPOs.CurrentRow.Cells["colStatus"].Value?.ToString() ?? "";

            if (!status.Equals("Ordered", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Only 'Ordered' Purchase Orders with no received stock can be cancelled (current status: {status}).", "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var reasons = new System.Collections.Generic.List<string>();
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT ReasonText FROM StatusReasons WHERE Category = 'Cancel' AND IsActive = 1 ORDER BY ReasonText", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) reasons.Add(r["ReasonText"].ToString());
                    }
                }
            }
            catch { }

            string chosenReason = null;
            using (Form dlg = new Form())
            {
                dlg.Text = $"Cancel {poNumber}";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = System.Drawing.Color.White;
                dlg.ClientSize = new System.Drawing.Size(430, 150);

                Label lbl = new Label { Text = "Select or enter cancellation reason:", Location = new System.Drawing.Point(16, 16), AutoSize = true };
                ComboBox cmb = new ComboBox { Location = new System.Drawing.Point(16, 44), Width = 398, DropDownStyle = ComboBoxStyle.DropDown };
                foreach (string r in reasons) cmb.Items.Add(r);
                if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;

                Button btnOk = new Button
                {
                    Text = "Cancel PO",
                    Location = new System.Drawing.Point(216, 95),
                    Size = new System.Drawing.Size(110, 32),
                    BackColor = System.Drawing.Color.FromArgb(185, 28, 28),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnOk.FlatAppearance.BorderSize = 0;
                btnOk.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(cmb.Text))
                    {
                        MessageBox.Show("Please specify a cancellation reason.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    chosenReason = cmb.Text.Trim();
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };
                Button btnClose = new Button { Text = "Back", Location = new System.Drawing.Point(334, 95), Size = new System.Drawing.Size(80, 32), DialogResult = DialogResult.Cancel };
                dlg.Controls.AddRange(new Control[] { lbl, cmb, btnOk, btnClose });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnClose;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE PurchaseOrders SET Status = 'Cancelled', Notes = LEFT(ISNULL(Notes + ' ', '') + '[Cancelled: ' + @Reason + ']', 300) WHERE POID = @POID AND Status = 'Ordered'", conn))
                    {
                        cmd.Parameters.AddWithValue("@Reason", chosenReason);
                        cmd.Parameters.AddWithValue("@POID", poId);
                        cmd.ExecuteNonQuery();
                    }
                }

                DatabaseHelper.LogAudit("CANCEL_PO", "PurchaseOrders", poNumber, chosenReason);
                LoadPurchaseOrders();
                MessageBox.Show($"{poNumber} has been cancelled.", "PO Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to cancel PO: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
=======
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
            UiStyleHelper.StyleAllDataGridViews(this);
            if (nudUnitCost.Controls.Count > 0)
                nudUnitCost.Controls[0].Enabled = false;

            try
            {
                DatabaseHelper.EnsureEnterpriseSchema();
                DatabaseHelper.EnsureSupplierBrandsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing procurement data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            InitCart();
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
                          AND   ISNULL(cat.IsActive, 1) = 1
                          AND   cat.Brand IN (
                                    SELECT b.BrandName
                                    FROM SupplierBrands sb
                                    INNER JOIN Brands b ON sb.BrandID = b.BrandID
                                    WHERE sb.SupplierID = @SupplierID AND ISNULL(b.IsActive, 1) = 1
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
                                            poi.QuantityOrdered, poi.QuantityReceived, poi.UnitCost, poi.TotalCost,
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
            public decimal CostPrice { get; set; }
            public decimal CashPrice { get; set; }
            public bool IsSellingPriceApproved { get; set; }
        }

        private sealed class ReceivedPriceItem
        {
            public int ItemID { get; set; }
            public string UnitName { get; set; }
            public int QuantityReceivedNow { get; set; }
            public decimal CostPrice { get; set; }
            public decimal CashPrice { get; set; }
        }

        private sealed class CashPriceUpdate
        {
            public int ItemID { get; set; }
            public string UnitName { get; set; }
            public decimal CostPrice { get; set; }
            public decimal OriginalCashPrice { get; set; }
            public decimal CashPrice { get; set; }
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
                                      poi.QuantityOrdered, poi.QuantityReceived,
                                      ISNULL(inv.CostPrice, 0) AS CostPrice,
                                      ISNULL(inv.CashPrice, 0) AS CashPrice,
                                      ISNULL(inv.IsSellingPriceApproved, 0) AS IsSellingPriceApproved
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
                                        PreviouslyReceived = Convert.ToInt32(r["QuantityReceived"]),
                                        CostPrice = Convert.ToDecimal(r["CostPrice"]),
                                        CashPrice = Convert.ToDecimal(r["CashPrice"]),
                                        IsSellingPriceApproved = Convert.ToBoolean(r["IsSellingPriceApproved"])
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
                                       SUM(CASE WHEN QuantityReceived < QuantityOrdered THEN 1 ELSE 0 END) AS PendingItems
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

                if (isBackOrder)
                {
                    int remaining = totalOrderedAfter - totalReceivedAfter;
                    MessageBox.Show(
                        $"Partial Delivery Recorded (Back Order)!\n\nAdded +{totalQtyNow} unit(s) across {itemsUpdated} item(s) to Inventory Stock.\nTotal Received: {totalReceivedAfter} of {totalOrderedAfter} ({remaining} unit(s) on Back Order).\nPO Status updated to 'Back Order'.",
                        "Back Order Recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        $"Goods Receipt Confirmed!\n\nAdded +{totalQtyNow} unit(s) across {itemsUpdated} item(s) to Inventory Stock.\nPO Status updated to 'Received'.",
                        "Goods Receipt Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadPurchaseOrders();
                var pendingPriceItems = BuildReceivedPriceItems(deliveryItems);
                if (pendingPriceItems.Count > 0)
                {
                    if (UserSession.IsAdmin)
                    {
                        PromptCashPriceUpdate(pendingPriceItems);
                    }
                    else
                    {
                        MessageBox.Show(
                            $"{pendingPriceItems.Count} received product(s) are pending admin Selling Price approval and cannot be sold until approved. An administrator can set the price in Inventory.",
                            "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Goods receipt failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private System.Collections.Generic.List<ReceivedPriceItem> BuildReceivedPriceItems(System.Collections.Generic.List<DeliveryLineItem> deliveryItems)
        {
            var receivedItems = new System.Collections.Generic.List<ReceivedPriceItem>();
            foreach (var item in deliveryItems)
            {
                if (item.QuantityReceivingNow <= 0 || item.IsSellingPriceApproved)
                    continue;

                ReceivedPriceItem existing = receivedItems.Find(x => x.ItemID == item.ItemID);
                if (existing == null)
                {
                    receivedItems.Add(new ReceivedPriceItem
                    {
                        ItemID = item.ItemID,
                        UnitName = item.UnitName,
                        QuantityReceivedNow = item.QuantityReceivingNow,
                        CostPrice = item.CostPrice,
                        CashPrice = item.CashPrice
                    });
                }
                else
                {
                    existing.QuantityReceivedNow += item.QuantityReceivingNow;
                }
            }

            return receivedItems;
        }

        private void PromptCashPriceUpdate(System.Collections.Generic.List<ReceivedPriceItem> items)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Only administrators can set or approve Selling Prices. These products remain unavailable for sale until approved.", "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (items.Count == 0)
                return;

            DialogResult openPriceReview = MessageBox.Show(
                $"Would you like to review the selling price for the {items.Count} product(s) received in this delivery now?\n\nFor new products, the current Selling Price may still equal the supplier Cost Price. You can update prices now or stay in Purchase Orders and change them later in Inventory.",
                "Review Selling Prices",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (openPriceReview != DialogResult.Yes)
                return;

            using (Form dlg = new Form())
            {
                dlg.Text = "Set Selling Prices";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ClientSize = new System.Drawing.Size(780, 430);

                Label lblHint = new Label
                {
                    Left = 14,
                    Top = 12,
                    Width = 750,
                    Height = 32,
                    Text = "Selling Price is the customer-facing price. Cost Price is shown for reference. Only products received in this delivery are listed."
                };

                var table = new DataTable();
                table.Columns.Add("ItemID", typeof(int));
                table.Columns.Add("Product", typeof(string));
                table.Columns.Add("QtyReceivedNow", typeof(int));
                table.Columns.Add("CostPrice", typeof(decimal));
                table.Columns.Add("OriginalCashPrice", typeof(decimal));
                table.Columns.Add("CashPrice", typeof(decimal));

                foreach (var item in items)
                    table.Rows.Add(item.ItemID, item.UnitName, item.QuantityReceivedNow, item.CostPrice, item.CashPrice, item.CashPrice);

                DataGridView grid = new DataGridView
                {
                    Left = 14,
                    Top = 50,
                    Width = 750,
                    Height = 245,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    AutoGenerateColumns = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
                };

                DataGridViewTextBoxColumn itemIdColumn = new DataGridViewTextBoxColumn
                {
                    Name = "ItemID",
                    DataPropertyName = "ItemID",
                    Visible = false
                };
                DataGridViewTextBoxColumn productColumn = new DataGridViewTextBoxColumn
                {
                    Name = "Product",
                    DataPropertyName = "Product",
                    HeaderText = "Product",
                    ReadOnly = true
                };
                DataGridViewTextBoxColumn quantityColumn = new DataGridViewTextBoxColumn
                {
                    Name = "QtyReceivedNow",
                    DataPropertyName = "QtyReceivedNow",
                    HeaderText = "Qty Received",
                    ReadOnly = true
                };
                DataGridViewTextBoxColumn costPriceColumn = new DataGridViewTextBoxColumn
                {
                    Name = "CostPrice",
                    DataPropertyName = "CostPrice",
                    HeaderText = "Cost Price (₱)",
                    ReadOnly = true
                };
                costPriceColumn.DefaultCellStyle.Format = "N2";
                DataGridViewTextBoxColumn cashPriceColumn = new DataGridViewTextBoxColumn
                {
                    Name = "CashPrice",
                    DataPropertyName = "CashPrice",
                    HeaderText = "Selling Price (₱)",
                    ReadOnly = true
                };
                cashPriceColumn.DefaultCellStyle.Format = "N2";

                grid.Columns.AddRange(new DataGridViewColumn[]
                {
                    itemIdColumn, productColumn, quantityColumn, costPriceColumn, cashPriceColumn
                });
                grid.DataSource = table;

                Label lblOurCashPrice = new Label
                {
                    Left = 14,
                    Top = 318,
                    Width = 130,
                    Height = 22,
                    Text = "Selling Price (₱):"
                };
                TextBox txtOurCashPrice = new TextBox
                {
                    Left = 145,
                    Top = 314,
                    Width = 165,
                    Height = 24
                };
                Button btnApplyCashPrice = new Button
                {
                    Text = "Apply to Selected Product",
                    Width = 180,
                    Height = 28,
                    Left = 325,
                    Top = 312
                };
                Label lblPriceStatus = new Label
                {
                    Left = 14,
                    Top = 348,
                    Width = 750,
                    Height = 18,
                    Text = "Select a product, enter the price, then click Apply before selecting another."
                };

                grid.SelectionChanged += (s, e) =>
                {
                    if (grid.CurrentRow != null && grid.CurrentRow.Cells["CashPrice"].Value != null)
                        txtOurCashPrice.Text = Convert.ToDecimal(grid.CurrentRow.Cells["CashPrice"].Value).ToString("N2");
                };
                if (grid.Rows.Count > 0)
                {
                    grid.CurrentCell = grid.Rows[0].Cells["Product"];
                    grid.Rows[0].Selected = true;
                    txtOurCashPrice.Text = Convert.ToDecimal(grid.Rows[0].Cells["CashPrice"].Value).ToString("N2");
                }

                Func<bool> applySelectedCashPrice = () =>
                {
                    if (grid.CurrentRow == null || !(grid.CurrentRow.DataBoundItem is DataRowView selectedRow))
                    {
                        MessageBox.Show("Select a product before applying its cash price.", "Select Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (!decimal.TryParse(txtOurCashPrice.Text.Trim(), out decimal cashPrice) || cashPrice <= 0m)
                    {
                        MessageBox.Show("Enter a selling price greater than zero.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtOurCashPrice.Focus();
                        return false;
                    }

                    selectedRow.Row["CashPrice"] = cashPrice;
                    txtOurCashPrice.Text = cashPrice.ToString("N2");
                    string productName = selectedRow.Row["Product"].ToString();
                    lblPriceStatus.Text = $"Selling price for {productName} is ready to save.";
                    return true;
                };
                btnApplyCashPrice.Click += (s, e) => applySelectedCashPrice();

                Button btnSave = new Button
                {
                    Text = "Save Prices",
                    Width = 120,
                    Height = 32,
                    Left = 630,
                    Top = 380,
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right
                };
                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Width = 90,
                    Height = 32,
                    Left = 530,
                    Top = 380,
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    DialogResult = DialogResult.Cancel
                };

                btnSave.Click += (s, e) =>
                {
                    try
                    {
                        if (!UserSession.IsAdmin)
                        {
                            MessageBox.Show("Only administrators can set or approve Selling Prices.", "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (!applySelectedCashPrice())
                            return;

                        var updates = new System.Collections.Generic.List<CashPriceUpdate>();
                        foreach (DataRow row in table.Rows)
                        {
                            if (!decimal.TryParse(row["CashPrice"]?.ToString(), out decimal cashPrice) || cashPrice <= 0m)
                            {
                                MessageBox.Show("Enter a selling price greater than zero for every listed product.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            updates.Add(new CashPriceUpdate
                            {
                                ItemID = Convert.ToInt32(row["ItemID"]),
                                UnitName = row["Product"].ToString(),
                                CostPrice = Convert.ToDecimal(row["CostPrice"]),
                                OriginalCashPrice = Convert.ToDecimal(row["OriginalCashPrice"]),
                                CashPrice = cashPrice
                            });
                        }

                        bool priceAtOrBelowCost = false;
                        foreach (var update in updates)
                        {
                            if (update.CashPrice <= update.CostPrice)
                            {
                                priceAtOrBelowCost = true;
                                break;
                            }
                        }
                        if (priceAtOrBelowCost && MessageBox.Show(
                            "One or more selling prices are equal to or below cost. Save them anyway?",
                            "Price Below Cost",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning) != DialogResult.Yes)
                            return;

                        using (SqlConnection conn = DatabaseHelper.GetConnection())
                        {
                            conn.Open();
                            using (SqlTransaction trans = conn.BeginTransaction())
                            {
                                try
                                {
                                    foreach (var update in updates)
                                    {
                                        using (SqlCommand cmd = new SqlCommand(@"UPDATE Inventory
                                                                                 SET CashPrice = @CashPrice,
                                                                                     IsSellingPriceApproved = 1
                                                                                 WHERE ItemID = @ItemID
                                                                                   AND IsSellingPriceApproved = 0", conn, trans))
                                        {
                                            cmd.Parameters.AddWithValue("@CashPrice", update.CashPrice);
                                            cmd.Parameters.AddWithValue("@ItemID", update.ItemID);
                                            if (cmd.ExecuteNonQuery() != 1)
                                                throw new InvalidOperationException($"Could not approve the Selling Price for {update.UnitName}; refresh Inventory and try again.");
                                        }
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

                        foreach (var update in updates)
                        {
                            DatabaseHelper.LogAudit(
                                "APPROVE_INVENTORY_SELLING_PRICE",
                                "Inventory",
                                update.ItemID.ToString(),
                                $"Selling Price changed from ₱{update.OriginalCashPrice:N2} to ₱{update.CashPrice:N2} and approved by {UserSession.Username} at {DateTime.Now:yyyy-MM-dd HH:mm:ss} after goods receipt");
                        }

                        MessageBox.Show("Selling prices have been saved.", "Prices Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to save selling prices: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.Add(lblHint);
                dlg.Controls.Add(grid);
                dlg.Controls.Add(lblOurCashPrice);
                dlg.Controls.Add(txtOurCashPrice);
                dlg.Controls.Add(btnApplyCashPrice);
                dlg.Controls.Add(lblPriceStatus);
                dlg.Controls.Add(btnCancel);
                dlg.Controls.Add(btnSave);
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;
                dlg.ShowDialog(this);
            }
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
                dlg.ClientSize = new System.Drawing.Size(560, 152 + listHeight);

                Label lblHeader = new Label();
                lblHeader.Left = 16;
                lblHeader.Top = 10;
                lblHeader.Width = 528;
                lblHeader.Height = 22;
                lblHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                lblHeader.Text = currentStatus == "Back Order" ? $"{poNumber}  (Back Order)" : poNumber;

                Label lblHint = new Label();
                lblHint.Left = 16;
                lblHint.Top = 34;
                lblHint.Width = 528;
                lblHint.Height = 18;
                lblHint.ForeColor = System.Drawing.Color.DimGray;
                lblHint.Text = "Input quantity received. If received is less than ordered, the PO is marked as Back Order.";

                Label lblColUnit = new Label { Left = 16, Top = 58, Width = 250, Height = 18, Text = "AC Unit", Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColOrd = new Label { Left = 272, Top = 58, Width = 60, Height = 18, Text = "Ordered", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColPrev = new Label { Left = 338, Top = 58, Width = 65, Height = 18, Text = "Prev.", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };
                Label lblColNow = new Label { Left = 414, Top = 58, Width = 120, Height = 18, Text = "Qty Received Now", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold) };

                Panel pnlRows = new Panel();
                pnlRows.Left = 12;
                pnlRows.Top = 86;
                pnlRows.Width = 536;
                pnlRows.Height = listHeight;
                pnlRows.AutoScroll = true;
                pnlRows.BorderStyle = BorderStyle.FixedSingle;

                Label lblPreview = new Label();
                lblPreview.Left = 16;
                lblPreview.Top = 96 + listHeight;
                lblPreview.Width = 300;
                lblPreview.Height = 36;
                lblPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

                Button btnConfirm = new Button();
                btnConfirm.Text = "Confirm Delivery";
                btnConfirm.Width = 135;
                btnConfirm.Height = 30;
                btnConfirm.Top = 98 + listHeight;
                btnConfirm.Left = 313;

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Width = 90;
                btnCancel.Height = 30;
                btnCancel.Top = 98 + listHeight;
                btnCancel.Left = 454;
                btnCancel.DialogResult = DialogResult.Cancel;

                var inputs = new System.Collections.Generic.List<(DeliveryLineItem Item, NumericUpDown Nud)>();

                Action updatePreview = () =>
                {
                    int totalOrdered = 0;
                    int totalAfter = 0;
                    int totalNow = 0;
                    foreach (var item in items)
                    {
                        totalOrdered += item.QuantityOrdered;
                        totalAfter += item.PreviouslyReceived;
                    }
                    foreach (var pair in inputs)
                    {
                        int now = (int)pair.Nud.Value;
                        totalNow += now;
                        totalAfter += now;
                    }

                    if (totalNow <= 0)
                    {
                        lblPreview.ForeColor = System.Drawing.Color.Firebrick;
                        lblPreview.Text = "Enter at least 1 unit received.";
                    }
                    else if (totalAfter < totalOrdered)
                    {
                        lblPreview.ForeColor = System.Drawing.Color.DarkOrange;
                        lblPreview.Text = $"Note: Back Order ({totalOrdered - totalAfter} unit(s) remaining)";
                    }
                    else
                    {
                        lblPreview.ForeColor = System.Drawing.Color.ForestGreen;
                        lblPreview.Text = "Status: Received (Full Delivery)";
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
                        Width = 248,
                        Height = 22,
                        AutoEllipsis = true,
                        Text = item.UnitName
                    };
                    Label lblOrd = new Label
                    {
                        Left = 260,
                        Top = y + 4,
                        Width = 56,
                        Height = 22,
                        TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                        Text = item.QuantityOrdered.ToString()
                    };
                    Label lblPrev = new Label
                    {
                        Left = 324,
                        Top = y + 4,
                        Width = 60,
                        Height = 22,
                        TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                        Text = item.PreviouslyReceived.ToString()
                    };

                    NumericUpDown nud = new NumericUpDown
                    {
                        Left = 412,
                        Top = y + 1,
                        Width = 100,
                        Minimum = 0,
                        Maximum = item.Remaining,
                        Value = item.Remaining,
                        Enabled = item.Remaining > 0
                    };
                    nud.ValueChanged += (s, e) => updatePreview();

                    if (item.Remaining > 0 && firstEditable == null)
                        firstEditable = nud;

                    pnlRows.Controls.Add(lblUnit);
                    pnlRows.Controls.Add(lblOrd);
                    pnlRows.Controls.Add(lblPrev);
                    pnlRows.Controls.Add(nud);
                    inputs.Add((item, nud));

                    y += rowHeight;
                }

                updatePreview();

                btnConfirm.Click += (s, e) =>
                {
                    int sumNow = 0;
                    foreach (var pair in inputs)
                    {
                        int val = (int)pair.Nud.Value;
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

            int defaultThreshold = DatabaseHelper.GetDefaultLowStockThreshold();
            string insertInv = @"INSERT INTO Inventory
                                 (Brand, Model, UnitType, Horsepower, InverterStatus, SerialNumber, StockQty, CostPrice, CashPrice, InstallmentPrice, LowStockThreshold, IsSellingPriceApproved)
                                 OUTPUT INSERTED.ItemID
                                 VALUES (@Brand, @Model, @UnitType, @HP, @Inv, @Serial, 0, @Cost, @Cost, @Cost, @Threshold, 0)";
            using (SqlCommand cmdInv = new SqlCommand(insertInv, conn, trans))
            {
                cmdInv.Parameters.AddWithValue("@Brand", brand);
                cmdInv.Parameters.AddWithValue("@Model", model);
                cmdInv.Parameters.AddWithValue("@UnitType", utype);
                cmdInv.Parameters.AddWithValue("@HP", hp);
                cmdInv.Parameters.AddWithValue("@Inv", inverter);
                cmdInv.Parameters.AddWithValue("@Serial", autoSerial);
                cmdInv.Parameters.AddWithValue("@Cost", cost);
                cmdInv.Parameters.AddWithValue("@Threshold", defaultThreshold);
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
                UiStyleHelper.StyleDataGridView(grid);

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
                    if (updatedQty.HasValue)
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
                nudQty.Minimum = 1;
                nudQty.Maximum = Math.Max(100000, currentQty);
                nudQty.Value = Math.Max(1, currentQty);

                Button btnSave = new Button();
                btnSave.Text = "Save";
                btnSave.Width = 90;
                btnSave.Top = 98;
                btnSave.Left = 136;
                btnSave.DialogResult = DialogResult.OK;

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Width = 90;
                btnCancel.Top = 98;
                btnCancel.Left = 234;
                btnCancel.DialogResult = DialogResult.Cancel;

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
                    return (int)nudQty.Value;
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

        private void btnCancelPO_Click(object sender, EventArgs e)
        {
            if (dgvPOs.CurrentRow == null)
            {
                MessageBox.Show("Please select a Purchase Order to cancel.", "Select PO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int poId = Convert.ToInt32(dgvPOs.CurrentRow.Cells["colPOID"].Value);
            string poNumber = dgvPOs.CurrentRow.Cells["colPONumber"].Value?.ToString() ?? $"PO #{poId}";
            string status = dgvPOs.CurrentRow.Cells["colStatus"].Value?.ToString() ?? "";

            if (!status.Equals("Ordered", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Only 'Ordered' Purchase Orders with no received stock can be cancelled (current status: {status}).", "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var reasons = new System.Collections.Generic.List<string>();
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT ReasonText FROM StatusReasons WHERE Category = 'Cancel' AND IsActive = 1 ORDER BY ReasonText", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) reasons.Add(r["ReasonText"].ToString());
                    }
                }
            }
            catch { }

            string chosenReason = null;
            using (Form dlg = new Form())
            {
                dlg.Text = $"Cancel {poNumber}";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = System.Drawing.Color.White;
                dlg.ClientSize = new System.Drawing.Size(430, 150);

                Label lbl = new Label { Text = "Select or enter cancellation reason:", Location = new System.Drawing.Point(16, 16), AutoSize = true };
                ComboBox cmb = new ComboBox { Location = new System.Drawing.Point(16, 44), Width = 398, DropDownStyle = ComboBoxStyle.DropDown };
                foreach (string r in reasons) cmb.Items.Add(r);
                if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;

                Button btnOk = new Button
                {
                    Text = "Cancel PO",
                    Location = new System.Drawing.Point(216, 95),
                    Size = new System.Drawing.Size(110, 32),
                    BackColor = System.Drawing.Color.FromArgb(185, 28, 28),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnOk.FlatAppearance.BorderSize = 0;
                btnOk.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(cmb.Text))
                    {
                        MessageBox.Show("Please specify a cancellation reason.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    chosenReason = cmb.Text.Trim();
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };
                Button btnClose = new Button { Text = "Back", Location = new System.Drawing.Point(334, 95), Size = new System.Drawing.Size(80, 32), DialogResult = DialogResult.Cancel };
                dlg.Controls.AddRange(new Control[] { lbl, cmb, btnOk, btnClose });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnClose;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE PurchaseOrders SET Status = 'Cancelled', Notes = LEFT(ISNULL(Notes + ' ', '') + '[Cancelled: ' + @Reason + ']', 300) WHERE POID = @POID AND Status = 'Ordered'", conn))
                    {
                        cmd.Parameters.AddWithValue("@Reason", chosenReason);
                        cmd.Parameters.AddWithValue("@POID", poId);
                        cmd.ExecuteNonQuery();
                    }
                }

                DatabaseHelper.LogAudit("CANCEL_PO", "PurchaseOrders", poNumber, chosenReason);
                LoadPurchaseOrders();
                MessageBox.Show($"{poNumber} has been cancelled.", "PO Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to cancel PO: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
