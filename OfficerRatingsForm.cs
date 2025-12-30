using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ACR
{
    public partial class OfficerRatingsForm : Form
    {
        private int _officerId;
        private string _officerName;

        // ✅ MySQL connection string
        private readonly string connStr =
    "Server=localhost;Database=ACR;User ID=root;Password=Secret;SslMode=none;";


        public OfficerRatingsForm(int officerId, string officerName)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AcceptButton = btnGiveRating;

            _officerId = officerId;
            _officerName = officerName;

            cboStaff.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // Designer-only constructor
        public OfficerRatingsForm()
        {
            InitializeComponent();
        }

        private void OfficerRatingsForm_Load(object sender, EventArgs e)
        {
            LoadStaffNames();
        }

        private void LoadStaffNames()
        {
            cboStaff.Items.Clear();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // ✅ fetch staff for this officer
                    string query = "SELECT UserID, Name FROM `users` WHERE Role='Staff' AND OfficerID=@oid";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@oid", _officerId);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                cboStaff.Items.Add(new ComboItem(
                                    dr["Name"].ToString(),
                                    Convert.ToInt32(dr["UserID"])
                                ));
                            }
                        }

                        if (cboStaff.Items.Count > 0)
                            cboStaff.SelectedIndex = 0;
                        else
                            MessageBox.Show("No staff members assigned to you.",
                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading staff list:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (cboStaff.SelectedItem == null)
            {
                MessageBox.Show("Select a staff first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ComboItem selected = (ComboItem)cboStaff.SelectedItem;
            int staffUserId = selected.Value;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // ✅ join users and staffpersonaldata
                    string query = @"
                        SELECT 
                            u.Name,
                            u.Designation,
                            u.Present AS PresentPosting,
                            u.NBPS,
                            u.Role,
                            s.Department,
                            s.FatherOrHusbandName,
                            s.DateOfBirth,
                            s.Year,
                            s.AcademicQualification,
                            s.PlaceOfBirth,
                            s.DateOfJoining,
                            s.DateOfEntryGrade,
                            s.DepartmentalExam
                        FROM `users` AS u
                        LEFT JOIN `staffpersonaldata` AS s
                        ON u.UserID = s.UserID
                        WHERE u.UserID=@uid";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", staffUserId);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtName.Text = dr["Name"].ToString();
                                txtDesignation.Text = dr["Designation"].ToString();
                                txtPresentPosting.Text = dr["PresentPosting"].ToString();
                                txtNBPS.Text = dr["NBPS"].ToString();
                                txtRole.Text = dr["Role"].ToString();
                                txtDepartment.Text = dr["Department"].ToString();
                                txtFatherOrHusband.Text = dr["FatherOrHusbandName"].ToString();
                                txtDateOfBirth.Text = dr["DateOfBirth"].ToString();
                                txtYear.Text = dr["Year"].ToString();
                                txtAcademicQualification.Text = dr["AcademicQualification"].ToString();
                                txtPlaceOfBirth.Text = dr["PlaceOfBirth"].ToString();
                                txtDateOfJoining.Text = dr["DateOfJoining"].ToString();
                                txtDateOfEntryInGrade.Text = dr["DateOfEntryGrade"].ToString();
                                txtDepartmentalExam.Text = dr["DepartmentalExam"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No details found for this staff member.",
                                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading staff details:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGiveRating_Click(object sender, EventArgs e)
        {
            if (cboStaff.SelectedItem == null)
            {
                MessageBox.Show("Select a staff first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ComboItem selected = (ComboItem)cboStaff.SelectedItem;
            int staffUserId = selected.Value;
            string staffName = selected.Text;

            // ✅ open rating entry form
            StaffRatingEntryForm ratingForm = new StaffRatingEntryForm(
                staffUserId,
                staffName,
                _officerId,
                _officerName
            );
            ratingForm.ShowDialog();
        }

        // ✅ Helper class for combo items
        private class ComboItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public ComboItem(string text, int value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
