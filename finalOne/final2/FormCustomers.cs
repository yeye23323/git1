using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace test1
{
    public partial class FormCustomers : Form
    {
        private int selectedCustomerId = 0;
        private byte[] idFrontBytes = null;
        private byte[] idBackBytes = null;
        private string selectedCustomerFallbackId = "";

        public FormCustomers()
        {
            InitializeComponent();
        }

        private void FormCustomers_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            UiStyleHelper.StyleAllDataGridViews(this);
            cmbStatus.SelectedIndex = 0; // Default: Good Standing

            colID.DataPropertyName = "CustomerID";
            colName.DataPropertyName = "FullName";
            colContact.DataPropertyName = "ContactNumber";
            colEmail.DataPropertyName = "Email";
            colAddress.DataPropertyName = "InstallationAddress";
            colValidID.DataPropertyName = "ValidIDInfo";
            colServiceArea.DataPropertyName = "ServiceArea";
            colDateReg.DataPropertyName = "DateRegistered";
            colStatus.DataPropertyName = "CustomerStatus";

            UpdateIdPhotoButtonLabel();

            LoadValidIDTypes();
            LoadServiceAreas();
            LoadCustomerData();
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
                        while (r.Read())
                            cmbIdType.Items.Add(r["IDTypeName"].ToString());
                    }
                }
            }
            catch { }
            cmbIdType.SelectedIndex = 0;
        }

        private void LoadServiceAreas()
        {
            cmbServiceArea.Items.Clear();
            cmbServiceArea.Items.Add("-- (Unspecified Area) --");
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT AreaName + ', ' + CityMunicipality AS AreaLabel FROM ServiceAreas WHERE IsActive = 1 ORDER BY CityMunicipality, AreaName", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            cmbServiceArea.Items.Add(r["AreaLabel"].ToString());
                    }
                }
            }
            catch { }
            cmbServiceArea.SelectedIndex = 0;
        }

        public void LoadCustomerData(string search = "")
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT CustomerID, FullName, ContactNumber, Email, InstallationAddress,
                                            ValidIDInfo, ValidIDType, ServiceArea, DateRegistered,
                                            CASE WHEN CustomerStatus = 'Blacklisted' THEN 'Good Standing' ELSE CustomerStatus END AS CustomerStatus
                                     FROM Customers
                                     WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += " AND (FullName LIKE @search OR InstallationAddress LIKE @search OR ContactNumber LIKE @search OR Email LIKE @search OR ServiceArea LIKE @search)";
                    }

                    query += " ORDER BY CustomerID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + search.Trim() + "%");
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvCustomers.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateIdPhotoButtonLabel()
        {
            btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(idFrontBytes, idBackBytes, readOnly: false);
        }

        private string GetSelectedIdType()
        {
            return cmbIdType.SelectedIndex > 0 ? cmbIdType.SelectedItem.ToString() : null;
        }

        private string BuildValidIDString()
        {
            return CustomerIdPhotoHelper.BuildIdSummary(GetSelectedIdType(), idFrontBytes, idBackBytes, selectedCustomerFallbackId);
        }

        private void btnIdPhotos_Click(object sender, EventArgs e)
        {
            string title = string.IsNullOrWhiteSpace(txtName.Text)
                ? "Upload Valid ID Photos (Front & Back)"
                : $"Valid ID Photos — {txtName.Text.Trim()}";
            string sub = $"Selected ID Type: {(GetSelectedIdType() ?? "Unspecified")}";
            if (CustomerIdPhotoHelper.ShowUploadOrEditDialog(this, title, sub, ref idFrontBytes, ref idBackBytes, allowEdit: true))
            {
                btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(idFrontBytes, idBackBytes, readOnly: false);
            }
        }

        private void btnViewID_Click(object sender, EventArgs e)
        {
            int custId = selectedCustomerId;
            if (custId <= 0 && dgvCustomers.CurrentRow != null && dgvCustomers.CurrentRow.Cells["colID"].Value != null)
                int.TryParse(dgvCustomers.CurrentRow.Cells["colID"].Value.ToString(), out custId);

            CustomerIdPhotoHelper.ShowCustomerIdByCustomerId(this, custId);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the customer's Full Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Please enter a valid Contact Number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContact.Focus();
                return;
            }

            string status = cmbStatus.SelectedItem != null ? cmbStatus.SelectedItem.ToString() : "Good Standing";
            string statusReason = null;

            string validIdType = GetSelectedIdType();
            string validIdInfo = BuildValidIDString();
            string email = txtEmail.Text.Trim();
            string serviceArea = cmbServiceArea.SelectedIndex > 0 ? cmbServiceArea.SelectedItem.ToString() : null;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string insertQuery = @"INSERT INTO Customers (FullName, ContactNumber, Email, InstallationAddress, ValidIDType, ValidIDInfo, ValidIDFront, ValidIDBack, ServiceArea, DateRegistered, CustomerStatus, StatusReason)
                                          VALUES (@FullName, @ContactNumber, @Email, @InstallationAddress, @ValidIDType, @ValidIDInfo, @ValidIDFront, @ValidIDBack, @ServiceArea, GETDATE(), @CustomerStatus, @StatusReason)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ContactNumber", txtContact.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                        cmd.Parameters.AddWithValue("@InstallationAddress", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@ValidIDType", string.IsNullOrWhiteSpace(validIdType) ? (object)DBNull.Value : validIdType);
                        cmd.Parameters.AddWithValue("@ValidIDInfo", string.IsNullOrWhiteSpace(validIdInfo) ? (object)DBNull.Value : validIdInfo);
                        cmd.Parameters.Add("@ValidIDFront", SqlDbType.VarBinary, -1).Value = (object)idFrontBytes ?? DBNull.Value;
                        cmd.Parameters.Add("@ValidIDBack", SqlDbType.VarBinary, -1).Value = (object)idBackBytes ?? DBNull.Value;
                        cmd.Parameters.AddWithValue("@ServiceArea", string.IsNullOrWhiteSpace(serviceArea) ? (object)DBNull.Value : serviceArea);
                        cmd.Parameters.AddWithValue("@CustomerStatus", status);
                        cmd.Parameters.AddWithValue("@StatusReason", string.IsNullOrWhiteSpace(statusReason) ? (object)DBNull.Value : statusReason);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadCustomerData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId <= 0)
            {
                MessageBox.Show("Please select a customer from the table first.", "Select Customer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the customer's Full Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            string status = cmbStatus.SelectedItem != null ? cmbStatus.SelectedItem.ToString() : "Good Standing";
            string statusReason = null;

            string validIdType = GetSelectedIdType();
            string validIdInfo = BuildValidIDString();
            string email = txtEmail.Text.Trim();
            string serviceArea = cmbServiceArea.SelectedIndex > 0 ? cmbServiceArea.SelectedItem.ToString() : null;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string updateQuery = @"UPDATE Customers 
                                          SET FullName = @FullName, 
                                              ContactNumber = @ContactNumber, 
                                              Email = @Email,
                                              InstallationAddress = @InstallationAddress, 
                                              ValidIDType = @ValidIDType,
                                              ValidIDInfo = @ValidIDInfo, 
                                              ValidIDFront = @ValidIDFront,
                                              ValidIDBack = @ValidIDBack,
                                              ServiceArea = @ServiceArea,
                                              CustomerStatus = @CustomerStatus,
                                              StatusReason = @StatusReason
                                          WHERE CustomerID = @CustomerID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", selectedCustomerId);
                        cmd.Parameters.AddWithValue("@FullName", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ContactNumber", txtContact.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                        cmd.Parameters.AddWithValue("@InstallationAddress", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@ValidIDType", string.IsNullOrWhiteSpace(validIdType) ? (object)DBNull.Value : validIdType);
                        cmd.Parameters.AddWithValue("@ValidIDInfo", string.IsNullOrWhiteSpace(validIdInfo) ? (object)DBNull.Value : validIdInfo);
                        cmd.Parameters.Add("@ValidIDFront", SqlDbType.VarBinary, -1).Value = (object)idFrontBytes ?? DBNull.Value;
                        cmd.Parameters.Add("@ValidIDBack", SqlDbType.VarBinary, -1).Value = (object)idBackBytes ?? DBNull.Value;
                        cmd.Parameters.AddWithValue("@ServiceArea", string.IsNullOrWhiteSpace(serviceArea) ? (object)DBNull.Value : serviceArea);
                        cmd.Parameters.AddWithValue("@CustomerStatus", status);
                        cmd.Parameters.AddWithValue("@StatusReason", string.IsNullOrWhiteSpace(statusReason) ? (object)DBNull.Value : statusReason);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadCustomerData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCustomers.CurrentRow == null) return;

            try
            {
                DataGridViewRow row = dgvCustomers.CurrentRow;
                selectedCustomerId = Convert.ToInt32(row.Cells["colID"].Value);
                txtName.Text = row.Cells["colName"].Value?.ToString() ?? "";
                txtContact.Text = row.Cells["colContact"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["colEmail"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["colAddress"].Value?.ToString() ?? "";

                string rawId = row.Cells["colValidID"].Value?.ToString() ?? "";
                selectedCustomerFallbackId = rawId;
                idFrontBytes = null;
                idBackBytes = null;
                string storedType = "";

                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT ValidIDType, ValidIDFront, ValidIDBack FROM Customers WHERE CustomerID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedCustomerId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                storedType = r["ValidIDType"] == DBNull.Value ? "" : r["ValidIDType"].ToString();
                                idFrontBytes = r["ValidIDFront"] == DBNull.Value ? null : (byte[])r["ValidIDFront"];
                                idBackBytes = r["ValidIDBack"] == DBNull.Value ? null : (byte[])r["ValidIDBack"];
                            }
                        }
                    }
                }

                cmbIdType.SelectedIndex = 0;
                if (!string.IsNullOrWhiteSpace(storedType))
                {
                    int idIdx = cmbIdType.FindStringExact(storedType);
                    if (idIdx > 0) cmbIdType.SelectedIndex = idIdx;
                }
                else
                {
                    int colonIdx = rawId.IndexOf(": ");
                    string prefix = colonIdx > 0 ? rawId.Substring(0, colonIdx).Trim() : rawId.Trim();
                    int idIdx = cmbIdType.FindStringExact(prefix);
                    if (idIdx > 0) cmbIdType.SelectedIndex = idIdx;
                }
                btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(idFrontBytes, idBackBytes, readOnly: false);

                string area = row.Cells["colServiceArea"].Value?.ToString() ?? "";
                int areaIdx = !string.IsNullOrWhiteSpace(area) ? cmbServiceArea.FindStringExact(area) : 0;
                cmbServiceArea.SelectedIndex = areaIdx >= 0 ? areaIdx : 0;

                string status = row.Cells["colStatus"].Value?.ToString() ?? "Good Standing";
                int idx = cmbStatus.FindStringExact(status);
                if (idx >= 0) cmbStatus.SelectedIndex = idx;
                else cmbStatus.SelectedIndex = 0;
            }
            catch
            {
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadValidIDTypes();
            LoadServiceAreas();
            ClearForm();
            LoadCustomerData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomerData(txtSearch.Text);
        }

        private void ClearForm()
        {
            selectedCustomerId = 0;
            selectedCustomerFallbackId = "";
            idFrontBytes = null;
            idBackBytes = null;
            txtName.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            btnIdPhotos.Text = CustomerIdPhotoHelper.GetUploadButtonText(null, null, readOnly: false);
            if (cmbIdType.Items.Count > 0) cmbIdType.SelectedIndex = 0;
            if (cmbServiceArea.Items.Count > 0) cmbServiceArea.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }
    }
}
