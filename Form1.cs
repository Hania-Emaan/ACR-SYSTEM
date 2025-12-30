using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // ✅ MySQL client

namespace ACR
{
    public partial class Loginform : Form
    {
        // ✅ MySQL connection string
        private readonly string connStr =
    "Server=localhost;Database=ACR;User ID=root;Password=Secret;SslMode=none;";

        public Loginform()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AcceptButton = btnLogin; // Press Enter to login
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // ✅ Validate
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("⚠️ Please enter both Username and Password.",
                                "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // ✅ Use correct table `users`
                    string query = "SELECT UserID, Role, Name FROM `users` WHERE Username=@u AND Password=@p";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int userId = Convert.ToInt32(dr["UserID"]);
                                string role = dr["Role"].ToString();
                                string name = dr["Name"].ToString();

                                MessageBox.Show($"✅ Welcome, {name}!", "Login Successful",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // ✅ Open relevant form based on role
                                if (role.Equals("Staff", StringComparison.OrdinalIgnoreCase))
                                {
                                    StaffPersonalDataForm staffForm = new StaffPersonalDataForm(userId, name);
                                    staffForm.Show();
                                }
                                else if (role.Equals("Officer", StringComparison.OrdinalIgnoreCase))
                                {
                                    OfficerRatingsForm officerForm = new OfficerRatingsForm(userId, name);
                                    officerForm.Show();
                                }
                                else
                                {
                                    MessageBox.Show("❌ Role not recognized in the database.", "Login Error",
                                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                this.Hide(); // ✅ Hide login form
                            }
                            else
                            {
                                MessageBox.Show("❌ Invalid username or password.\nIf you don’t have an account, please sign up.",
                                                "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ An error occurred while connecting to the database:\n" + ex.Message,
                                "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                // ✅ Open your sign‑up form
                using (SignUpForm signUpForm = new SignUpForm())
                {
                    signUpForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error opening Sign Up form:\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
