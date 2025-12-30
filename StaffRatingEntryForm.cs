using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ACR
{
    public partial class StaffRatingEntryForm : Form
    {
        private int _staffUserId;
        private string _staffName;
        private int _officerId;
        private string _officerName;

        // Will hold the actual ACRID (foreign key for rating table)
        private int _acrId = -1;

        private readonly string connStr =
            "Server=localhost;Database=ACR;User ID=root;Password=Secret;SslMode=none;";

        public StaffRatingEntryForm()
        {
            InitializeComponent();
            MessageBox.Show("⚠️ Opened StaffRatingEntryForm with default constructor.\n" +
                            "If you expected parameters, please check where you open this form.");
        }

        public StaffRatingEntryForm(int staffUserId, string staffName, int officerId, string officerName)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            _staffUserId = staffUserId;
            _staffName = staffName;
            _officerId = officerId;
            _officerName = officerName;


            lblHeader.Text = $"Enter Ratings for: {_staffName}";
            this.Load += StaffRatingEntryForm_Load;
        }

        private void StaffRatingEntryForm_Load(object sender, EventArgs e)
        {
            LoadAcrId();

            if (_acrId == -1)
            {
                MessageBox.Show(
                    "⚠️ No personal data record found for this staff.\n" +
                    "Please insert into StaffPersonalData first.",
                    "ACRID Missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                btnSave.Enabled = false;
                return;
            }

            string[] items = { "Very Good", "Good", "Average", "Below Average", "Poor" };
            void FillCombo(ComboBox cbo)
            {
                cbo.Items.Clear();
                cbo.Items.AddRange(items);
                cbo.DropDownStyle = ComboBoxStyle.DropDownList;
                cbo.SelectedIndex = 0;
            }

            FillCombo(cmbIntegrity);
            FillCombo(cmbInitiative);
            FillCombo(cmbIntelligence);
            FillCombo(cmbStressHandling);
            FillCombo(cmbProfessionalKnowledge);
            FillCombo(cmbOrganizeWork);
            FillCombo(cmbTactCooperation);
            FillCombo(cmbDiscipline);
            FillCombo(cmbCommandSubordinates);
            FillCombo(cmbDealPublic);

            LoadExistingRating();
        }

        private void LoadAcrId()
        {
            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string q = "SELECT ACRID, UserID FROM StaffPersonalData WHERE UserID=@uid LIMIT 1";
                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _staffUserId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                object acridObj = reader["ACRID"];
                                if (acridObj != DBNull.Value)
                                {
                                    _acrId = Convert.ToInt32(acridObj);
                                    // Debug message removed
                                }
                                else
                                {
                                    _acrId = -1;
                                    // Debug warning removed
                                }
                            }
                            else
                            {
                                _acrId = -1;
                                // Debug error removed
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading ACRID:\n" + ex.Message,
                    "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void LoadExistingRating()
        {
            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string q = @"SELECT * FROM ACR_Rating_Table WHERE ACRID=@acr AND OfficerID=@oid";
                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@acr", _acrId);
                        cmd.Parameters.AddWithValue("@oid", _officerId);

                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                cmbIntegrity.SelectedItem = dr["Integrity"].ToString();
                                cmbInitiative.SelectedItem = dr["Initiative"].ToString();
                                cmbIntelligence.SelectedItem = dr["Intelligence"].ToString();
                                cmbStressHandling.SelectedItem = dr["StressHandling"].ToString();
                                cmbProfessionalKnowledge.SelectedItem = dr["ProfessionalKnowledge"].ToString();
                                cmbOrganizeWork.SelectedItem = dr["OrganizeWork"].ToString();
                                cmbTactCooperation.SelectedItem = dr["TactCooperation"].ToString();
                                cmbDiscipline.SelectedItem = dr["Discipline"].ToString();
                                cmbCommandSubordinates.SelectedItem = dr["CommandSubordinates"].ToString();
                                cmbDealPublic.SelectedItem = dr["DealPublic"].ToString();
                                txtRemarks.Text = dr["Remarks"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading existing rating:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_acrId == -1)
            {
                MessageBox.Show("❌ Cannot save because ACRID was not found.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    bool exists;
                    string checkQuery = @"SELECT COUNT(*) FROM ACR_Rating_Table WHERE ACRID=@acr AND OfficerID=@oid";
                    using (var checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@acr", _acrId);
                        checkCmd.Parameters.AddWithValue("@oid", _officerId);
                        exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    }

                    if (exists)
                    {
                        string updateQuery = @"
                            UPDATE ACR_Rating_Table SET
                                Integrity=@i,
                                Initiative=@ini,
                                Intelligence=@intel,
                                StressHandling=@stress,
                                ProfessionalKnowledge=@pk,
                                OrganizeWork=@org,
                                TactCooperation=@tact,
                                Discipline=@disc,
                                CommandSubordinates=@cmdsub,
                                DealPublic=@deal,
                                Remarks=@remarks
                            WHERE ACRID=@acr AND OfficerID=@oid";
                        using (var cmd = new MySqlCommand(updateQuery, conn))
                        {
                            AddParameters(cmd);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("✅ Ratings updated successfully!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string insertQuery = @"
                            INSERT INTO ACR_Rating_Table
                            (ACRID, Integrity, Initiative, Intelligence, StressHandling, ProfessionalKnowledge,
                             OrganizeWork, TactCooperation, Discipline, CommandSubordinates, DealPublic, Remarks, OfficerID)
                            VALUES (@acr,@i,@ini,@intel,@stress,@pk,@org,@tact,@disc,@cmdsub,@deal,@remarks,@oid)";
                        using (var cmd = new MySqlCommand(insertQuery, conn))
                        {
                            AddParameters(cmd);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("✅ Ratings saved successfully!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error saving ratings:\n" + ex.Message,
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CheckIfRatingAlreadyExists()
        {
            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM acr_rating_table WHERE ACRID = @acrId AND OfficerID = @officerId";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@acrId", _acrId);
                        cmd.Parameters.AddWithValue("@officerId", _officerId);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0)
                        {
                            btnSave.Enabled = false;
                            MessageBox.Show("You have already submitted a rating for this staff member.", "Rating Exists", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            btnSave.Enabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error checking existing rating:\n" + ex.Message,
                    "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddParameters(MySqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@acr", _acrId);
            cmd.Parameters.AddWithValue("@oid", _officerId);
            cmd.Parameters.AddWithValue("@i", cmbIntegrity.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@ini", cmbInitiative.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@intel", cmbIntelligence.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@stress", cmbStressHandling.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@pk", cmbProfessionalKnowledge.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@org", cmbOrganizeWork.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@tact", cmbTactCooperation.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@disc", cmbDiscipline.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@cmdsub", cmbCommandSubordinates.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@deal", cmbDealPublic.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@remarks", txtRemarks.Text.Trim());
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StaffRatingEntryForm_Load_1(object sender, EventArgs e)
        {
            LoadAcrId();
            CheckIfRatingAlreadyExists(); // 👈 Add this after ACRID is loaded
        }
    }
}
