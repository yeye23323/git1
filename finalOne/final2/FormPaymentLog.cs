<<<<<<< HEAD
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace test1
{
    public partial class FormPaymentLog : Form
    {
        private int _contractId;

        public FormPaymentLog() : this(0, "", "")
        {
        }

        public FormPaymentLog(int contractId, string customerName, string acUnit)
        {
            InitializeComponent();
            _contractId = contractId;
            if (_contractId > 0)
            {
                lblContractInfo.Text = string.Format("Contract #{0}  |  Customer: {1}  |  Unit: {2}", contractId, customerName, acUnit);
            }
            else
            {
                lblContractInfo.Text = "Showing all customer payment transactions across all contracts";
            }
        }

        private void FormPaymentLog_Load(object sender, EventArgs e)
        {
            UiStyleHelper.StyleAllDataGridViews(this);
            if (cmbFilter.Items.Count > 0 && cmbFilter.SelectedIndex < 0)
                cmbFilter.SelectedIndex = 0;

            LoadLog();
        }

        public void LoadLog()
        {
            try
            {
                DatabaseHelper.EnsureEnterpriseSchema();
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string search = txtSearch.Text.Trim();
                    string filter = cmbFilter.SelectedItem?.ToString() ?? "All Transactions";

                    string query = @"
                        WITH Ledger AS
                        (
                            SELECT pt.PaymentID, sc.ContractID, cust.FullName AS CustomerName,
                                   inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS ACUnit,
                                   pt.PaymentDate, pt.PaymentType, pt.Amount, pt.PaymentMethod,
                                   ISNULL(NULLIF(pt.ReferenceReceipt, ''), 'CASH-' + RIGHT('000000' + CAST(pt.PaymentID AS VARCHAR(6)), 6)) AS RefReceipt,
                                   pt.ReceivedBy, sc.ContractStatus, sc.TotalAmount, sc.RemainingBalance,
                                   CASE WHEN sc.ContractStatus = 'Completed'
                                        THEN (SELECT MAX(PaymentDate) FROM dbo.PaymentTransactions WHERE ContractID = sc.ContractID AND IsVoided = 0)
                                        ELSE NULL END AS FullyPaidDate,
                                   CASE WHEN pt.IsVoided = 1 THEN 'Voided'
                                        WHEN actionReq.Status IS NOT NULL THEN actionReq.Status ELSE 'No Action' END AS ActionStatus,
                                   COALESCE(actionReq.ActionType, '') AS ActionType,
                                   actionReq.RequestID AS ActionRequestID,
                                   CASE WHEN actionReq.ActionType = 'SaleCancellation' AND actionReq.Status = 'Approved'
                                        THEN COALESCE(actionReq.Reason, '') + ' | Refund ' + CONVERT(VARCHAR(40), COALESCE(actionReq.RefundAmount, 0))
                                             + ' | Retained ' + CONVERT(VARCHAR(40), COALESCE(actionReq.RetainedAmount, 0))
                                             + CASE WHEN COALESCE(actionReq.RetainedReason, '') = '' THEN '' ELSE ' (' + actionReq.RetainedReason + ')' END
                                        WHEN actionReq.Status = 'Rejected' AND COALESCE(actionReq.ReviewNotes, '') <> ''
                                        THEN COALESCE(actionReq.Reason, '') + ' | Rejected: ' + actionReq.ReviewNotes
                                        ELSE COALESCE(actionReq.Reason, pt.VoidReason, '') END AS ActionReason,
                                   actionReq.ReviewedBy AS ActionReviewedBy,
                                   actionReq.ReviewedAt AS ActionReviewedAt,
                                   pt.IsVoided
                            FROM dbo.PaymentTransactions pt
                            INNER JOIN dbo.SalesContracts sc ON pt.ContractID = sc.ContractID
                            INNER JOIN dbo.Customers cust ON sc.CustomerID = cust.CustomerID
                            INNER JOIN dbo.Inventory inv ON sc.ItemID = inv.ItemID
                            OUTER APPLY
                            (
                                SELECT TOP 1 r.RequestID, r.ActionType, r.Status, r.Reason,
                                               r.ReviewedBy, r.ReviewedAt, r.ReviewNotes,
                                               r.RefundAmount, r.RetainedAmount, r.RetainedReason
                                FROM dbo.FinancialActionRequests r
                                WHERE (r.PaymentID = pt.PaymentID AND r.ActionType = 'PaymentVoid')
                                   OR (r.ContractID = sc.ContractID AND r.ActionType = 'SaleCancellation')
                                ORDER BY r.RequestID DESC
                            ) actionReq
                            UNION ALL
                            SELECT CAST(NULL AS INT), sc.ContractID, cust.FullName,
                                   inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')',
                                   cr.RecordedAt, 'Refund', -cr.RefundAmount, cr.PaymentMethod, cr.ReferenceReceipt,
                                   cr.RecordedBy, sc.ContractStatus, sc.TotalAmount, sc.RemainingBalance,
                                   NULL, 'Recorded', 'Refund', NULL, '', cr.RecordedBy, cr.RecordedAt, CAST(0 AS BIT)
                            FROM dbo.ContractRefunds cr
                            INNER JOIN dbo.SalesContracts sc ON cr.ContractID = sc.ContractID
                            INNER JOIN dbo.Customers cust ON sc.CustomerID = cust.CustomerID
                            INNER JOIN dbo.Inventory inv ON sc.ItemID = inv.ItemID
                        )
                        SELECT * FROM Ledger
                        WHERE 1 = 1";

                    if (_contractId > 0)
                    {
                        query += " AND ContractID = @ContractID";
                    }

                    if (filter == "Fully Paid Only")
                    {
                        query += " AND ContractStatus = 'Completed'";
                    }
                    else if (filter == "Active Only")
                    {
                        query += " AND ContractStatus IN ('Active', 'Active - Delinquent')";
                    }

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += @" AND (CustomerName LIKE @Search
                                      OR CAST(ContractID AS NVARCHAR) LIKE @Search
                                      OR ACUnit LIKE @Search
                                      OR PaymentMethod LIKE @Search
                                      OR RefReceipt LIKE @Search)";
                    }

                    query += _contractId > 0
                                ? " ORDER BY PaymentDate ASC, PaymentID ASC"
                                : " ORDER BY PaymentDate DESC, PaymentID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (_contractId > 0)
                            cmd.Parameters.AddWithValue("@ContractID", _contractId);
                        if (!string.IsNullOrWhiteSpace(search))
                            cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvLog.DataSource = dt;

                        if (dgvLog.Columns["Amount"] != null)
                            dgvLog.Columns["Amount"].DefaultCellStyle.Format = "₱#,##0.00";
                        if (dgvLog.Columns["TotalAmount"] != null)
                            dgvLog.Columns["TotalAmount"].DefaultCellStyle.Format = "₱#,##0.00";
                        if (dgvLog.Columns["RemainingBalance"] != null)
                            dgvLog.Columns["RemainingBalance"].DefaultCellStyle.Format = "₱#,##0.00";

                        if (dgvLog.Columns["PaymentID"] != null)        dgvLog.Columns["PaymentID"].HeaderText = "TX #";
                        if (dgvLog.Columns["ContractID"] != null)       dgvLog.Columns["ContractID"].HeaderText = "Contract #";
                        if (dgvLog.Columns["CustomerName"] != null)     dgvLog.Columns["CustomerName"].HeaderText = "Customer";
                        if (dgvLog.Columns["ACUnit"] != null)           dgvLog.Columns["ACUnit"].HeaderText = "AC Unit";
                        if (dgvLog.Columns["PaymentDate"] != null)      dgvLog.Columns["PaymentDate"].HeaderText = "Date Paid";
                        if (dgvLog.Columns["PaymentType"] != null)      dgvLog.Columns["PaymentType"].HeaderText = "Type";
                        if (dgvLog.Columns["Amount"] != null)           dgvLog.Columns["Amount"].HeaderText = "Amount";
                        if (dgvLog.Columns["PaymentMethod"] != null)    dgvLog.Columns["PaymentMethod"].HeaderText = "Method";
                        if (dgvLog.Columns["RefReceipt"] != null)       dgvLog.Columns["RefReceipt"].HeaderText = "Ref / Receipt";
                        if (dgvLog.Columns["ReceivedBy"] != null)       dgvLog.Columns["ReceivedBy"].HeaderText = "Received By";
                        if (dgvLog.Columns["ContractStatus"] != null)   dgvLog.Columns["ContractStatus"].HeaderText = "Status";
                        if (dgvLog.Columns["TotalAmount"] != null)      dgvLog.Columns["TotalAmount"].HeaderText = "Contract Total";
                        if (dgvLog.Columns["RemainingBalance"] != null) dgvLog.Columns["RemainingBalance"].HeaderText = "Balance Left";
                        if (dgvLog.Columns["FullyPaidDate"] != null)    dgvLog.Columns["FullyPaidDate"].HeaderText = "Fully Paid Date";
                        if (dgvLog.Columns["PaymentID"] != null)        dgvLog.Columns["PaymentID"].Visible = true;
                        if (dgvLog.Columns["ActionStatus"] != null)     dgvLog.Columns["ActionStatus"].Visible = false;
                        if (dgvLog.Columns["ActionReason"] != null)     dgvLog.Columns["ActionReason"].Visible = false;
                        if (dgvLog.Columns["ActionReviewedBy"] != null) dgvLog.Columns["ActionReviewedBy"].Visible = false;
                        if (dgvLog.Columns["ActionReviewedAt"] != null) dgvLog.Columns["ActionReviewedAt"].Visible = false;
                        if (dgvLog.Columns["ActionType"] != null)       dgvLog.Columns["ActionType"].Visible = false;
                        if (dgvLog.Columns["ActionRequestID"] != null)  dgvLog.Columns["ActionRequestID"].Visible = false;
                        if (dgvLog.Columns["IsVoided"] != null)         dgvLog.Columns["IsVoided"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment log: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

=======
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace test1
{
    public partial class FormPaymentLog : Form
    {
        private int _contractId;

        public FormPaymentLog() : this(0, "", "")
        {
        }

        public FormPaymentLog(int contractId, string customerName, string acUnit)
        {
            InitializeComponent();
            _contractId = contractId;
            if (_contractId > 0)
            {
                lblContractInfo.Text = string.Format("Contract #{0}  |  Customer: {1}  |  Unit: {2}", contractId, customerName, acUnit);
            }
            else
            {
                lblContractInfo.Text = "Showing all customer payment transactions across all contracts";
            }
        }

        private void FormPaymentLog_Load(object sender, EventArgs e)
        {
            UiStyleHelper.StyleAllDataGridViews(this);
            if (cmbFilter.Items.Count > 0 && cmbFilter.SelectedIndex < 0)
                cmbFilter.SelectedIndex = 0;

            LoadLog();
        }

        public void LoadLog()
        {
            try
            {
                DatabaseHelper.EnsureEnterpriseSchema();
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string search = txtSearch.Text.Trim();
                    string filter = cmbFilter.SelectedItem?.ToString() ?? "All Transactions";

                    string query = @"
                        WITH Ledger AS
                        (
                            SELECT pt.PaymentID, sc.ContractID, cust.FullName AS CustomerName,
                                   inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS ACUnit,
                                   pt.PaymentDate, pt.PaymentType, pt.Amount, pt.PaymentMethod,
                                   ISNULL(NULLIF(pt.ReferenceReceipt, ''), 'CASH-' + RIGHT('000000' + CAST(pt.PaymentID AS VARCHAR(6)), 6)) AS RefReceipt,
                                   pt.ReceivedBy, sc.ContractStatus, sc.TotalAmount, sc.RemainingBalance,
                                   CASE WHEN sc.ContractStatus = 'Completed'
                                        THEN (SELECT MAX(PaymentDate) FROM dbo.PaymentTransactions WHERE ContractID = sc.ContractID AND IsVoided = 0)
                                        ELSE NULL END AS FullyPaidDate,
                                   CASE WHEN pt.IsVoided = 1 THEN 'Voided'
                                        WHEN actionReq.Status IS NOT NULL THEN actionReq.Status ELSE 'No Action' END AS ActionStatus,
                                   COALESCE(actionReq.ActionType, '') AS ActionType,
                                   actionReq.RequestID AS ActionRequestID,
                                   CASE WHEN actionReq.ActionType = 'SaleCancellation' AND actionReq.Status = 'Approved'
                                        THEN COALESCE(actionReq.Reason, '') + ' | Refund ' + CONVERT(VARCHAR(40), COALESCE(actionReq.RefundAmount, 0))
                                             + ' | Retained ' + CONVERT(VARCHAR(40), COALESCE(actionReq.RetainedAmount, 0))
                                             + CASE WHEN COALESCE(actionReq.RetainedReason, '') = '' THEN '' ELSE ' (' + actionReq.RetainedReason + ')' END
                                        WHEN actionReq.Status = 'Rejected' AND COALESCE(actionReq.ReviewNotes, '') <> ''
                                        THEN COALESCE(actionReq.Reason, '') + ' | Rejected: ' + actionReq.ReviewNotes
                                        ELSE COALESCE(actionReq.Reason, pt.VoidReason, '') END AS ActionReason,
                                   actionReq.ReviewedBy AS ActionReviewedBy,
                                   actionReq.ReviewedAt AS ActionReviewedAt,
                                   pt.IsVoided
                            FROM dbo.PaymentTransactions pt
                            INNER JOIN dbo.SalesContracts sc ON pt.ContractID = sc.ContractID
                            INNER JOIN dbo.Customers cust ON sc.CustomerID = cust.CustomerID
                            INNER JOIN dbo.Inventory inv ON sc.ItemID = inv.ItemID
                            OUTER APPLY
                            (
                                SELECT TOP 1 r.RequestID, r.ActionType, r.Status, r.Reason,
                                               r.ReviewedBy, r.ReviewedAt, r.ReviewNotes,
                                               r.RefundAmount, r.RetainedAmount, r.RetainedReason
                                FROM dbo.FinancialActionRequests r
                                WHERE (r.PaymentID = pt.PaymentID AND r.ActionType = 'PaymentVoid')
                                   OR (r.ContractID = sc.ContractID AND r.ActionType = 'SaleCancellation')
                                ORDER BY r.RequestID DESC
                            ) actionReq
                            UNION ALL
                            SELECT CAST(NULL AS INT), sc.ContractID, cust.FullName,
                                   inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')',
                                   cr.RecordedAt, 'Refund', -cr.RefundAmount, cr.PaymentMethod, cr.ReferenceReceipt,
                                   cr.RecordedBy, sc.ContractStatus, sc.TotalAmount, sc.RemainingBalance,
                                   NULL, 'Recorded', 'Refund', NULL, '', cr.RecordedBy, cr.RecordedAt, CAST(0 AS BIT)
                            FROM dbo.ContractRefunds cr
                            INNER JOIN dbo.SalesContracts sc ON cr.ContractID = sc.ContractID
                            INNER JOIN dbo.Customers cust ON sc.CustomerID = cust.CustomerID
                            INNER JOIN dbo.Inventory inv ON sc.ItemID = inv.ItemID
                        )
                        SELECT * FROM Ledger
                        WHERE 1 = 1";

                    if (_contractId > 0)
                    {
                        query += " AND ContractID = @ContractID";
                    }

                    if (filter == "Fully Paid Only")
                    {
                        query += " AND ContractStatus = 'Completed'";
                    }
                    else if (filter == "Active Only")
                    {
                        query += " AND ContractStatus IN ('Active', 'Active - Delinquent')";
                    }

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += @" AND (CustomerName LIKE @Search
                                      OR CAST(ContractID AS NVARCHAR) LIKE @Search
                                      OR ACUnit LIKE @Search
                                      OR PaymentMethod LIKE @Search
                                      OR RefReceipt LIKE @Search)";
                    }

                    query += _contractId > 0
                                ? " ORDER BY PaymentDate ASC, PaymentID ASC"
                                : " ORDER BY PaymentDate DESC, PaymentID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (_contractId > 0)
                            cmd.Parameters.AddWithValue("@ContractID", _contractId);
                        if (!string.IsNullOrWhiteSpace(search))
                            cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvLog.DataSource = dt;

                        if (dgvLog.Columns["Amount"] != null)
                            dgvLog.Columns["Amount"].DefaultCellStyle.Format = "₱#,##0.00";
                        if (dgvLog.Columns["TotalAmount"] != null)
                            dgvLog.Columns["TotalAmount"].DefaultCellStyle.Format = "₱#,##0.00";
                        if (dgvLog.Columns["RemainingBalance"] != null)
                            dgvLog.Columns["RemainingBalance"].DefaultCellStyle.Format = "₱#,##0.00";

                        if (dgvLog.Columns["PaymentID"] != null)        dgvLog.Columns["PaymentID"].HeaderText = "TX #";
                        if (dgvLog.Columns["ContractID"] != null)       dgvLog.Columns["ContractID"].HeaderText = "Contract #";
                        if (dgvLog.Columns["CustomerName"] != null)     dgvLog.Columns["CustomerName"].HeaderText = "Customer";
                        if (dgvLog.Columns["ACUnit"] != null)           dgvLog.Columns["ACUnit"].HeaderText = "AC Unit";
                        if (dgvLog.Columns["PaymentDate"] != null)      dgvLog.Columns["PaymentDate"].HeaderText = "Date Paid";
                        if (dgvLog.Columns["PaymentType"] != null)      dgvLog.Columns["PaymentType"].HeaderText = "Type";
                        if (dgvLog.Columns["Amount"] != null)           dgvLog.Columns["Amount"].HeaderText = "Amount";
                        if (dgvLog.Columns["PaymentMethod"] != null)    dgvLog.Columns["PaymentMethod"].HeaderText = "Method";
                        if (dgvLog.Columns["RefReceipt"] != null)       dgvLog.Columns["RefReceipt"].HeaderText = "Ref / Receipt";
                        if (dgvLog.Columns["ReceivedBy"] != null)       dgvLog.Columns["ReceivedBy"].HeaderText = "Received By";
                        if (dgvLog.Columns["ContractStatus"] != null)   dgvLog.Columns["ContractStatus"].HeaderText = "Status";
                        if (dgvLog.Columns["TotalAmount"] != null)      dgvLog.Columns["TotalAmount"].HeaderText = "Contract Total";
                        if (dgvLog.Columns["RemainingBalance"] != null) dgvLog.Columns["RemainingBalance"].HeaderText = "Balance Left";
                        if (dgvLog.Columns["FullyPaidDate"] != null)    dgvLog.Columns["FullyPaidDate"].HeaderText = "Fully Paid Date";
                        if (dgvLog.Columns["PaymentID"] != null)        dgvLog.Columns["PaymentID"].Visible = true;
                        if (dgvLog.Columns["ActionStatus"] != null)     dgvLog.Columns["ActionStatus"].Visible = false;
                        if (dgvLog.Columns["ActionReason"] != null)     dgvLog.Columns["ActionReason"].Visible = false;
                        if (dgvLog.Columns["ActionReviewedBy"] != null) dgvLog.Columns["ActionReviewedBy"].Visible = false;
                        if (dgvLog.Columns["ActionReviewedAt"] != null) dgvLog.Columns["ActionReviewedAt"].Visible = false;
                        if (dgvLog.Columns["ActionType"] != null)       dgvLog.Columns["ActionType"].Visible = false;
                        if (dgvLog.Columns["ActionRequestID"] != null)  dgvLog.Columns["ActionRequestID"].Visible = false;
                        if (dgvLog.Columns["IsVoided"] != null)         dgvLog.Columns["IsVoided"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment log: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadLog();
        }

        private void btnReverse_Click(object sender, EventArgs e)
<<<<<<< HEAD
        {
            if (dgvLog.CurrentRow == null || dgvLog.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Select a payment or sale row first.", "Select a Transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvLog.CurrentRow;
            int contractId = Convert.ToInt32(row.Cells["ContractID"].Value);
            string actionStatus = row.Cells["ActionStatus"].Value?.ToString() ?? "No Action";
            string actionType = row.Cells["ActionType"].Value?.ToString() ?? "";
            string paymentType = row.Cells["PaymentType"].Value?.ToString() ?? "";
            string contractStatus = row.Cells["ContractStatus"].Value?.ToString() ?? "";
            int requestId = row.Cells["ActionRequestID"].Value == DBNull.Value || row.Cells["ActionRequestID"].Value == null
                ? 0 : Convert.ToInt32(row.Cells["ActionRequestID"].Value);
            int paymentId = row.Cells["PaymentID"].Value == DBNull.Value || row.Cells["PaymentID"].Value == null
                ? 0 : Convert.ToInt32(row.Cells["PaymentID"].Value);
            bool isVoided = row.Cells["IsVoided"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["IsVoided"].Value);

            if (string.Equals(actionStatus, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                if (!UserSession.IsAdmin)
                {
                    MessageBox.Show("This request is awaiting administrator review.", "Request Pending", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                ReviewRequest(requestId, actionType, contractId);
                return;
            }

            if (isVoided || string.Equals(contractStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This payment or sale has already been reversed or cancelled.", "Already Processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (paymentId <= 0)
            {
                MessageBox.Show("Refund entries are read-only. Use the contract row to review its cancellation.", "Refund Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool isSaleCancellation = actionType == "SaleCancellation" || paymentType == "Down Payment" || paymentType == "Full Payment";
            string category = isSaleCancellation ? "Cancel" : "Void";
            string reason = FinancialActionDialogs.SelectReason(this, category,
                isSaleCancellation ? "Request Sale Cancellation" : "Request Payment Void");
            if (string.IsNullOrWhiteSpace(reason)) return;

            try
            {
                if (isSaleCancellation)
                {
                    DatabaseHelper.SubmitContractCancellationRequest(contractId, reason, UserSession.FullName);
                    MessageBox.Show("Sale cancellation request submitted. An administrator must review the recorded refund/retained amount before the cancellation is finalized.",
                        "Request Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DatabaseHelper.SubmitPaymentVoidRequest(paymentId, reason, UserSession.FullName);
                    MessageBox.Show("Payment-void request submitted. The original payment remains visible until an administrator approves it.",
                        "Request Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit the reversal request: " + ex.Message, "Reversal Request Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReviewRequest(int requestId, string actionType, int contractId)
        {
            if (requestId <= 0 || !UserSession.IsAdmin) return;
            DialogResult decision = MessageBox.Show("Approve this " + (actionType == "SaleCancellation" ? "sale cancellation" : "payment void") + " request?\n\nChoose No to reject it, or Cancel to leave it pending.",
                "Review Financial Request", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (decision == DialogResult.Cancel) return;

            string notes = "";
            decimal refundAmount = 0m;
            decimal retainedAmount = 0m;
            string refundMethod = "";
            string refundReference = "";
            string retainedReason = "";
            try
            {
                if (decision == DialogResult.No)
                {
                    notes = FinancialActionDialogs.PromptText(this, "Rejection Reason", "Enter why this request is rejected:");
                    if (string.IsNullOrWhiteSpace(notes)) return;
                }
                else if (actionType == "SaleCancellation")
                {
                    decimal totalReceived = GetTotalReceived(contractId);
                    if (!FinancialActionDialogs.ShowCancellationSettlement(this, totalReceived, out refundAmount, out refundMethod, out refundReference, out retainedAmount, out retainedReason))
                        return;
                }

                DatabaseHelper.ReviewFinancialAction(requestId, decision == DialogResult.Yes, UserSession.FullName,
                    notes, refundAmount, refundMethod, refundReference, retainedAmount, retainedReason);
                if (actionType == "PaymentVoid")
                {
                    try
                    {
                        DatabaseHelper.RefreshDelinquencyStatus();
                    }
                    catch (Exception refreshError)
                    {
                        MessageBox.Show("The reversal was recorded, but delinquency status could not be refreshed: " + refreshError.Message,
                            "Refresh Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                MessageBox.Show(decision == DialogResult.Yes ? "The request was approved and recorded." : "The request was rejected and remains in the audit history.",
                    "Review Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not review the financial request: " + ex.Message, "Review Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal GetTotalReceived(int contractId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT COALESCE(SUM(Amount), 0)
                                                        FROM dbo.PaymentTransactions
                                                        WHERE ContractID = @ContractID AND IsVoided = 0", conn))
                {
                    cmd.Parameters.AddWithValue("@ContractID", contractId);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        private void btnViewCustomerId_Click(object sender, EventArgs e)
        {
            int contractId = 0;
            if (dgvLog.CurrentRow != null && dgvLog.Columns.Contains("ContractID") && dgvLog.CurrentRow.Cells["ContractID"].Value != null)
                int.TryParse(dgvLog.CurrentRow.Cells["ContractID"].Value.ToString(), out contractId);

            CustomerIdPhotoHelper.ShowCustomerIdByContractId(this, contractId);
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
=======
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
        {
            if (dgvLog.CurrentRow == null || dgvLog.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Select a payment or sale row first.", "Select a Transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvLog.CurrentRow;
            int contractId = Convert.ToInt32(row.Cells["ContractID"].Value);
            string actionStatus = row.Cells["ActionStatus"].Value?.ToString() ?? "No Action";
            string actionType = row.Cells["ActionType"].Value?.ToString() ?? "";
            string paymentType = row.Cells["PaymentType"].Value?.ToString() ?? "";
            string contractStatus = row.Cells["ContractStatus"].Value?.ToString() ?? "";
            int requestId = row.Cells["ActionRequestID"].Value == DBNull.Value || row.Cells["ActionRequestID"].Value == null
                ? 0 : Convert.ToInt32(row.Cells["ActionRequestID"].Value);
            int paymentId = row.Cells["PaymentID"].Value == DBNull.Value || row.Cells["PaymentID"].Value == null
                ? 0 : Convert.ToInt32(row.Cells["PaymentID"].Value);
            bool isVoided = row.Cells["IsVoided"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["IsVoided"].Value);

            if (string.Equals(actionStatus, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                if (!UserSession.IsAdmin)
                {
                    MessageBox.Show("This request is awaiting administrator review.", "Request Pending", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                ReviewRequest(requestId, actionType, contractId);
                return;
            }

            if (isVoided || string.Equals(contractStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This payment or sale has already been reversed or cancelled.", "Already Processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (paymentId <= 0)
            {
                MessageBox.Show("Refund entries are read-only. Use the contract row to review its cancellation.", "Refund Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool isSaleCancellation = actionType == "SaleCancellation" || paymentType == "Down Payment" || paymentType == "Full Payment";
            string category = isSaleCancellation ? "Cancel" : "Void";
            string reason = FinancialActionDialogs.SelectReason(this, category,
                isSaleCancellation ? "Request Sale Cancellation" : "Request Payment Void");
            if (string.IsNullOrWhiteSpace(reason)) return;

            try
            {
                if (isSaleCancellation)
                {
                    DatabaseHelper.SubmitContractCancellationRequest(contractId, reason, UserSession.FullName);
                    MessageBox.Show("Sale cancellation request submitted. An administrator must review the recorded refund/retained amount before the cancellation is finalized.",
                        "Request Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DatabaseHelper.SubmitPaymentVoidRequest(paymentId, reason, UserSession.FullName);
                    MessageBox.Show("Payment-void request submitted. The original payment remains visible until an administrator approves it.",
                        "Request Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit the reversal request: " + ex.Message, "Reversal Request Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReviewRequest(int requestId, string actionType, int contractId)
        {
            if (requestId <= 0 || !UserSession.IsAdmin) return;
            DialogResult decision = MessageBox.Show("Approve this " + (actionType == "SaleCancellation" ? "sale cancellation" : "payment void") + " request?\n\nChoose No to reject it, or Cancel to leave it pending.",
                "Review Financial Request", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (decision == DialogResult.Cancel) return;

            string notes = "";
            decimal refundAmount = 0m;
            decimal retainedAmount = 0m;
            string refundMethod = "";
            string refundReference = "";
            string retainedReason = "";
            try
            {
                if (decision == DialogResult.No)
                {
                    notes = FinancialActionDialogs.PromptText(this, "Rejection Reason", "Enter why this request is rejected:");
                    if (string.IsNullOrWhiteSpace(notes)) return;
                }
                else if (actionType == "SaleCancellation")
                {
                    decimal totalReceived = GetTotalReceived(contractId);
                    if (!FinancialActionDialogs.ShowCancellationSettlement(this, totalReceived, out refundAmount, out refundMethod, out refundReference, out retainedAmount, out retainedReason))
                        return;
                }

                DatabaseHelper.ReviewFinancialAction(requestId, decision == DialogResult.Yes, UserSession.FullName,
                    notes, refundAmount, refundMethod, refundReference, retainedAmount, retainedReason);
                if (actionType == "PaymentVoid")
                {
                    try
                    {
                        DatabaseHelper.RefreshDelinquencyStatus();
                    }
                    catch (Exception refreshError)
                    {
                        MessageBox.Show("The reversal was recorded, but delinquency status could not be refreshed: " + refreshError.Message,
                            "Refresh Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                MessageBox.Show(decision == DialogResult.Yes ? "The request was approved and recorded." : "The request was rejected and remains in the audit history.",
                    "Review Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not review the financial request: " + ex.Message, "Review Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
<<<<<<< HEAD
    }

    internal static class FinancialActionDialogs
    {
        public static string SelectReason(IWin32Window owner, string category, string title)
        {
            var reasons = new List<string>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT ReasonText FROM dbo.StatusReasons
                                                        WHERE Category = @Category AND IsActive = 1
                                                        ORDER BY ReasonText", conn))
                {
                    cmd.Parameters.AddWithValue("@Category", category);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) reasons.Add(reader.GetString(0));
                }
            }

            using (var dialog = new Form())
            using (var label = new Label())
            using (var reasonsCombo = new ComboBox())
            using (var detailLabel = new Label())
            using (var details = new TextBox())
            using (var accept = new Button())
            using (var cancel = new Button())
            {
                dialog.Text = title;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(460, 220);
                label.Text = "Select a reason, then add any useful details:";
                label.SetBounds(16, 16, 428, 24);
                reasonsCombo.DropDownStyle = ComboBoxStyle.DropDownList;
                reasonsCombo.Items.AddRange(reasons.ToArray());
                reasonsCombo.Items.Add("Other (enter reason below)");
                reasonsCombo.SetBounds(16, 46, 428, 26);
                if (reasonsCombo.Items.Count > 0) reasonsCombo.SelectedIndex = 0;
                detailLabel.Text = "Details / custom reason:";
                detailLabel.SetBounds(16, 82, 428, 20);
                details.Multiline = true;
                details.MaxLength = 250;
                details.ScrollBars = ScrollBars.Vertical;
                details.SetBounds(16, 104, 428, 64);
                accept.Text = "Continue";
                accept.SetBounds(258, 180, 90, 28);
                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(354, 180, 90, 28);
                accept.Click += (sender, args) =>
                {
                    bool custom = reasonsCombo.SelectedItem == null || reasonsCombo.SelectedItem.ToString().StartsWith("Other", StringComparison.Ordinal);
                    if (custom && string.IsNullOrWhiteSpace(details.Text))
                    {
                        MessageBox.Show(dialog, "Enter a reason before continuing.", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                dialog.Controls.AddRange(new Control[] { label, reasonsCombo, detailLabel, details, accept, cancel });
                dialog.AcceptButton = accept;
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(owner) != DialogResult.OK) return "";
                string selected = reasonsCombo.SelectedItem == null || reasonsCombo.SelectedItem.ToString().StartsWith("Other", StringComparison.Ordinal)
                    ? details.Text.Trim()
                    : reasonsCombo.SelectedItem.ToString();
                string extra = details.Text.Trim();
                if (reasonsCombo.SelectedItem != null && !reasonsCombo.SelectedItem.ToString().StartsWith("Other", StringComparison.Ordinal) && extra.Length > 0)
                    selected += " - " + extra;
                return selected;
            }
        }

        public static string PromptText(IWin32Window owner, string title, string prompt)
        {
            using (var dialog = new Form())
            using (var label = new Label())
            using (var details = new TextBox())
            using (var accept = new Button())
            using (var cancel = new Button())
            {
                dialog.Text = title;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(460, 185);
                label.Text = prompt;
                label.SetBounds(16, 16, 428, 24);
                details.Multiline = true;
                details.MaxLength = 500;
                details.ScrollBars = ScrollBars.Vertical;
                details.SetBounds(16, 46, 428, 82);
                accept.Text = "Continue";
                accept.SetBounds(258, 145, 90, 28);
                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(354, 145, 90, 28);
                accept.Click += (sender, args) =>
                {
                    if (string.IsNullOrWhiteSpace(details.Text))
                    {
                        MessageBox.Show(dialog, "A reason is required.", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                dialog.Controls.AddRange(new Control[] { label, details, accept, cancel });
                dialog.AcceptButton = accept;
                dialog.CancelButton = cancel;
                return dialog.ShowDialog(owner) == DialogResult.OK ? details.Text.Trim() : "";
            }
        }

        public static bool ShowCancellationSettlement(IWin32Window owner, decimal totalReceived,
            out decimal refundAmount, out string refundMethod, out string refundReference,
            out decimal retainedAmount, out string retainedReason)
        {
            refundAmount = 0m;
            refundMethod = "";
            refundReference = "";
            retainedAmount = 0m;
            retainedReason = "";
            var methods = new List<string>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT MethodName FROM dbo.PaymentMethods WHERE IsActive = 1 ORDER BY SortOrder, MethodName", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                    while (reader.Read()) methods.Add(reader.GetString(0));
            }
            if (totalReceived < 0m) throw new InvalidOperationException("The amount received cannot be negative.");
            decimal resultRefundAmount = 0m;
            string resultRefundMethod = "";
            string resultRefundReference = "";
            decimal resultRetainedAmount = 0m;
            string resultRetainedReason = "";

            using (var dialog = new Form())
            using (var instructions = new Label())
            using (var receivedLabel = new Label())
            using (var refundLabel = new Label())
            using (var refund = new NumericUpDown())
            using (var retainedLabel = new Label())
            using (var methodLabel = new Label())
            using (var method = new ComboBox())
            using (var referenceLabel = new Label())
            using (var reference = new TextBox())
            using (var reasonLabel = new Label())
            using (var retainedReasonBox = new TextBox())
            using (var accept = new Button())
            using (var cancel = new Button())
            {
                dialog.Text = "Reconcile Customer Funds";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(560, 355);
                instructions.Text = "Enter the refund actually issued. The remainder is recorded as retained and needs a reason. Follow the signed agreement and applicable consumer rules.";
                instructions.SetBounds(16, 12, 528, 48);
                receivedLabel.Text = "Recorded received: ₱" + totalReceived.ToString("N2");
                receivedLabel.SetBounds(16, 67, 528, 22);
                refundLabel.Text = "Refund amount:";
                refundLabel.SetBounds(16, 98, 150, 22);
                refund.DecimalPlaces = 2;
                refund.Maximum = totalReceived;
                refund.Increment = 0.01m;
                refund.SetBounds(170, 95, 160, 24);
                retainedLabel.SetBounds(340, 98, 200, 22);
                methodLabel.Text = "Refund method:";
                methodLabel.SetBounds(16, 135, 150, 22);
                method.DropDownStyle = ComboBoxStyle.DropDownList;
                method.Items.AddRange(methods.ToArray());
                method.SetBounds(170, 132, 180, 24);
                if (method.Items.Count > 0) method.SelectedIndex = 0;
                referenceLabel.Text = "Refund receipt / reference:";
                referenceLabel.SetBounds(16, 171, 150, 22);
                reference.MaxLength = 150;
                reference.SetBounds(170, 168, 374, 24);
                reasonLabel.Text = "Reason for retained amount:";
                reasonLabel.SetBounds(16, 207, 220, 22);
                retainedReasonBox.SetBounds(16, 231, 528, 55);
                retainedReasonBox.Multiline = true;
                retainedReasonBox.MaxLength = 500;
                retainedReasonBox.ScrollBars = ScrollBars.Vertical;
                accept.Text = "Record and Approve";
                accept.SetBounds(330, 310, 120, 28);
                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(454, 310, 90, 28);
                Action updateRetained = () =>
                {
                    decimal currentRetained = totalReceived - refund.Value;
                    retainedLabel.Text = "Retained: ₱" + currentRetained.ToString("N2");
                    method.Enabled = refund.Value > 0m;
                    reference.Enabled = refund.Value > 0m;
                    reasonLabel.Enabled = currentRetained > 0m;
                    retainedReasonBox.Enabled = currentRetained > 0m;
                };
                refund.ValueChanged += (sender, args) => updateRetained();
                updateRetained();
                accept.Click += (sender, args) =>
                {
                    decimal retained = totalReceived - refund.Value;
                    if (refund.Value > 0m && (method.SelectedItem == null || string.IsNullOrWhiteSpace(reference.Text)))
                    {
                        MessageBox.Show(dialog, "Enter the refund method and receipt/reference for the amount actually returned.", dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (retained > 0m && string.IsNullOrWhiteSpace(retainedReasonBox.Text))
                    {
                        MessageBox.Show(dialog, "Enter the reason and agreement/policy basis for the amount retained.", dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    resultRefundAmount = refund.Value;
                    resultRefundMethod = method.SelectedItem == null ? "" : method.SelectedItem.ToString();
                    resultRefundReference = reference.Text.Trim();
                    resultRetainedAmount = retained;
                    resultRetainedReason = retainedReasonBox.Text.Trim();
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                dialog.Controls.AddRange(new Control[] { instructions, receivedLabel, refundLabel, refund, retainedLabel,
                    methodLabel, method, referenceLabel, reference, reasonLabel, retainedReasonBox, accept, cancel });
                dialog.AcceptButton = accept;
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                refundAmount = resultRefundAmount;
                refundMethod = resultRefundMethod;
                refundReference = resultRefundReference;
                retainedAmount = resultRetainedAmount;
                retainedReason = resultRetainedReason;
                return true;
            }
        }
    }
}
=======

        private decimal GetTotalReceived(int contractId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT COALESCE(SUM(Amount), 0)
                                                        FROM dbo.PaymentTransactions
                                                        WHERE ContractID = @ContractID AND IsVoided = 0", conn))
                {
                    cmd.Parameters.AddWithValue("@ContractID", contractId);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        private void btnViewCustomerId_Click(object sender, EventArgs e)
        {
            int contractId = 0;
            if (dgvLog.CurrentRow != null && dgvLog.Columns.Contains("ContractID") && dgvLog.CurrentRow.Cells["ContractID"].Value != null)
                int.TryParse(dgvLog.CurrentRow.Cells["ContractID"].Value.ToString(), out contractId);

            CustomerIdPhotoHelper.ShowCustomerIdByContractId(this, contractId);
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLog();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadLog();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }

    internal static class FinancialActionDialogs
    {
        public static string SelectReason(IWin32Window owner, string category, string title)
        {
            var reasons = new List<string>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT ReasonText FROM dbo.StatusReasons
                                                        WHERE Category = @Category AND IsActive = 1
                                                        ORDER BY ReasonText", conn))
                {
                    cmd.Parameters.AddWithValue("@Category", category);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) reasons.Add(reader.GetString(0));
                }
            }

            using (var dialog = new Form())
            using (var label = new Label())
            using (var reasonsCombo = new ComboBox())
            using (var detailLabel = new Label())
            using (var details = new TextBox())
            using (var accept = new Button())
            using (var cancel = new Button())
            {
                dialog.Text = title;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(460, 220);
                label.Text = "Select a reason, then add any useful details:";
                label.SetBounds(16, 16, 428, 24);
                reasonsCombo.DropDownStyle = ComboBoxStyle.DropDownList;
                reasonsCombo.Items.AddRange(reasons.ToArray());
                reasonsCombo.Items.Add("Other (enter reason below)");
                reasonsCombo.SetBounds(16, 46, 428, 26);
                if (reasonsCombo.Items.Count > 0) reasonsCombo.SelectedIndex = 0;
                detailLabel.Text = "Details / custom reason:";
                detailLabel.SetBounds(16, 82, 428, 20);
                details.Multiline = true;
                details.MaxLength = 250;
                details.ScrollBars = ScrollBars.Vertical;
                details.SetBounds(16, 104, 428, 64);
                accept.Text = "Continue";
                accept.SetBounds(258, 180, 90, 28);
                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(354, 180, 90, 28);
                accept.Click += (sender, args) =>
                {
                    bool custom = reasonsCombo.SelectedItem == null || reasonsCombo.SelectedItem.ToString().StartsWith("Other", StringComparison.Ordinal);
                    if (custom && string.IsNullOrWhiteSpace(details.Text))
                    {
                        MessageBox.Show(dialog, "Enter a reason before continuing.", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                dialog.Controls.AddRange(new Control[] { label, reasonsCombo, detailLabel, details, accept, cancel });
                dialog.AcceptButton = accept;
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(owner) != DialogResult.OK) return "";
                string selected = reasonsCombo.SelectedItem == null || reasonsCombo.SelectedItem.ToString().StartsWith("Other", StringComparison.Ordinal)
                    ? details.Text.Trim()
                    : reasonsCombo.SelectedItem.ToString();
                string extra = details.Text.Trim();
                if (reasonsCombo.SelectedItem != null && !reasonsCombo.SelectedItem.ToString().StartsWith("Other", StringComparison.Ordinal) && extra.Length > 0)
                    selected += " - " + extra;
                return selected;
            }
        }

        public static string PromptText(IWin32Window owner, string title, string prompt)
        {
            using (var dialog = new Form())
            using (var label = new Label())
            using (var details = new TextBox())
            using (var accept = new Button())
            using (var cancel = new Button())
            {
                dialog.Text = title;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(460, 185);
                label.Text = prompt;
                label.SetBounds(16, 16, 428, 24);
                details.Multiline = true;
                details.MaxLength = 500;
                details.ScrollBars = ScrollBars.Vertical;
                details.SetBounds(16, 46, 428, 82);
                accept.Text = "Continue";
                accept.SetBounds(258, 145, 90, 28);
                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(354, 145, 90, 28);
                accept.Click += (sender, args) =>
                {
                    if (string.IsNullOrWhiteSpace(details.Text))
                    {
                        MessageBox.Show(dialog, "A reason is required.", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                dialog.Controls.AddRange(new Control[] { label, details, accept, cancel });
                dialog.AcceptButton = accept;
                dialog.CancelButton = cancel;
                return dialog.ShowDialog(owner) == DialogResult.OK ? details.Text.Trim() : "";
            }
        }

        public static bool ShowCancellationSettlement(IWin32Window owner, decimal totalReceived,
            out decimal refundAmount, out string refundMethod, out string refundReference,
            out decimal retainedAmount, out string retainedReason)
        {
            refundAmount = 0m;
            refundMethod = "";
            refundReference = "";
            retainedAmount = 0m;
            retainedReason = "";
            var methods = new List<string>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT MethodName FROM dbo.PaymentMethods WHERE IsActive = 1 ORDER BY SortOrder, MethodName", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                    while (reader.Read()) methods.Add(reader.GetString(0));
            }
            if (totalReceived < 0m) throw new InvalidOperationException("The amount received cannot be negative.");
            decimal resultRefundAmount = 0m;
            string resultRefundMethod = "";
            string resultRefundReference = "";
            decimal resultRetainedAmount = 0m;
            string resultRetainedReason = "";

            using (var dialog = new Form())
            using (var instructions = new Label())
            using (var receivedLabel = new Label())
            using (var refundLabel = new Label())
            using (var refund = new NumericUpDown())
            using (var retainedLabel = new Label())
            using (var methodLabel = new Label())
            using (var method = new ComboBox())
            using (var referenceLabel = new Label())
            using (var reference = new TextBox())
            using (var reasonLabel = new Label())
            using (var retainedReasonBox = new TextBox())
            using (var accept = new Button())
            using (var cancel = new Button())
            {
                dialog.Text = "Reconcile Customer Funds";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(560, 355);
                instructions.Text = "Enter the refund actually issued. The remainder is recorded as retained and needs a reason. Follow the signed agreement and applicable consumer rules.";
                instructions.SetBounds(16, 12, 528, 48);
                receivedLabel.Text = "Recorded received: ₱" + totalReceived.ToString("N2");
                receivedLabel.SetBounds(16, 67, 528, 22);
                refundLabel.Text = "Refund amount:";
                refundLabel.SetBounds(16, 98, 150, 22);
                refund.DecimalPlaces = 2;
                refund.Maximum = totalReceived;
                refund.Increment = 0.01m;
                refund.SetBounds(170, 95, 160, 24);
                retainedLabel.SetBounds(340, 98, 200, 22);
                methodLabel.Text = "Refund method:";
                methodLabel.SetBounds(16, 135, 150, 22);
                method.DropDownStyle = ComboBoxStyle.DropDownList;
                method.Items.AddRange(methods.ToArray());
                method.SetBounds(170, 132, 180, 24);
                if (method.Items.Count > 0) method.SelectedIndex = 0;
                referenceLabel.Text = "Refund receipt / reference:";
                referenceLabel.SetBounds(16, 171, 150, 22);
                reference.MaxLength = 150;
                reference.SetBounds(170, 168, 374, 24);
                reasonLabel.Text = "Reason for retained amount:";
                reasonLabel.SetBounds(16, 207, 220, 22);
                retainedReasonBox.SetBounds(16, 231, 528, 55);
                retainedReasonBox.Multiline = true;
                retainedReasonBox.MaxLength = 500;
                retainedReasonBox.ScrollBars = ScrollBars.Vertical;
                accept.Text = "Record and Approve";
                accept.SetBounds(330, 310, 120, 28);
                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(454, 310, 90, 28);
                Action updateRetained = () =>
                {
                    decimal currentRetained = totalReceived - refund.Value;
                    retainedLabel.Text = "Retained: ₱" + currentRetained.ToString("N2");
                    method.Enabled = refund.Value > 0m;
                    reference.Enabled = refund.Value > 0m;
                    reasonLabel.Enabled = currentRetained > 0m;
                    retainedReasonBox.Enabled = currentRetained > 0m;
                };
                refund.ValueChanged += (sender, args) => updateRetained();
                updateRetained();
                accept.Click += (sender, args) =>
                {
                    decimal retained = totalReceived - refund.Value;
                    if (refund.Value > 0m && (method.SelectedItem == null || string.IsNullOrWhiteSpace(reference.Text)))
                    {
                        MessageBox.Show(dialog, "Enter the refund method and receipt/reference for the amount actually returned.", dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (retained > 0m && string.IsNullOrWhiteSpace(retainedReasonBox.Text))
                    {
                        MessageBox.Show(dialog, "Enter the reason and agreement/policy basis for the amount retained.", dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    resultRefundAmount = refund.Value;
                    resultRefundMethod = method.SelectedItem == null ? "" : method.SelectedItem.ToString();
                    resultRefundReference = reference.Text.Trim();
                    resultRetainedAmount = retained;
                    resultRetainedReason = retainedReasonBox.Text.Trim();
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                dialog.Controls.AddRange(new Control[] { instructions, receivedLabel, refundLabel, refund, retainedLabel,
                    methodLabel, method, referenceLabel, reference, reasonLabel, retainedReasonBox, accept, cancel });
                dialog.AcceptButton = accept;
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                refundAmount = resultRefundAmount;
                refundMethod = resultRefundMethod;
                refundReference = resultRefundReference;
                retainedAmount = resultRetainedAmount;
                retainedReason = resultRetainedReason;
                return true;
            }
        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
