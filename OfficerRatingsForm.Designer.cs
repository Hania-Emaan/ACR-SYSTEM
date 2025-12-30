namespace ACR
{
    partial class OfficerRatingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.grpStaffSelection = new System.Windows.Forms.GroupBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.cboStaff = new System.Windows.Forms.ComboBox();
            this.lblSelectStaff = new System.Windows.Forms.Label();
            this.grpStaffData = new System.Windows.Forms.GroupBox();
            this.txtDepartmentalExam = new System.Windows.Forms.TextBox();
            this.txtDateOfEntryInGrade = new System.Windows.Forms.TextBox();
            this.txtDateOfJoining = new System.Windows.Forms.TextBox();
            this.txtPlaceOfBirth = new System.Windows.Forms.TextBox();
            this.txtAcademicQualification = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.txtDateOfBirth = new System.Windows.Forms.TextBox();
            this.txtFatherOrHusband = new System.Windows.Forms.TextBox();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtRole = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDOB = new System.Windows.Forms.Label();
            this.txtNBPS = new System.Windows.Forms.TextBox();
            this.txtPresentPosting = new System.Windows.Forms.TextBox();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblFather = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblNBPS = new System.Windows.Forms.Label();
            this.lblPresent = new System.Windows.Forms.Label();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.btnGiveRating = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.grpStaffSelection.SuspendLayout();
            this.grpStaffData.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.lblHeader);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1924, 134);
            this.panel1.TabIndex = 1;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblHeader.Location = new System.Drawing.Point(708, 35);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(548, 60);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = " View Staff Personal Data";
            // 
            // grpStaffSelection
            // 
            this.grpStaffSelection.Controls.Add(this.btnLoad);
            this.grpStaffSelection.Controls.Add(this.cboStaff);
            this.grpStaffSelection.Controls.Add(this.lblSelectStaff);
            this.grpStaffSelection.Location = new System.Drawing.Point(743, 191);
            this.grpStaffSelection.Name = "grpStaffSelection";
            this.grpStaffSelection.Size = new System.Drawing.Size(479, 203);
            this.grpStaffSelection.TabIndex = 2;
            this.grpStaffSelection.TabStop = false;
            this.grpStaffSelection.Text = "Select Staff";
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnLoad.Location = new System.Drawing.Point(127, 125);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(208, 53);
            this.btnLoad.TabIndex = 10;
            this.btnLoad.Text = "Load Data";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // cboStaff
            // 
            this.cboStaff.FormattingEnabled = true;
            this.cboStaff.Location = new System.Drawing.Point(298, 64);
            this.cboStaff.Name = "cboStaff";
            this.cboStaff.Size = new System.Drawing.Size(121, 28);
            this.cboStaff.TabIndex = 9;
            // 
            // lblSelectStaff
            // 
            this.lblSelectStaff.AutoSize = true;
            this.lblSelectStaff.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectStaff.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectStaff.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSelectStaff.Location = new System.Drawing.Point(2, 57);
            this.lblSelectStaff.Name = "lblSelectStaff";
            this.lblSelectStaff.Size = new System.Drawing.Size(243, 32);
            this.lblSelectStaff.TabIndex = 2;
            this.lblSelectStaff.Text = "Select Staff Member";
            // 
            // grpStaffData
            // 
            this.grpStaffData.Controls.Add(this.txtDepartmentalExam);
            this.grpStaffData.Controls.Add(this.txtDateOfEntryInGrade);
            this.grpStaffData.Controls.Add(this.txtDateOfJoining);
            this.grpStaffData.Controls.Add(this.txtPlaceOfBirth);
            this.grpStaffData.Controls.Add(this.txtAcademicQualification);
            this.grpStaffData.Controls.Add(this.txtYear);
            this.grpStaffData.Controls.Add(this.txtDateOfBirth);
            this.grpStaffData.Controls.Add(this.txtFatherOrHusband);
            this.grpStaffData.Controls.Add(this.txtDepartment);
            this.grpStaffData.Controls.Add(this.btnSave);
            this.grpStaffData.Controls.Add(this.btnCancel);
            this.grpStaffData.Controls.Add(this.txtRole);
            this.grpStaffData.Controls.Add(this.label7);
            this.grpStaffData.Controls.Add(this.label6);
            this.grpStaffData.Controls.Add(this.label5);
            this.grpStaffData.Controls.Add(this.label4);
            this.grpStaffData.Controls.Add(this.label3);
            this.grpStaffData.Controls.Add(this.label2);
            this.grpStaffData.Controls.Add(this.lblDOB);
            this.grpStaffData.Controls.Add(this.txtNBPS);
            this.grpStaffData.Controls.Add(this.txtPresentPosting);
            this.grpStaffData.Controls.Add(this.txtDesignation);
            this.grpStaffData.Controls.Add(this.txtName);
            this.grpStaffData.Controls.Add(this.lblFather);
            this.grpStaffData.Controls.Add(this.lblDepartment);
            this.grpStaffData.Controls.Add(this.lblRole);
            this.grpStaffData.Controls.Add(this.lblNBPS);
            this.grpStaffData.Controls.Add(this.lblPresent);
            this.grpStaffData.Controls.Add(this.lblDesignation);
            this.grpStaffData.Controls.Add(this.lblName);
            this.grpStaffData.Location = new System.Drawing.Point(247, 436);
            this.grpStaffData.Name = "grpStaffData";
            this.grpStaffData.Size = new System.Drawing.Size(1335, 548);
            this.grpStaffData.TabIndex = 14;
            this.grpStaffData.TabStop = false;
            this.grpStaffData.Text = "Staff Personal Data";
            // 
            // txtDepartmentalExam
            // 
            this.txtDepartmentalExam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartmentalExam.Location = new System.Drawing.Point(1043, 466);
            this.txtDepartmentalExam.Name = "txtDepartmentalExam";
            this.txtDepartmentalExam.ReadOnly = true;
            this.txtDepartmentalExam.Size = new System.Drawing.Size(262, 34);
            this.txtDepartmentalExam.TabIndex = 30;
            // 
            // txtDateOfEntryInGrade
            // 
            this.txtDateOfEntryInGrade.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateOfEntryInGrade.Location = new System.Drawing.Point(1043, 402);
            this.txtDateOfEntryInGrade.Name = "txtDateOfEntryInGrade";
            this.txtDateOfEntryInGrade.ReadOnly = true;
            this.txtDateOfEntryInGrade.Size = new System.Drawing.Size(262, 34);
            this.txtDateOfEntryInGrade.TabIndex = 29;
            // 
            // txtDateOfJoining
            // 
            this.txtDateOfJoining.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateOfJoining.Location = new System.Drawing.Point(1043, 342);
            this.txtDateOfJoining.Name = "txtDateOfJoining";
            this.txtDateOfJoining.ReadOnly = true;
            this.txtDateOfJoining.Size = new System.Drawing.Size(262, 34);
            this.txtDateOfJoining.TabIndex = 28;
            // 
            // txtPlaceOfBirth
            // 
            this.txtPlaceOfBirth.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlaceOfBirth.Location = new System.Drawing.Point(1043, 278);
            this.txtPlaceOfBirth.Name = "txtPlaceOfBirth";
            this.txtPlaceOfBirth.ReadOnly = true;
            this.txtPlaceOfBirth.Size = new System.Drawing.Size(262, 34);
            this.txtPlaceOfBirth.TabIndex = 27;
            // 
            // txtAcademicQualification
            // 
            this.txtAcademicQualification.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAcademicQualification.Location = new System.Drawing.Point(1043, 216);
            this.txtAcademicQualification.Name = "txtAcademicQualification";
            this.txtAcademicQualification.ReadOnly = true;
            this.txtAcademicQualification.Size = new System.Drawing.Size(262, 34);
            this.txtAcademicQualification.TabIndex = 26;
            // 
            // txtYear
            // 
            this.txtYear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYear.Location = new System.Drawing.Point(1043, 163);
            this.txtYear.Name = "txtYear";
            this.txtYear.ReadOnly = true;
            this.txtYear.Size = new System.Drawing.Size(262, 34);
            this.txtYear.TabIndex = 25;
            // 
            // txtDateOfBirth
            // 
            this.txtDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateOfBirth.Location = new System.Drawing.Point(1043, 101);
            this.txtDateOfBirth.Name = "txtDateOfBirth";
            this.txtDateOfBirth.ReadOnly = true;
            this.txtDateOfBirth.Size = new System.Drawing.Size(262, 34);
            this.txtDateOfBirth.TabIndex = 24;
            // 
            // txtFatherOrHusband
            // 
            this.txtFatherOrHusband.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFatherOrHusband.Location = new System.Drawing.Point(332, 477);
            this.txtFatherOrHusband.Name = "txtFatherOrHusband";
            this.txtFatherOrHusband.ReadOnly = true;
            this.txtFatherOrHusband.Size = new System.Drawing.Size(262, 34);
            this.txtFatherOrHusband.TabIndex = 23;
            // 
            // txtDepartment
            // 
            this.txtDepartment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartment.Location = new System.Drawing.Point(332, 400);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.ReadOnly = true;
            this.txtDepartment.Size = new System.Drawing.Size(262, 34);
            this.txtDepartment.TabIndex = 22;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnSave.Location = new System.Drawing.Point(537, 789);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(139, 72);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Submit";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnCancel.Location = new System.Drawing.Point(923, 789);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(139, 72);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // txtRole
            // 
            this.txtRole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRole.Location = new System.Drawing.Point(332, 342);
            this.txtRole.Name = "txtRole";
            this.txtRole.ReadOnly = true;
            this.txtRole.Size = new System.Drawing.Size(262, 34);
            this.txtRole.TabIndex = 21;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkBlue;
            this.label7.Location = new System.Drawing.Point(758, 468);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(240, 32);
            this.label7.TabIndex = 20;
            this.label7.Text = "Departmental Exam";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(758, 402);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(270, 32);
            this.label6.TabIndex = 19;
            this.label6.Text = "Date of Entry in Grade";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(758, 342);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(190, 32);
            this.label5.TabIndex = 18;
            this.label5.Text = "Date of Joining";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(758, 278);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 32);
            this.label4.TabIndex = 17;
            this.label4.Text = "Place of Birth";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(758, 218);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(279, 32);
            this.label3.TabIndex = 16;
            this.label3.Text = "Academic Qualification";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(758, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 32);
            this.label2.TabIndex = 15;
            this.label2.Text = "Year";
            // 
            // lblDOB
            // 
            this.lblDOB.AutoSize = true;
            this.lblDOB.BackColor = System.Drawing.Color.Transparent;
            this.lblDOB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDOB.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDOB.Location = new System.Drawing.Point(758, 101);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(161, 32);
            this.lblDOB.TabIndex = 14;
            this.lblDOB.Text = "Date of Birth";
            // 
            // txtNBPS
            // 
            this.txtNBPS.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNBPS.Location = new System.Drawing.Point(332, 276);
            this.txtNBPS.Name = "txtNBPS";
            this.txtNBPS.ReadOnly = true;
            this.txtNBPS.Size = new System.Drawing.Size(262, 34);
            this.txtNBPS.TabIndex = 11;
            // 
            // txtPresentPosting
            // 
            this.txtPresentPosting.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPresentPosting.Location = new System.Drawing.Point(332, 218);
            this.txtPresentPosting.Name = "txtPresentPosting";
            this.txtPresentPosting.ReadOnly = true;
            this.txtPresentPosting.Size = new System.Drawing.Size(262, 34);
            this.txtPresentPosting.TabIndex = 10;
            // 
            // txtDesignation
            // 
            this.txtDesignation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesignation.Location = new System.Drawing.Point(332, 152);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.ReadOnly = true;
            this.txtDesignation.Size = new System.Drawing.Size(262, 34);
            this.txtDesignation.TabIndex = 9;
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(332, 101);
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(262, 34);
            this.txtName.TabIndex = 7;
            // 
            // lblFather
            // 
            this.lblFather.AutoSize = true;
            this.lblFather.BackColor = System.Drawing.Color.Transparent;
            this.lblFather.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFather.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblFather.Location = new System.Drawing.Point(55, 479);
            this.lblFather.Name = "lblFather";
            this.lblFather.Size = new System.Drawing.Size(271, 32);
            this.lblFather.TabIndex = 6;
            this.lblFather.Text = "Father/Husband Name";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.BackColor = System.Drawing.Color.Transparent;
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDepartment.Location = new System.Drawing.Point(55, 400);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(152, 32);
            this.lblDepartment.TabIndex = 5;
            this.lblDepartment.Text = "Department";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblRole.Location = new System.Drawing.Point(55, 342);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(64, 32);
            this.lblRole.TabIndex = 4;
            this.lblRole.Text = "Role";
            // 
            // lblNBPS
            // 
            this.lblNBPS.AutoSize = true;
            this.lblNBPS.BackColor = System.Drawing.Color.Transparent;
            this.lblNBPS.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNBPS.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblNBPS.Location = new System.Drawing.Point(55, 276);
            this.lblNBPS.Name = "lblNBPS";
            this.lblNBPS.Size = new System.Drawing.Size(76, 32);
            this.lblNBPS.TabIndex = 3;
            this.lblNBPS.Text = "NBPS";
            // 
            // lblPresent
            // 
            this.lblPresent.AutoSize = true;
            this.lblPresent.BackColor = System.Drawing.Color.Transparent;
            this.lblPresent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPresent.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPresent.Location = new System.Drawing.Point(55, 218);
            this.lblPresent.Name = "lblPresent";
            this.lblPresent.Size = new System.Drawing.Size(193, 32);
            this.lblPresent.TabIndex = 2;
            this.lblPresent.Text = "Present Posting";
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.BackColor = System.Drawing.Color.Transparent;
            this.lblDesignation.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesignation.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDesignation.Location = new System.Drawing.Point(55, 152);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(152, 32);
            this.lblDesignation.TabIndex = 1;
            this.lblDesignation.Text = "Designation";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblName.Location = new System.Drawing.Point(55, 92);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(81, 32);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name";
            // 
            // btnGiveRating
            // 
            this.btnGiveRating.BackColor = System.Drawing.Color.SteelBlue;
            this.btnGiveRating.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiveRating.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiveRating.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnGiveRating.Location = new System.Drawing.Point(845, 1034);
            this.btnGiveRating.Name = "btnGiveRating";
            this.btnGiveRating.Size = new System.Drawing.Size(245, 72);
            this.btnGiveRating.TabIndex = 15;
            this.btnGiveRating.Text = "Rate this Staff";
            this.btnGiveRating.UseVisualStyleBackColor = false;
            this.btnGiveRating.Click += new System.EventHandler(this.btnGiveRating_Click);
            // 
            // OfficerRatingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1170);
            this.Controls.Add(this.btnGiveRating);
            this.Controls.Add(this.grpStaffData);
            this.Controls.Add(this.grpStaffSelection);
            this.Controls.Add(this.panel1);
            this.Name = "OfficerRatingsForm";
            this.Text = "OfficerRatingsForm";
            this.Load += new System.EventHandler(this.OfficerRatingsForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpStaffSelection.ResumeLayout(false);
            this.grpStaffSelection.PerformLayout();
            this.grpStaffData.ResumeLayout(false);
            this.grpStaffData.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox grpStaffSelection;
        private System.Windows.Forms.Label lblSelectStaff;
        private System.Windows.Forms.ComboBox cboStaff;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.GroupBox grpStaffData;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtRole;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.TextBox txtNBPS;
        private System.Windows.Forms.TextBox txtPresentPosting;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblFather;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblNBPS;
        private System.Windows.Forms.Label lblPresent;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtDepartmentalExam;
        private System.Windows.Forms.TextBox txtDateOfEntryInGrade;
        private System.Windows.Forms.TextBox txtDateOfJoining;
        private System.Windows.Forms.TextBox txtPlaceOfBirth;
        private System.Windows.Forms.TextBox txtAcademicQualification;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtDateOfBirth;
        private System.Windows.Forms.TextBox txtFatherOrHusband;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Button btnGiveRating;
    }
}