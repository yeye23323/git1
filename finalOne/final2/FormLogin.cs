<<<<<<< HEAD
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter both username and password.";
                lblError.Visible = true;
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT UserID, Username, FullName, Role, IsActive 
                                     FROM Users 
                                     WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool isActive = Convert.ToBoolean(reader["IsActive"]);
                                if (!isActive)
                                {
                                    lblError.Text = "This account is deactivated. Contact Admin.";
                                    lblError.Visible = true;
                                    return;
                                }

                                // Set user session details
                                UserSession.UserID = Convert.ToInt32(reader["UserID"]);
                                UserSession.Username = reader["Username"].ToString();
                                UserSession.FullName = reader["FullName"].ToString();
                                UserSession.Role = reader["Role"].ToString();
                            }
                            else
                            {
                                lblError.Text = "Invalid username or password!";
                                lblError.Visible = true;
                                txtPassword.Clear();
                                txtPassword.Focus();
                                return;
                            }
                        }
                    }

                    DatabaseHelper.EnsureEnterpriseSchema();
                    FormMain main = new FormMain();
                    main.FormClosed += (s, args) => this.Close();
                    this.Hide();
                    main.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void lblError_Click(object sender, EventArgs e)
        {

        }
    }
}
=======
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter both username and password.";
                lblError.Visible = true;
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT UserID, Username, FullName, Role, IsActive 
                                     FROM Users 
                                     WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool isActive = Convert.ToBoolean(reader["IsActive"]);
                                if (!isActive)
                                {
                                    lblError.Text = "This account is deactivated. Contact Admin.";
                                    lblError.Visible = true;
                                    return;
                                }

                                // Set user session details
                                UserSession.UserID = Convert.ToInt32(reader["UserID"]);
                                UserSession.Username = reader["Username"].ToString();
                                UserSession.FullName = reader["FullName"].ToString();
                                UserSession.Role = reader["Role"].ToString();
                            }
                            else
                            {
                                lblError.Text = "Invalid username or password!";
                                lblError.Visible = true;
                                txtPassword.Clear();
                                txtPassword.Focus();
                                return;
                            }
                        }
                    }

                    DatabaseHelper.EnsureEnterpriseSchema();
                    FormMain main = new FormMain();
                    main.FormClosed += (s, args) => this.Close();
                    this.Hide();
                    main.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void lblError_Click(object sender, EventArgs e)
        {

        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
