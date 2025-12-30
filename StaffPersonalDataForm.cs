using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ACR
{
    public partial class StaffPersonalDataForm : Form
    {
        private int _userId;
        private string _staffName;

        private readonly string connStr =
            "Server=localhost;Database=ACR;User ID=root;Password=Secret;SslMode=none;";

        public StaffPersonalDataForm(int userId, string staffName)
        {
            InitializeComponent();
            _userId = userId;
            _staffName = staffName;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        public StaffPersonalDataForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void StaffPersonalDataForm_Load(object sender, EventArgs e)
        {
            PopulateAcademicQualifications();
            PopulateDepartmentalExams();
            LoadUserInfo();
            LoadExistingStaffPersonalData();
        }

        private void LoadUserInfo()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT Name, Designation, Present, NBPS, Role FROM users WHERE UserID=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _userId);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtName.Text = dr["Name"].ToString();
                                txtDesignation.Text = dr["Designation"].ToString();
                                txtPresent.Text = dr["Present"].ToString();
                                txtNBPS.Text = dr["NBPS"].ToString();
                                txtRole.Text = dr["Role"].ToString();

                                txtName.ReadOnly = true;
                                txtDesignation.ReadOnly = true;
                                txtPresent.ReadOnly = true;
                                txtNBPS.ReadOnly = true;
                                txtRole.ReadOnly = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user data:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadExistingStaffPersonalData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT * FROM `staffpersonaldata` WHERE UserID=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _userId);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtYear.Text = dr["Year"].ToString();
                                cboAcademicQualification.SelectedItem = dr["AcademicQualification"].ToString();
                                txtPlaceOfBirth.Text = dr["PlaceOfBirth"].ToString();
                                if (DateTime.TryParse(dr["DateOfJoining"].ToString(), out DateTime doj))
                                    dtpDateOfJoining.Value = doj;
                                if (DateTime.TryParse(dr["DateOfEntryGrade"].ToString(), out DateTime doe))
                                    dtpDateOfEntryGrade.Value = doe;
                                cboDepartmentalExam.SelectedItem = dr["DepartmentalExam"].ToString();
                                txtDepartment.Text = dr["Department"].ToString();
                                txtFatherHusband.Text = dr["FatherOrHusbandName"].ToString();
                                if (DateTime.TryParse(dr["DateOfBirth"].ToString(), out DateTime dob))
                                    dtpDateOfBirth.Value = dob;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading existing personal data:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateAcademicQualifications()
        {
            cboAcademicQualification.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAcademicQualification.Items.Clear();
            cboAcademicQualification.Items.AddRange(new string[]
            {
                "Matric", "Intermediate", "BA / BSc", "BS", "MA / MSc", "MBA", "MPhil", "PhD", "Other"
            });
            if (cboAcademicQualification.Items.Count > 0)
                cboAcademicQualification.SelectedIndex = 0;
        }

        private void PopulateDepartmentalExams()
        {
            cboDepartmentalExam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartmentalExam.Items.Clear();
            cboDepartmentalExam.Items.AddRange(new string[]
            {
                "Lineman Test", "Assistant Lineman Test", "Commercial Assistant Test",
                "Junior Engineer Test", "Revenue Officer Test", "Sub Engineer Test", "Other"
            });
            if (cboDepartmentalExam.Items.Count > 0)
                cboDepartmentalExam.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                string.IsNullOrWhiteSpace(txtFatherHusband.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text))
            {
                MessageBox.Show("Please fill all required fields (Department, Father/Husband Name, Year).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtYear.Text.Trim(), out int yearValue))
            {
                MessageBox.Show("Year must be a valid number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM `staffpersonaldata` WHERE UserID=@id";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@id", _userId);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            string updateQuery = @"
                                UPDATE `staffpersonaldata`
                                SET Year=@year,
                                    AcademicQualification=@aq,
                                    PlaceOfBirth=@pob,
                                    DateOfJoining=@doj,
                                    DateOfEntryGrade=@doeg,
                                    DepartmentalExam=@deptExam,
                                    Department=@dept,
                                    FatherOrHusbandName=@fhname,
                                    DateOfBirth=@dob
                                WHERE UserID=@id";
                            using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@year", yearValue);
                                updateCmd.Parameters.AddWithValue("@aq", cboAcademicQualification.SelectedItem?.ToString() ?? "");
                                updateCmd.Parameters.AddWithValue("@pob", txtPlaceOfBirth.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@doj", dtpDateOfJoining.Value.Date);
                                updateCmd.Parameters.AddWithValue("@doeg", dtpDateOfEntryGrade.Value.Date);
                                updateCmd.Parameters.AddWithValue("@deptExam", cboDepartmentalExam.SelectedItem?.ToString() ?? "");
                                updateCmd.Parameters.AddWithValue("@dept", txtDepartment.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@fhname", txtFatherHusband.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@dob", dtpDateOfBirth.Value.Date);
                                updateCmd.Parameters.AddWithValue("@id", _userId);

                                updateCmd.ExecuteNonQuery();
                                MessageBox.Show("✅ Existing record updated successfully!",
                                    "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            string insertQuery = @"
                                INSERT INTO `staffpersonaldata`
                                (ACRID, UserID, Year, AcademicQualification, PlaceOfBirth, DateOfJoining,
                                 DateOfEntryGrade, DepartmentalExam, Department, FatherOrHusbandName, DateOfBirth)
                                VALUES (@acrid, @id, @year, @aq, @pob, @doj, @doeg, @deptExam, @dept, @fhname, @dob)";
                            using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@acrid", _userId); // ✅ critical fix
                                insertCmd.Parameters.AddWithValue("@id", _userId);
                                insertCmd.Parameters.AddWithValue("@year", yearValue);
                                insertCmd.Parameters.AddWithValue("@aq", cboAcademicQualification.SelectedItem?.ToString() ?? "");
                                insertCmd.Parameters.AddWithValue("@pob", txtPlaceOfBirth.Text.Trim());
                                insertCmd.Parameters.AddWithValue("@doj", dtpDateOfJoining.Value.Date);
                                insertCmd.Parameters.AddWithValue("@doeg", dtpDateOfEntryGrade.Value.Date);
                                insertCmd.Parameters.AddWithValue("@deptExam", cboDepartmentalExam.SelectedItem?.ToString() ?? "");
                                insertCmd.Parameters.AddWithValue("@dept", txtDepartment.Text.Trim());
                                insertCmd.Parameters.AddWithValue("@fhname", txtFatherHusband.Text.Trim());
                                insertCmd.Parameters.AddWithValue("@dob", dtpDateOfBirth.Value.Date);

                                insertCmd.ExecuteNonQuery();
                                MessageBox.Show("✅ New record inserted successfully!",
                                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error saving data:\n" + ex.Message,
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
