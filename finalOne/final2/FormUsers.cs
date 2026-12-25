<<<<<<< HEAD
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormUsers : Form
    {
        public FormUsers()
        {
            InitializeComponent();
        }

        private void FormUsers_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            UiStyleHelper.StyleAllDataGridViews(this);
            UiStyleHelper.ApplyCardBorder(grpUserDetails);
            UiStyleHelper.ApplyCardBorder(grpUsersList);
            cmbRole.SelectedIndex = 1; // Default to Staff
            LoadUsers();
        }

        public void LoadUsers()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT UserID, Username, FullName, Role, IsActive, CreatedAt 
                                     FROM Users
                                     WHERE Role IN ('Admin', 'Staff', 'Staff/Cashier')
                                     ORDER BY Role, Username";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    colUserID.DataPropertyName = "UserID";
                    colUsername.DataPropertyName = "Username";
                    colFullName.DataPropertyName = "FullName";
                    colRole.DataPropertyName = "Role";
                    colIsActive.DataPropertyName = "IsActive";
                    colCreated.DataPropertyName = "CreatedAt";

                    dgvUsers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.DataSource is DataTable dt && e.RowIndex < dt.Rows.Count)
            {
                DataRow row = ((DataRowView)dgvUsers.Rows[e.RowIndex].DataBoundItem).Row;
                txtUsername.Text = row["Username"]?.ToString();
                txtFullName.Text = row["FullName"]?.ToString();
                string roleValue = row["Role"]?.ToString();
                if (roleValue == "Staff/Cashier") roleValue = "Staff";
                cmbRole.Text = roleValue;
                chkIsActive.Checked = Convert.ToBoolean(row["IsActive"]);

                txtPassword.Clear();
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = cmbRole.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please fill in Username, Password, and Full Name!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Users (Username, Password, FullName, Role, IsActive)
                                     VALUES (@Username, @Password, @FullName, @Role, @Active)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Role", role);
                        cmd.Parameters.AddWithValue("@Active", chkIsActive.Checked);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"User account '{username}' created successfully with role '{role}'!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClear_Click(null, null);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Username already exists or database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user from the table to update!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["colUserID"].Value);
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = cmbRole.Text;
            string newPassword = txtPassword.Text.Trim();

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Users 
                                     SET Username = @Username, 
                                         FullName = @FullName, 
                                         Role = @Role, 
                                         IsActive = @Active";

                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        query += ", Password = @Password";
                    }

                    query += " WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", selectedUserId);
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Role", role);
                        cmd.Parameters.AddWithValue("@Active", chkIsActive.Checked);

                        if (!string.IsNullOrEmpty(newPassword))
                            cmd.Parameters.AddWithValue("@Password", newPassword);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClear_Click(null, null);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            int selectedUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["colUserID"].Value);
            bool currentActive = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["colIsActive"].Value);
            bool newStatus = !currentActive;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Users SET IsActive = @Active WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Active", newStatus);
                        cmd.Parameters.AddWithValue("@UserID", selectedUserId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cmbRole.SelectedIndex = 1;
            chkIsActive.Checked = true;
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
    public partial class FormUsers : Form
    {
        public FormUsers()
        {
            InitializeComponent();
        }

        private void FormUsers_Load(object sender, EventArgs e)
        {
            try { DatabaseHelper.EnsureEnterpriseSchema(); } catch { }
            UiStyleHelper.StyleAllDataGridViews(this);
            UiStyleHelper.ApplyCardBorder(grpUserDetails);
            UiStyleHelper.ApplyCardBorder(grpUsersList);
            cmbRole.SelectedIndex = 1; // Default to Staff
            LoadUsers();
        }

        public void LoadUsers()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT UserID, Username, FullName, Role, IsActive, CreatedAt 
                                     FROM Users
                                     WHERE Role IN ('Admin', 'Staff', 'Staff/Cashier')
                                     ORDER BY Role, Username";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    colUserID.DataPropertyName = "UserID";
                    colUsername.DataPropertyName = "Username";
                    colFullName.DataPropertyName = "FullName";
                    colRole.DataPropertyName = "Role";
                    colIsActive.DataPropertyName = "IsActive";
                    colCreated.DataPropertyName = "CreatedAt";

                    dgvUsers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.DataSource is DataTable dt && e.RowIndex < dt.Rows.Count)
            {
                DataRow row = ((DataRowView)dgvUsers.Rows[e.RowIndex].DataBoundItem).Row;
                txtUsername.Text = row["Username"]?.ToString();
                txtFullName.Text = row["FullName"]?.ToString();
                string roleValue = row["Role"]?.ToString();
                if (roleValue == "Staff/Cashier") roleValue = "Staff";
                cmbRole.Text = roleValue;
                chkIsActive.Checked = Convert.ToBoolean(row["IsActive"]);

                txtPassword.Clear();
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = cmbRole.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please fill in Username, Password, and Full Name!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Users (Username, Password, FullName, Role, IsActive)
                                     VALUES (@Username, @Password, @FullName, @Role, @Active)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Role", role);
                        cmd.Parameters.AddWithValue("@Active", chkIsActive.Checked);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"User account '{username}' created successfully with role '{role}'!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClear_Click(null, null);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Username already exists or database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user from the table to update!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["colUserID"].Value);
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = cmbRole.Text;
            string newPassword = txtPassword.Text.Trim();

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Users 
                                     SET Username = @Username, 
                                         FullName = @FullName, 
                                         Role = @Role, 
                                         IsActive = @Active";

                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        query += ", Password = @Password";
                    }

                    query += " WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", selectedUserId);
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Role", role);
                        cmd.Parameters.AddWithValue("@Active", chkIsActive.Checked);

                        if (!string.IsNullOrEmpty(newPassword))
                            cmd.Parameters.AddWithValue("@Password", newPassword);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClear_Click(null, null);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            int selectedUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["colUserID"].Value);
            bool currentActive = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["colIsActive"].Value);
            bool newStatus = !currentActive;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Users SET IsActive = @Active WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Active", newStatus);
                        cmd.Parameters.AddWithValue("@UserID", selectedUserId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cmbRole.SelectedIndex = 1;
            chkIsActive.Checked = true;
        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
