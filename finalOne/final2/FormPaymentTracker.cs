<<<<<<< HEAD
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace test1
{
    public partial class FormPaymentTracker : Form
    {
        private int selectedContractId = 0;
        private decimal currentTotalAmount = 0m;
        private decimal currentRemainingBalance = 0m;

        public FormPaymentTracker()
        {
            InitializeComponent();
        }

        private void FormPaymentTracker_Load(object sender, EventArgs e)
        {
            UiStyleHelper.StyleAllDataGridViews(this);
            lblPaidTag.Text = "Paid To Date:";
            try
            {
                DatabaseHelper.RefreshDelinquencyStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh overdue schedules: " + ex.Message, "Delinquency Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dgvContractsList.AutoGenerateColumns = false;
            dgvInstallmentSchedule.AutoGenerateColumns = false;

            if (cmbStatusFilter.Items.Count > 0) cmbStatusFilter.SelectedIndex = 0;
            LoadPaymentMethods(); // Load from DB instead of hardcoded

            // Wire up method change to toggle Receipt/Ref# field
            cmbPaymentMethod.SelectedIndexChanged += cmbPaymentMethod_SelectedIndexChanged;

            colContractID.DataPropertyName = "ContractID";
            colCustomer.DataPropertyName = "CustomerName";
            colContact.DataPropertyName = "ContactNumber";
            colUnitPurchased.DataPropertyName = "UnitPurchased";
            colTotalAmount.DataPropertyName = "TotalAmount";
            colBalanceLeft.DataPropertyName = "RemainingBalance";
            colNextDue.DataPropertyName = "NextDueDate";

            colTotalAmount.DefaultCellStyle.Format = "₱#,##0.00";
            colBalanceLeft.DefaultCellStyle.Format = "₱#,##0.00";

            colMonth.DataPropertyName = "MonthNumber";
            colDueDate.DataPropertyName = "DueDate";
            colAmountDue.DataPropertyName = "AmountDue";
            colPenaltyAmount.DataPropertyName = "PenaltyAmount";
            colAmountPaid.DataPropertyName = "AmountPaid";
            colDatePaid.DataPropertyName = "DatePaid";
            colStatus.DataPropertyName = "Status";
            colRemarks.DataPropertyName = "Remarks";

            colAmountDue.DefaultCellStyle.Format = "₱#,##0.00";
            colPenaltyAmount.DefaultCellStyle.Format = "₱#,##0.00";
            colAmountPaid.DefaultCellStyle.Format = "₱#,##0.00";

            LoadPaymentMethods();
            cmbPaymentMethod_SelectedIndexChanged(null, null); // Set initial ref field state

            LoadContracts();
        }

        // ── Load payment methods from DB (falls back to defaults if table missing) ──
        private void LoadPaymentMethods()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string saved = cmbPaymentMethod.SelectedItem?.ToString();
                    cmbPaymentMethod.Items.Clear();

                    SqlDataAdapter da = new SqlDataAdapter("SELECT MethodName FROM PaymentMethods WHERE IsActive = 1 ORDER BY MethodID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                            cmbPaymentMethod.Items.Add(row["MethodName"].ToString());
                    }
                    else
                    {
                        // Fallback defaults
                        cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Check" });
                    }

                    // Restore selection or default to Cash
                    int idx = cmbPaymentMethod.Items.IndexOf(saved ?? "Cash");
                    cmbPaymentMethod.SelectedIndex = idx >= 0 ? idx : 0;
                }
            }
            catch
            {
                // If PaymentMethods table doesn't exist yet, use defaults
                if (cmbPaymentMethod.Items.Count == 0)
                    cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Check" });
                if (cmbPaymentMethod.SelectedIndex < 0) cmbPaymentMethod.SelectedIndex = 0;
            }
        }

        // ── Disable Receipt Ref # for Cash (auto-generated) and enable for other methods ──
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

        public void LoadContracts()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string filterStatus = cmbStatusFilter.SelectedItem != null ? cmbStatusFilter.SelectedItem.ToString() : "All Accounts";
                    string search = txtSearchContract.Text.Trim();

                    string query = @"SELECT c.ContractID, 
                                            cust.FullName AS CustomerName, 
                                            cust.ContactNumber, 
                                            inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS UnitPurchased, 
                                            c.TotalAmount,
                                            COALESCE((SELECT SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                                     THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid
                                                                     ELSE 0 END)
                                                      FROM InstallmentSchedule s
                                                      WHERE s.ContractID = c.ContractID AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')), c.RemainingBalance) AS RemainingBalance,
                                            (SELECT MIN(DueDate) FROM InstallmentSchedule s WHERE s.ContractID = c.ContractID AND s.Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')) AS NextDueDate,
                                            c.ContractStatus
                                     FROM SalesContracts c
                                     INNER JOIN Customers cust ON c.CustomerID = cust.CustomerID
                                     INNER JOIN Inventory inv ON c.ItemID = inv.ItemID
                                     WHERE 1=1";

                    if (filterStatus == "Active Only")
                    {
                        query += " AND c.ContractStatus IN ('Active', 'Active - Delinquent')";
                    }
                    else if (filterStatus == "Fully Paid")
                    {
                        query += " AND c.ContractStatus = 'Completed'";
                    }

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += " AND (cust.FullName LIKE @search OR CAST(c.ContractID AS NVARCHAR) LIKE @search OR cust.ContactNumber LIKE @search)";
                    }

                    query += " ORDER BY c.ContractID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                            cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvContractsList.DataSource = dt;

                        if (selectedContractId > 0)
                        {
                            foreach (DataGridViewRow row in dgvContractsList.Rows)
                            {
                                if (row.Cells["colContractID"].Value != null &&
                                    Convert.ToInt32(row.Cells["colContractID"].Value) == selectedContractId)
                                {
                                    dgvContractsList.ClearSelection();
                                    row.Selected = true;
                                    dgvContractsList.CurrentCell = row.Cells[0];
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading contracts: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvContractsList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvContractsList.CurrentRow == null) return;

            try
            {
                DataGridViewRow row = dgvContractsList.CurrentRow;
                selectedContractId = Convert.ToInt32(row.Cells["colContractID"].Value);
                lblCustNameDisplay.Text = row.Cells["colCustomer"].Value?.ToString() ?? "";
                lblUnitDisplay.Text = row.Cells["colUnitPurchased"].Value?.ToString() ?? "";

                currentTotalAmount = Convert.ToDecimal(row.Cells["colTotalAmount"].Value);
                currentRemainingBalance = Convert.ToDecimal(row.Cells["colBalanceLeft"].Value);
                UpdateAccountSummaryLabels();

                LoadInstallmentSchedule(selectedContractId);
            }
            catch
            {
            }
        }

        private void UpdateAccountSummaryLabels()
        {
            decimal totalPaid = currentTotalAmount - currentRemainingBalance;
            lblTotalDisplay.Text = "₱" + currentTotalAmount.ToString("N2");
            lblPaidDisplay.Text = "₱" + totalPaid.ToString("N2");
            lblBalanceDisplay.Text = "₱" + currentRemainingBalance.ToString("N2");
        }

        private void LoadInstallmentSchedule(int contractId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT ScheduleID, MonthNumber, DueDate, AmountDue, PenaltyAmount, AmountPaid, DatePaid, Status, Remarks 
                                     FROM InstallmentSchedule 
                                     WHERE ContractID = @ContractID 
                                     ORDER BY MonthNumber ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ContractID", contractId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvInstallmentSchedule.DataSource = dt;

                        // Recalculate the balance and next payment including penalties already posted to schedules.
                        decimal nextDue = 0m;
                        decimal totalRemaining = 0m;
                        int firstUnpaidIndex = -1;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string st = dt.Rows[i]["Status"].ToString();
                            if (st == "CANCELLED" || st == "WRITTEN OFF" || st == "RESTRUCTURED")
                                continue;

                            decimal due = Convert.ToDecimal(dt.Rows[i]["AmountDue"]) + Convert.ToDecimal(dt.Rows[i]["PenaltyAmount"]);
                            decimal paid = Convert.ToDecimal(dt.Rows[i]["AmountPaid"]);
                            decimal rowRemaining = Math.Max(0m, due - paid);
                            totalRemaining += rowRemaining;
                            if (firstUnpaidIndex == -1 && rowRemaining > 0m)
                            {
                                nextDue = rowRemaining;
                                firstUnpaidIndex = i;
                            }
                        }

                        if (dt.Rows.Count > 0)
                        {
                            currentRemainingBalance = totalRemaining;
                            UpdateAccountSummaryLabels();
                        }

                        if (firstUnpaidIndex >= 0 && firstUnpaidIndex < dgvInstallmentSchedule.Rows.Count)
                        {
                            dgvInstallmentSchedule.ClearSelection();
                            dgvInstallmentSchedule.Rows[firstUnpaidIndex].Selected = true;
                            dgvInstallmentSchedule.CurrentCell = dgvInstallmentSchedule.Rows[firstUnpaidIndex].Cells[0];
                        }

                        nudPaymentAmount.Value = Math.Min(nudPaymentAmount.Maximum, Math.Max(nudPaymentAmount.Minimum, nextDue));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading installment schedule: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (selectedContractId <= 0)
            {
                MessageBox.Show("Please select an active installment contract from the list first.", "Select Contract", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal paymentAmount = nudPaymentAmount.Value;
            if (paymentAmount <= 0)
            {
                MessageBox.Show("Please enter a payment amount greater than zero.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Block over-payment ──
            if (currentRemainingBalance <= 0)
            {
                MessageBox.Show(
                    "This contract is already FULLY PAID.\nNo further payments can be recorded.",
                    "Account Settled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (paymentAmount > currentRemainingBalance)
            {
                DialogResult overPay = MessageBox.Show(
                    string.Format("The amount entered (P{0:N2}) exceeds the remaining balance (P{1:N2}).\n\nDo you want to record P{1:N2} instead (exact remaining balance)?",
                        paymentAmount, currentRemainingBalance),
                    "Amount Exceeds Balance", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (overPay == DialogResult.Yes)
                    paymentAmount = currentRemainingBalance;
                else
                    return;
            }

            string paymentMethod = cmbPaymentMethod.SelectedItem != null ? cmbPaymentMethod.SelectedItem.ToString() : "Cash";
            bool isCash = paymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase);
            string receiptRef = isCash
                ? "CASH-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                : (string.IsNullOrWhiteSpace(txtReceiptRef.Text) ? "REF-" + DateTime.Now.ToString("yyyyMMddHHmmss") : txtReceiptRef.Text.Trim());

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand stateCmd = new SqlCommand("SELECT ContractStatus FROM SalesContracts WITH (UPDLOCK, HOLDLOCK) WHERE ContractID = @ContractID", conn, trans))
                            {
                                stateCmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                                object statusValue = stateCmd.ExecuteScalar();
                                string contractStatus = statusValue == null || statusValue == DBNull.Value ? "" : statusValue.ToString();
                                if (contractStatus != "Active" && contractStatus != "Active - Delinquent")
                                    throw new InvalidOperationException("Payments can only be recorded for active contracts.");
                            }

                            // 1. Fetch all unpaid or partially paid schedules in month order
                            string querySched = @"SELECT ScheduleID, MonthNumber, AmountDue, PenaltyAmount, AmountPaid, Status, DueDate
                                                  FROM InstallmentSchedule
                                                  WHERE ContractID = @ContractID AND Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                                                  ORDER BY MonthNumber ASC";

                            DataTable dtSched = new DataTable();
                            using (SqlCommand cmdSched = new SqlCommand(querySched, conn, trans))
                            {
                                cmdSched.Parameters.AddWithValue("@ContractID", selectedContractId);
                                SqlDataAdapter da = new SqlDataAdapter(cmdSched);
                                da.Fill(dtSched);
                            }

                            decimal remainingToDistribute = paymentAmount;
                            var allocations = new System.Collections.Generic.List<KeyValuePair<int, decimal>>();

                            foreach (DataRow r in dtSched.Rows)
                            {
                                if (remainingToDistribute <= 0) break;

                                int schedId = Convert.ToInt32(r["ScheduleID"]);
                                decimal due = Convert.ToDecimal(r["AmountDue"]);
                                decimal penalty = Convert.ToDecimal(r["PenaltyAmount"]);
                                decimal paid = Convert.ToDecimal(r["AmountPaid"]);
                                decimal balanceForMonth = due + penalty - paid;
                                if (balanceForMonth <= 0m)
                                    throw new InvalidOperationException("An open installment has an inconsistent balance. Refresh the account and resolve the schedule before recording payment.");

                                if (remainingToDistribute >= balanceForMonth)
                                {
                                    string updateSched = @"UPDATE InstallmentSchedule
                                                          SET AmountPaid = AmountDue + PenaltyAmount,
                                                              DatePaid = GETDATE(),
                                                              Status = 'PAID',
                                                              Remarks = 'Fully paid via ' + @Method
                                                          WHERE ScheduleID = @ScheduleID";

                                    using (SqlCommand cmdUp = new SqlCommand(updateSched, conn, trans))
                                    {
                                        cmdUp.Parameters.AddWithValue("@Method", paymentMethod);
                                        cmdUp.Parameters.AddWithValue("@ScheduleID", schedId);
                                        cmdUp.ExecuteNonQuery();
                                    }

                                    allocations.Add(new KeyValuePair<int, decimal>(schedId, balanceForMonth));
                                    remainingToDistribute -= balanceForMonth;
                                }
                                else
                                {
                                    string updateSched = @"UPDATE InstallmentSchedule
                                                          SET AmountPaid = AmountPaid + @Payment,
                                                              DatePaid = GETDATE(),
                                                              Status = CASE WHEN DueDate < CAST(GETDATE() AS DATE) THEN 'OVERDUE' ELSE 'PARTIAL' END,
                                                              Remarks = 'Partial payment received'
                                                          WHERE ScheduleID = @ScheduleID";

                                    using (SqlCommand cmdUp = new SqlCommand(updateSched, conn, trans))
                                    {
                                        cmdUp.Parameters.AddWithValue("@Payment", remainingToDistribute);
                                        cmdUp.Parameters.AddWithValue("@ScheduleID", schedId);
                                        cmdUp.ExecuteNonQuery();
                                    }

                                    allocations.Add(new KeyValuePair<int, decimal>(schedId, remainingToDistribute));
                                    remainingToDistribute = 0;
                                }
                            }

                            if (remainingToDistribute > 0m)
                                throw new InvalidOperationException("The payment could not be fully allocated to open installments. Refresh the account and try again.");

                            // 2. Insert the transaction and its exact installment allocations atomically.
                            string paymentType = (paymentAmount >= currentRemainingBalance) ? "Full Settlement" : "Monthly Installment";
                            int paymentId;
                            string insertTx = @"INSERT INTO PaymentTransactions (ContractID, ScheduleID, PaymentDate, Amount, PaymentType, PaymentMethod, ReferenceReceipt, ReceivedBy)
                                               OUTPUT INSERTED.PaymentID
                                               VALUES (@ContractID, NULL, GETDATE(), @Amount, @PaymentType, @PaymentMethod, @ReferenceReceipt, @ReceivedBy)";

                            using (SqlCommand cmdTx = new SqlCommand(insertTx, conn, trans))
                            {
                                cmdTx.Parameters.AddWithValue("@ContractID", selectedContractId);
                                cmdTx.Parameters.AddWithValue("@Amount", paymentAmount);
                                cmdTx.Parameters.AddWithValue("@PaymentType", paymentType);
                                cmdTx.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                                cmdTx.Parameters.AddWithValue("@ReferenceReceipt", receiptRef);
                                cmdTx.Parameters.AddWithValue("@ReceivedBy", UserSession.FullName ?? "Staff");
                                paymentId = Convert.ToInt32(cmdTx.ExecuteScalar());
                            }

                            foreach (KeyValuePair<int, decimal> allocation in allocations)
                            {
                                using (SqlCommand cmdAllocation = new SqlCommand(@"INSERT INTO PaymentTransactionAllocations (PaymentID, ScheduleID, Amount)
                                                                                    VALUES (@PaymentID, @ScheduleID, @Amount)", conn, trans))
                                {
                                    cmdAllocation.Parameters.AddWithValue("@PaymentID", paymentId);
                                    cmdAllocation.Parameters.AddWithValue("@ScheduleID", allocation.Key);
                                    cmdAllocation.Parameters.AddWithValue("@Amount", allocation.Value);
                                    cmdAllocation.ExecuteNonQuery();
                                }
                            }

                            // 3. Recalculate the contract balance from the installment schedule.
                            // Do not subtract from the stored value because it may already be stale.
                            string updateContract = @"UPDATE c
                                                     SET RemainingBalance = balances.RemainingBalance,
                                                         ContractStatus = CASE WHEN balances.RemainingBalance <= 0 THEN 'Completed' ELSE c.ContractStatus END
                                                     FROM SalesContracts c
                                                     CROSS APPLY
                                                     (
                                                         SELECT COUNT(*) AS ScheduleCount,
                                                                COALESCE(SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                                                  THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid
                                                                                  ELSE 0 END), 0) AS ScheduleBalance
                                                         FROM InstallmentSchedule s
                                                         WHERE s.ContractID = c.ContractID AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                                                     ) schedules
                                                     CROSS APPLY
                                                     (
                                                         SELECT CASE WHEN schedules.ScheduleCount > 0 THEN schedules.ScheduleBalance
                                                                     WHEN c.RemainingBalance > @PaymentAmount THEN c.RemainingBalance - @PaymentAmount
                                                                     ELSE 0 END AS RemainingBalance
                                                     ) balances
                                                     WHERE c.ContractID = @ContractID";

                            using (SqlCommand cmdContract = new SqlCommand(updateContract, conn, trans))
                            {
                                cmdContract.Parameters.AddWithValue("@ContractID", selectedContractId);
                                cmdContract.Parameters.AddWithValue("@PaymentAmount", paymentAmount);
                                cmdContract.ExecuteNonQuery();
                            }

                            trans.Commit();

                            MessageBox.Show(
                                string.Format("Payment of ₱{0:N2} recorded successfully!\nReceipt Ref: {1}\nMethod: {2}",
                                    paymentAmount, receiptRef, paymentMethod),
                                "Payment Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            txtReceiptRef.Clear();
                            cmbPaymentMethod_SelectedIndexChanged(null, null);
                            LoadContracts();
                            LoadInstallmentSchedule(selectedContractId);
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
                MessageBox.Show("Payment processing failed: " + ex.Message, "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPayFullSettlement_Click(object sender, EventArgs e)
        {
            if (selectedContractId <= 0)
            {
                MessageBox.Show("Please select a contract first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Read the balance again so Pay Full never uses a stale grid value
            // or the original contract total.
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"                          SELECT COALESCE((SELECT SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                           THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid
                                                           ELSE 0 END)
                                           FROM InstallmentSchedule s
                                           WHERE s.ContractID = c.ContractID AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')), c.RemainingBalance)
                          FROM SalesContracts c
                          WHERE c.ContractID = @ContractID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                        object value = cmd.ExecuteScalar();
                        if (value == null || value == DBNull.Value)
                        {
                            MessageBox.Show("The selected contract balance could not be found.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        currentRemainingBalance = Convert.ToDecimal(value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to read the current remaining balance: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (currentRemainingBalance <= 0)
            {
                MessageBox.Show("This contract is already fully paid!", "Account Settled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Confirm full early settlement of ₱{0:N2} for Contract #{1}?\n\nThis will mark all remaining installment months as fully paid.",
                    currentRemainingBalance, selectedContractId),
                "Confirm Full Payoff", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            nudPaymentAmount.Value = currentRemainingBalance;
            btnRecordPayment_Click(sender, e);
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (selectedContractId <= 0)
            {
                MessageBox.Show("Please select a contract to export statement of account.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PdfReceiptHelper.ExportStatementOfAccountPdf(
                this,
                selectedContractId,
                lblCustNameDisplay.Text,
                lblUnitDisplay.Text,
                currentTotalAmount,
                currentRemainingBalance,
                UserSession.FullName ?? "Engr. Nicdao (Admin)",
                dgvInstallmentSchedule);
        }

=======
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace test1
{
    public partial class FormPaymentTracker : Form
    {
        private int selectedContractId = 0;
        private decimal currentTotalAmount = 0m;
        private decimal currentRemainingBalance = 0m;

        public FormPaymentTracker()
        {
            InitializeComponent();
        }

        private void FormPaymentTracker_Load(object sender, EventArgs e)
        {
            UiStyleHelper.StyleAllDataGridViews(this);
            lblPaidTag.Text = "Paid To Date:";
            try
            {
                DatabaseHelper.RefreshDelinquencyStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh overdue schedules: " + ex.Message, "Delinquency Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dgvContractsList.AutoGenerateColumns = false;
            dgvInstallmentSchedule.AutoGenerateColumns = false;

            if (cmbStatusFilter.Items.Count > 0) cmbStatusFilter.SelectedIndex = 0;
            LoadPaymentMethods(); // Load from DB instead of hardcoded

            // Wire up method change to toggle Receipt/Ref# field
            cmbPaymentMethod.SelectedIndexChanged += cmbPaymentMethod_SelectedIndexChanged;

            colContractID.DataPropertyName = "ContractID";
            colCustomer.DataPropertyName = "CustomerName";
            colContact.DataPropertyName = "ContactNumber";
            colUnitPurchased.DataPropertyName = "UnitPurchased";
            colTotalAmount.DataPropertyName = "TotalAmount";
            colBalanceLeft.DataPropertyName = "RemainingBalance";
            colNextDue.DataPropertyName = "NextDueDate";

            colTotalAmount.DefaultCellStyle.Format = "₱#,##0.00";
            colBalanceLeft.DefaultCellStyle.Format = "₱#,##0.00";

            colMonth.DataPropertyName = "MonthNumber";
            colDueDate.DataPropertyName = "DueDate";
            colAmountDue.DataPropertyName = "AmountDue";
            colPenaltyAmount.DataPropertyName = "PenaltyAmount";
            colAmountPaid.DataPropertyName = "AmountPaid";
            colDatePaid.DataPropertyName = "DatePaid";
            colStatus.DataPropertyName = "Status";
            colRemarks.DataPropertyName = "Remarks";

            colAmountDue.DefaultCellStyle.Format = "₱#,##0.00";
            colPenaltyAmount.DefaultCellStyle.Format = "₱#,##0.00";
            colAmountPaid.DefaultCellStyle.Format = "₱#,##0.00";

            LoadPaymentMethods();
            cmbPaymentMethod_SelectedIndexChanged(null, null); // Set initial ref field state

            LoadContracts();
        }

        // ── Load payment methods from DB (falls back to defaults if table missing) ──
        private void LoadPaymentMethods()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string saved = cmbPaymentMethod.SelectedItem?.ToString();
                    cmbPaymentMethod.Items.Clear();

                    SqlDataAdapter da = new SqlDataAdapter("SELECT MethodName FROM PaymentMethods WHERE IsActive = 1 ORDER BY MethodID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                            cmbPaymentMethod.Items.Add(row["MethodName"].ToString());
                    }
                    else
                    {
                        // Fallback defaults
                        cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Check" });
                    }

                    // Restore selection or default to Cash
                    int idx = cmbPaymentMethod.Items.IndexOf(saved ?? "Cash");
                    cmbPaymentMethod.SelectedIndex = idx >= 0 ? idx : 0;
                }
            }
            catch
            {
                // If PaymentMethods table doesn't exist yet, use defaults
                if (cmbPaymentMethod.Items.Count == 0)
                    cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Check" });
                if (cmbPaymentMethod.SelectedIndex < 0) cmbPaymentMethod.SelectedIndex = 0;
            }
        }

        // ── Disable Receipt Ref # for Cash (auto-generated) and enable for other methods ──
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

        public void LoadContracts()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string filterStatus = cmbStatusFilter.SelectedItem != null ? cmbStatusFilter.SelectedItem.ToString() : "All Accounts";
                    string search = txtSearchContract.Text.Trim();

                    string query = @"SELECT c.ContractID, 
                                            cust.FullName AS CustomerName, 
                                            cust.ContactNumber, 
                                            inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS UnitPurchased, 
                                            c.TotalAmount,
                                            COALESCE((SELECT SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                                     THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid
                                                                     ELSE 0 END)
                                                      FROM InstallmentSchedule s
                                                      WHERE s.ContractID = c.ContractID AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')), c.RemainingBalance) AS RemainingBalance,
                                            (SELECT MIN(DueDate) FROM InstallmentSchedule s WHERE s.ContractID = c.ContractID AND s.Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')) AS NextDueDate,
                                            c.ContractStatus
                                     FROM SalesContracts c
                                     INNER JOIN Customers cust ON c.CustomerID = cust.CustomerID
                                     INNER JOIN Inventory inv ON c.ItemID = inv.ItemID
                                     WHERE 1=1";

                    if (filterStatus == "Active Only")
                    {
                        query += " AND c.ContractStatus IN ('Active', 'Active - Delinquent')";
                    }
                    else if (filterStatus == "Fully Paid")
                    {
                        query += " AND c.ContractStatus = 'Completed'";
                    }

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += " AND (cust.FullName LIKE @search OR CAST(c.ContractID AS NVARCHAR) LIKE @search OR cust.ContactNumber LIKE @search)";
                    }

                    query += " ORDER BY c.ContractID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                            cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvContractsList.DataSource = dt;

                        if (selectedContractId > 0)
                        {
                            foreach (DataGridViewRow row in dgvContractsList.Rows)
                            {
                                if (row.Cells["colContractID"].Value != null &&
                                    Convert.ToInt32(row.Cells["colContractID"].Value) == selectedContractId)
                                {
                                    dgvContractsList.ClearSelection();
                                    row.Selected = true;
                                    dgvContractsList.CurrentCell = row.Cells[0];
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading contracts: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvContractsList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvContractsList.CurrentRow == null) return;

            try
            {
                DataGridViewRow row = dgvContractsList.CurrentRow;
                selectedContractId = Convert.ToInt32(row.Cells["colContractID"].Value);
                lblCustNameDisplay.Text = row.Cells["colCustomer"].Value?.ToString() ?? "";
                lblUnitDisplay.Text = row.Cells["colUnitPurchased"].Value?.ToString() ?? "";

                currentTotalAmount = Convert.ToDecimal(row.Cells["colTotalAmount"].Value);
                currentRemainingBalance = Convert.ToDecimal(row.Cells["colBalanceLeft"].Value);
                UpdateAccountSummaryLabels();

                LoadInstallmentSchedule(selectedContractId);
            }
            catch
            {
            }
        }

        private void UpdateAccountSummaryLabels()
        {
            decimal totalPaid = currentTotalAmount - currentRemainingBalance;
            lblTotalDisplay.Text = "₱" + currentTotalAmount.ToString("N2");
            lblPaidDisplay.Text = "₱" + totalPaid.ToString("N2");
            lblBalanceDisplay.Text = "₱" + currentRemainingBalance.ToString("N2");
        }

        private void LoadInstallmentSchedule(int contractId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT ScheduleID, MonthNumber, DueDate, AmountDue, PenaltyAmount, AmountPaid, DatePaid, Status, Remarks 
                                     FROM InstallmentSchedule 
                                     WHERE ContractID = @ContractID 
                                     ORDER BY MonthNumber ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ContractID", contractId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvInstallmentSchedule.DataSource = dt;

                        // Recalculate the balance and next payment including penalties already posted to schedules.
                        decimal nextDue = 0m;
                        decimal totalRemaining = 0m;
                        int firstUnpaidIndex = -1;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string st = dt.Rows[i]["Status"].ToString();
                            if (st == "CANCELLED" || st == "WRITTEN OFF" || st == "RESTRUCTURED")
                                continue;

                            decimal due = Convert.ToDecimal(dt.Rows[i]["AmountDue"]) + Convert.ToDecimal(dt.Rows[i]["PenaltyAmount"]);
                            decimal paid = Convert.ToDecimal(dt.Rows[i]["AmountPaid"]);
                            decimal rowRemaining = Math.Max(0m, due - paid);
                            totalRemaining += rowRemaining;
                            if (firstUnpaidIndex == -1 && rowRemaining > 0m)
                            {
                                nextDue = rowRemaining;
                                firstUnpaidIndex = i;
                            }
                        }

                        if (dt.Rows.Count > 0)
                        {
                            currentRemainingBalance = totalRemaining;
                            UpdateAccountSummaryLabels();
                        }

                        if (firstUnpaidIndex >= 0 && firstUnpaidIndex < dgvInstallmentSchedule.Rows.Count)
                        {
                            dgvInstallmentSchedule.ClearSelection();
                            dgvInstallmentSchedule.Rows[firstUnpaidIndex].Selected = true;
                            dgvInstallmentSchedule.CurrentCell = dgvInstallmentSchedule.Rows[firstUnpaidIndex].Cells[0];
                        }

                        nudPaymentAmount.Value = Math.Min(nudPaymentAmount.Maximum, Math.Max(nudPaymentAmount.Minimum, nextDue));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading installment schedule: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (selectedContractId <= 0)
            {
                MessageBox.Show("Please select an active installment contract from the list first.", "Select Contract", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal paymentAmount = nudPaymentAmount.Value;
            if (paymentAmount <= 0)
            {
                MessageBox.Show("Please enter a payment amount greater than zero.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Block over-payment ──
            if (currentRemainingBalance <= 0)
            {
                MessageBox.Show(
                    "This contract is already FULLY PAID.\nNo further payments can be recorded.",
                    "Account Settled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (paymentAmount > currentRemainingBalance)
            {
                DialogResult overPay = MessageBox.Show(
                    string.Format("The amount entered (P{0:N2}) exceeds the remaining balance (P{1:N2}).\n\nDo you want to record P{1:N2} instead (exact remaining balance)?",
                        paymentAmount, currentRemainingBalance),
                    "Amount Exceeds Balance", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (overPay == DialogResult.Yes)
                    paymentAmount = currentRemainingBalance;
                else
                    return;
            }

            string paymentMethod = cmbPaymentMethod.SelectedItem != null ? cmbPaymentMethod.SelectedItem.ToString() : "Cash";
            bool isCash = paymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase);
            string receiptRef = isCash
                ? "CASH-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                : (string.IsNullOrWhiteSpace(txtReceiptRef.Text) ? "REF-" + DateTime.Now.ToString("yyyyMMddHHmmss") : txtReceiptRef.Text.Trim());

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand stateCmd = new SqlCommand("SELECT ContractStatus FROM SalesContracts WITH (UPDLOCK, HOLDLOCK) WHERE ContractID = @ContractID", conn, trans))
                            {
                                stateCmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                                object statusValue = stateCmd.ExecuteScalar();
                                string contractStatus = statusValue == null || statusValue == DBNull.Value ? "" : statusValue.ToString();
                                if (contractStatus != "Active" && contractStatus != "Active - Delinquent")
                                    throw new InvalidOperationException("Payments can only be recorded for active contracts.");
                            }

                            // 1. Fetch all unpaid or partially paid schedules in month order
                            string querySched = @"SELECT ScheduleID, MonthNumber, AmountDue, PenaltyAmount, AmountPaid, Status, DueDate
                                                  FROM InstallmentSchedule
                                                  WHERE ContractID = @ContractID AND Status NOT IN ('PAID', 'CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                                                  ORDER BY MonthNumber ASC";

                            DataTable dtSched = new DataTable();
                            using (SqlCommand cmdSched = new SqlCommand(querySched, conn, trans))
                            {
                                cmdSched.Parameters.AddWithValue("@ContractID", selectedContractId);
                                SqlDataAdapter da = new SqlDataAdapter(cmdSched);
                                da.Fill(dtSched);
                            }

                            decimal remainingToDistribute = paymentAmount;
                            var allocations = new System.Collections.Generic.List<KeyValuePair<int, decimal>>();

                            foreach (DataRow r in dtSched.Rows)
                            {
                                if (remainingToDistribute <= 0) break;

                                int schedId = Convert.ToInt32(r["ScheduleID"]);
                                decimal due = Convert.ToDecimal(r["AmountDue"]);
                                decimal penalty = Convert.ToDecimal(r["PenaltyAmount"]);
                                decimal paid = Convert.ToDecimal(r["AmountPaid"]);
                                decimal balanceForMonth = due + penalty - paid;
                                if (balanceForMonth <= 0m)
                                    throw new InvalidOperationException("An open installment has an inconsistent balance. Refresh the account and resolve the schedule before recording payment.");

                                if (remainingToDistribute >= balanceForMonth)
                                {
                                    string updateSched = @"UPDATE InstallmentSchedule
                                                          SET AmountPaid = AmountDue + PenaltyAmount,
                                                              DatePaid = GETDATE(),
                                                              Status = 'PAID',
                                                              Remarks = 'Fully paid via ' + @Method
                                                          WHERE ScheduleID = @ScheduleID";

                                    using (SqlCommand cmdUp = new SqlCommand(updateSched, conn, trans))
                                    {
                                        cmdUp.Parameters.AddWithValue("@Method", paymentMethod);
                                        cmdUp.Parameters.AddWithValue("@ScheduleID", schedId);
                                        cmdUp.ExecuteNonQuery();
                                    }

                                    allocations.Add(new KeyValuePair<int, decimal>(schedId, balanceForMonth));
                                    remainingToDistribute -= balanceForMonth;
                                }
                                else
                                {
                                    string updateSched = @"UPDATE InstallmentSchedule
                                                          SET AmountPaid = AmountPaid + @Payment,
                                                              DatePaid = GETDATE(),
                                                              Status = CASE WHEN DueDate < CAST(GETDATE() AS DATE) THEN 'OVERDUE' ELSE 'PARTIAL' END,
                                                              Remarks = 'Partial payment received'
                                                          WHERE ScheduleID = @ScheduleID";

                                    using (SqlCommand cmdUp = new SqlCommand(updateSched, conn, trans))
                                    {
                                        cmdUp.Parameters.AddWithValue("@Payment", remainingToDistribute);
                                        cmdUp.Parameters.AddWithValue("@ScheduleID", schedId);
                                        cmdUp.ExecuteNonQuery();
                                    }

                                    allocations.Add(new KeyValuePair<int, decimal>(schedId, remainingToDistribute));
                                    remainingToDistribute = 0;
                                }
                            }

                            if (remainingToDistribute > 0m)
                                throw new InvalidOperationException("The payment could not be fully allocated to open installments. Refresh the account and try again.");

                            // 2. Insert the transaction and its exact installment allocations atomically.
                            string paymentType = (paymentAmount >= currentRemainingBalance) ? "Full Settlement" : "Monthly Installment";
                            int paymentId;
                            string insertTx = @"INSERT INTO PaymentTransactions (ContractID, ScheduleID, PaymentDate, Amount, PaymentType, PaymentMethod, ReferenceReceipt, ReceivedBy)
                                               OUTPUT INSERTED.PaymentID
                                               VALUES (@ContractID, NULL, GETDATE(), @Amount, @PaymentType, @PaymentMethod, @ReferenceReceipt, @ReceivedBy)";

                            using (SqlCommand cmdTx = new SqlCommand(insertTx, conn, trans))
                            {
                                cmdTx.Parameters.AddWithValue("@ContractID", selectedContractId);
                                cmdTx.Parameters.AddWithValue("@Amount", paymentAmount);
                                cmdTx.Parameters.AddWithValue("@PaymentType", paymentType);
                                cmdTx.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                                cmdTx.Parameters.AddWithValue("@ReferenceReceipt", receiptRef);
                                cmdTx.Parameters.AddWithValue("@ReceivedBy", UserSession.FullName ?? "Staff");
                                paymentId = Convert.ToInt32(cmdTx.ExecuteScalar());
                            }

                            foreach (KeyValuePair<int, decimal> allocation in allocations)
                            {
                                using (SqlCommand cmdAllocation = new SqlCommand(@"INSERT INTO PaymentTransactionAllocations (PaymentID, ScheduleID, Amount)
                                                                                    VALUES (@PaymentID, @ScheduleID, @Amount)", conn, trans))
                                {
                                    cmdAllocation.Parameters.AddWithValue("@PaymentID", paymentId);
                                    cmdAllocation.Parameters.AddWithValue("@ScheduleID", allocation.Key);
                                    cmdAllocation.Parameters.AddWithValue("@Amount", allocation.Value);
                                    cmdAllocation.ExecuteNonQuery();
                                }
                            }

                            // 3. Recalculate the contract balance from the installment schedule.
                            // Do not subtract from the stored value because it may already be stale.
                            string updateContract = @"UPDATE c
                                                     SET RemainingBalance = balances.RemainingBalance,
                                                         ContractStatus = CASE WHEN balances.RemainingBalance <= 0 THEN 'Completed' ELSE c.ContractStatus END
                                                     FROM SalesContracts c
                                                     CROSS APPLY
                                                     (
                                                         SELECT COUNT(*) AS ScheduleCount,
                                                                COALESCE(SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                                                  THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid
                                                                                  ELSE 0 END), 0) AS ScheduleBalance
                                                         FROM InstallmentSchedule s
                                                         WHERE s.ContractID = c.ContractID AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                                                     ) schedules
                                                     CROSS APPLY
                                                     (
                                                         SELECT CASE WHEN schedules.ScheduleCount > 0 THEN schedules.ScheduleBalance
                                                                     WHEN c.RemainingBalance > @PaymentAmount THEN c.RemainingBalance - @PaymentAmount
                                                                     ELSE 0 END AS RemainingBalance
                                                     ) balances
                                                     WHERE c.ContractID = @ContractID";

                            using (SqlCommand cmdContract = new SqlCommand(updateContract, conn, trans))
                            {
                                cmdContract.Parameters.AddWithValue("@ContractID", selectedContractId);
                                cmdContract.Parameters.AddWithValue("@PaymentAmount", paymentAmount);
                                cmdContract.ExecuteNonQuery();
                            }

                            trans.Commit();

                            MessageBox.Show(
                                string.Format("Payment of ₱{0:N2} recorded successfully!\nReceipt Ref: {1}\nMethod: {2}",
                                    paymentAmount, receiptRef, paymentMethod),
                                "Payment Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            txtReceiptRef.Clear();
                            cmbPaymentMethod_SelectedIndexChanged(null, null);
                            LoadContracts();
                            LoadInstallmentSchedule(selectedContractId);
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
                MessageBox.Show("Payment processing failed: " + ex.Message, "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPayFullSettlement_Click(object sender, EventArgs e)
        {
            if (selectedContractId <= 0)
            {
                MessageBox.Show("Please select a contract first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Read the balance again so Pay Full never uses a stale grid value
            // or the original contract total.
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"                          SELECT COALESCE((SELECT SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                           THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid
                                                           ELSE 0 END)
                                           FROM InstallmentSchedule s
                                           WHERE s.ContractID = c.ContractID AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')), c.RemainingBalance)
                          FROM SalesContracts c
                          WHERE c.ContractID = @ContractID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                        object value = cmd.ExecuteScalar();
                        if (value == null || value == DBNull.Value)
                        {
                            MessageBox.Show("The selected contract balance could not be found.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        currentRemainingBalance = Convert.ToDecimal(value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to read the current remaining balance: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (currentRemainingBalance <= 0)
            {
                MessageBox.Show("This contract is already fully paid!", "Account Settled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Confirm full early settlement of ₱{0:N2} for Contract #{1}?\n\nThis will mark all remaining installment months as fully paid.",
                    currentRemainingBalance, selectedContractId),
                "Confirm Full Payoff", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            nudPaymentAmount.Value = currentRemainingBalance;
            btnRecordPayment_Click(sender, e);
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (selectedContractId <= 0)
            {
                MessageBox.Show("Please select a contract to export statement of account.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PdfReceiptHelper.ExportStatementOfAccountPdf(
                this,
                selectedContractId,
                lblCustNameDisplay.Text,
                lblUnitDisplay.Text,
                currentTotalAmount,
                currentRemainingBalance,
                UserSession.FullName ?? "Engr. Nicdao (Admin)",
                dgvInstallmentSchedule);
        }

>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadContracts();
        }

        private void btnCancelSale_Click(object sender, EventArgs e)
<<<<<<< HEAD
        {
            if (selectedContractId <= 0)
            {
                MessageBox.Show("Select a contract before requesting cancellation.", "Select Contract", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DatabaseHelper.EnsureEnterpriseSchema();
                int requestId;
                string requestStatus;
                string contractStatus;
                string installationStatus;
                decimal totalReceived;
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"SELECT c.ContractStatus, c.InstallationStatus,
                                                                    COALESCE(p.TotalReceived, 0) AS TotalReceived,
                                                                    r.RequestID, r.Status AS RequestStatus
                                                             FROM dbo.SalesContracts c
                                                             OUTER APPLY
                                                             (
                                                                 SELECT SUM(pt.Amount) AS TotalReceived
                                                                 FROM dbo.PaymentTransactions pt
                                                                 WHERE pt.ContractID = c.ContractID AND pt.IsVoided = 0
                                                             ) p
                                                             OUTER APPLY
                                                             (
                                                                 SELECT TOP 1 RequestID, Status
                                                                 FROM dbo.FinancialActionRequests
                                                                 WHERE ContractID = c.ContractID AND ActionType = 'SaleCancellation'
                                                                 ORDER BY RequestID DESC
                                                             ) r
                                                             WHERE c.ContractID = @ContractID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new InvalidOperationException("The selected contract no longer exists.");
                            contractStatus = Convert.ToString(reader["ContractStatus"]);
                            installationStatus = Convert.ToString(reader["InstallationStatus"]);
                            totalReceived = Convert.ToDecimal(reader["TotalReceived"]);
                            requestId = reader["RequestID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["RequestID"]);
                            requestStatus = reader["RequestStatus"] == DBNull.Value ? "" : Convert.ToString(reader["RequestStatus"]);
                        }
                    }
                }

                if (string.Equals(contractStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This contract has already been cancelled.", "Already Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!string.Equals(installationStatus, "Pending Installation", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Cancellation is only available before installation. Installed units require a physical return and inspection process.",
                        "Return Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.Equals(requestStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    if (!UserSession.IsAdmin)
                    {
                        MessageBox.Show("This cancellation request is awaiting administrator review.", "Request Pending", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    DialogResult decision = MessageBox.Show("Approve this sale cancellation?\n\nChoose No to reject it, or Cancel to leave it pending.",
                        "Review Sale Cancellation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (decision == DialogResult.Cancel) return;
                    string notes = "";
                    decimal refundAmount = 0m;
                    decimal retainedAmount = 0m;
                    string refundMethod = "";
                    string refundReference = "";
                    string retainedReason = "";
                    if (decision == DialogResult.No)
                    {
                        notes = FinancialActionDialogs.PromptText(this, "Rejection Reason", "Enter why this cancellation is rejected:");
                        if (string.IsNullOrWhiteSpace(notes)) return;
                    }
                    else if (!FinancialActionDialogs.ShowCancellationSettlement(this, totalReceived, out refundAmount, out refundMethod, out refundReference, out retainedAmount, out retainedReason))
                    {
                        return;
                    }

                    DatabaseHelper.ReviewFinancialAction(requestId, decision == DialogResult.Yes, UserSession.FullName,
                        notes, refundAmount, refundMethod, refundReference, retainedAmount, retainedReason);
                    MessageBox.Show(decision == DialogResult.Yes ? "The cancellation, refund, and retained amount were recorded." : "The cancellation request was rejected.",
                        "Review Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string reason = FinancialActionDialogs.SelectReason(this, "Cancel", "Request Sale Cancellation");
                    if (string.IsNullOrWhiteSpace(reason)) return;
                    DatabaseHelper.SubmitContractCancellationRequest(selectedContractId, reason, UserSession.FullName);
                    MessageBox.Show("Cancellation request submitted. The sale remains active until an administrator records the refund/retained amount and approves it.",
                        "Request Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadContracts();
                LoadInstallmentSchedule(selectedContractId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not process the cancellation request: " + ex.Message, "Cancellation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewCustomerId_Click(object sender, EventArgs e)
        {
            int contractId = selectedContractId;
            if (contractId <= 0 && dgvContractsList.CurrentRow != null && dgvContractsList.CurrentRow.Cells["colContractID"].Value != null)
                int.TryParse(dgvContractsList.CurrentRow.Cells["colContractID"].Value.ToString(), out contractId);

            CustomerIdPhotoHelper.ShowCustomerIdByContractId(this, contractId);
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
=======
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
        {
            if (selectedContractId <= 0)
            {
                MessageBox.Show("Select a contract before requesting cancellation.", "Select Contract", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DatabaseHelper.EnsureEnterpriseSchema();
                int requestId;
                string requestStatus;
                string contractStatus;
                string installationStatus;
                decimal totalReceived;
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"SELECT c.ContractStatus, c.InstallationStatus,
                                                                    COALESCE(p.TotalReceived, 0) AS TotalReceived,
                                                                    r.RequestID, r.Status AS RequestStatus
                                                             FROM dbo.SalesContracts c
                                                             OUTER APPLY
                                                             (
                                                                 SELECT SUM(pt.Amount) AS TotalReceived
                                                                 FROM dbo.PaymentTransactions pt
                                                                 WHERE pt.ContractID = c.ContractID AND pt.IsVoided = 0
                                                             ) p
                                                             OUTER APPLY
                                                             (
                                                                 SELECT TOP 1 RequestID, Status
                                                                 FROM dbo.FinancialActionRequests
                                                                 WHERE ContractID = c.ContractID AND ActionType = 'SaleCancellation'
                                                                 ORDER BY RequestID DESC
                                                             ) r
                                                             WHERE c.ContractID = @ContractID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ContractID", selectedContractId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new InvalidOperationException("The selected contract no longer exists.");
                            contractStatus = Convert.ToString(reader["ContractStatus"]);
                            installationStatus = Convert.ToString(reader["InstallationStatus"]);
                            totalReceived = Convert.ToDecimal(reader["TotalReceived"]);
                            requestId = reader["RequestID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["RequestID"]);
                            requestStatus = reader["RequestStatus"] == DBNull.Value ? "" : Convert.ToString(reader["RequestStatus"]);
                        }
                    }
                }

                if (string.Equals(contractStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This contract has already been cancelled.", "Already Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!string.Equals(installationStatus, "Pending Installation", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Cancellation is only available before installation. Installed units require a physical return and inspection process.",
                        "Return Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.Equals(requestStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    if (!UserSession.IsAdmin)
                    {
                        MessageBox.Show("This cancellation request is awaiting administrator review.", "Request Pending", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    DialogResult decision = MessageBox.Show("Approve this sale cancellation?\n\nChoose No to reject it, or Cancel to leave it pending.",
                        "Review Sale Cancellation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (decision == DialogResult.Cancel) return;
                    string notes = "";
                    decimal refundAmount = 0m;
                    decimal retainedAmount = 0m;
                    string refundMethod = "";
                    string refundReference = "";
                    string retainedReason = "";
                    if (decision == DialogResult.No)
                    {
                        notes = FinancialActionDialogs.PromptText(this, "Rejection Reason", "Enter why this cancellation is rejected:");
                        if (string.IsNullOrWhiteSpace(notes)) return;
                    }
                    else if (!FinancialActionDialogs.ShowCancellationSettlement(this, totalReceived, out refundAmount, out refundMethod, out refundReference, out retainedAmount, out retainedReason))
                    {
                        return;
                    }

                    DatabaseHelper.ReviewFinancialAction(requestId, decision == DialogResult.Yes, UserSession.FullName,
                        notes, refundAmount, refundMethod, refundReference, retainedAmount, retainedReason);
                    MessageBox.Show(decision == DialogResult.Yes ? "The cancellation, refund, and retained amount were recorded." : "The cancellation request was rejected.",
                        "Review Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string reason = FinancialActionDialogs.SelectReason(this, "Cancel", "Request Sale Cancellation");
                    if (string.IsNullOrWhiteSpace(reason)) return;
                    DatabaseHelper.SubmitContractCancellationRequest(selectedContractId, reason, UserSession.FullName);
                    MessageBox.Show("Cancellation request submitted. The sale remains active until an administrator records the refund/retained amount and approves it.",
                        "Request Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadContracts();
                LoadInstallmentSchedule(selectedContractId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not process the cancellation request: " + ex.Message, "Cancellation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewCustomerId_Click(object sender, EventArgs e)
        {
            int contractId = selectedContractId;
            if (contractId <= 0 && dgvContractsList.CurrentRow != null && dgvContractsList.CurrentRow.Cells["colContractID"].Value != null)
                int.TryParse(dgvContractsList.CurrentRow.Cells["colContractID"].Value.ToString(), out contractId);

            CustomerIdPhotoHelper.ShowCustomerIdByContractId(this, contractId);
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadContracts();
        }

        private void txtSearchContract_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadContracts();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
