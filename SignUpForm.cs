using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ACR
{
    public partial class SignUpForm : Form
    {
        // ✅ MySQL connection string
        private readonly string connStr =
    "Server=localhost;Database=ACR;User ID=root;Password=Secret;SslMode=none;";


        public SignUpForm()
        {
            InitializeComponent();

            this.AcceptButton = btnRegister;
            this.CancelButton = btnCancel;

            cboRole.Items.Clear();
            cboRole.Items.Add("Staff");
            cboRole.Items.Add("Officer");
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbOfficer.Enabled = false;
            cboRole.SelectedIndexChanged += cboRole_SelectedIndexChanged;

            LoadOfficers();
        }

        private void LoadOfficers()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT UserID, Name FROM `users` WHERE Role='Officer'";
                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // insert a None option at index 0
                        DataRow noneRow = dt.NewRow();
                        noneRow["UserID"] = DBNull.Value;
                        noneRow["Name"] = "(None)";
                        dt.Rows.InsertAt(noneRow, 0);

                        cmbOfficer.DataSource = dt;
                        cmbOfficer.DisplayMember = "Name";
                        cmbOfficer.ValueMember = "UserID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading officers: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboRole.SelectedItem != null && cboRole.SelectedItem.ToString() == "Staff")
            {
                cmbOfficer.Enabled = true;
            }
            else
            {
                cmbOfficer.Enabled = false;
                cmbOfficer.SelectedIndex = 0;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // ✅ Validate inputs
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtDesignation.Text) ||
                string.IsNullOrWhiteSpace(txtPresent.Text) ||
                string.IsNullOrWhiteSpace(txtNBPS.Text) ||
                cboRole.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill all fields.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboRole.SelectedItem.ToString() == "Staff")
            {
                if (cmbOfficer.SelectedValue == null || cmbOfficer.SelectedIndex == 0)
                {
                    MessageBox.Show("Please select an officer for this staff member.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string insertQuery = @"
                        INSERT INTO `users`
                        (Name, Designation, Present, NBPS, Role, Username, Password, OfficerID)
                        VALUES (@n, @d, @p, @nbps, @role, @u, @pass, @officer)";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@d", txtDesignation.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", txtPresent.Text.Trim());
                        cmd.Parameters.AddWithValue("@nbps", txtNBPS.Text.Trim());
                        cmd.Parameters.AddWithValue("@role", cboRole.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

                        if (cboRole.SelectedItem.ToString() == "Officer")
                            cmd.Parameters.AddWithValue("@officer", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@officer", cmbOfficer.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("✅ Account created successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error saving account:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {
            // optional additional logic
        }
    }
}
