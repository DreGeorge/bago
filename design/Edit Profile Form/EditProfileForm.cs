// EditProfileForm.cs
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class EditProfileForm : Form
    {
        private Panel shadow;
        private readonly string currentUserId;
        private readonly string connectionString;

        // store original values for Reset
        private string oFirst, oLast, oUser, oSection, oYear, oContact;

        public EditProfileForm(string userId, string connStr)
        {
            InitializeComponent();

            currentUserId = userId;
            connectionString = connStr;

            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            KeyPreview = true;

            Load += EditProfileForm_Load;
            Resize += EditProfileForm_Resize;
            KeyDown += EditProfileForm_KeyDown;

            btnBack.Click += (s, e) => Close();
            btnReset.Click += (s, e) => ResetFields();
            btnSave.Click += (s, e) => SaveProfile();
        }

        private void EditProfileForm_Load(object sender, EventArgs e)
        {
            EditProfileFormStyler.SetupStaticUI(
                pnlCard, pnlHeader, pnlLeft, pnlRight, pnlFooter,
                lblTitle, lblSubtitle,
                lblAccountHeader, lblSecurityHeader,
                btnBack, btnSave, btnReset,
                lblFirstName, txtFirstName,
                lblLastName, txtLastName,
                lblUsername, txtUsername,
                lblSection, txtSection,
                lblYear, txtYearLevel,
                lblContact, txtContactNo,
                lblOldPass, txtOldPass,
                lblNewPass, txtNewPass,
                lblConfirmPass, txtConfirmPass,
                lblNote, lblStatus
            );

            ApplyUI();
            LoadUserProfile();
        }

        private void EditProfileForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = EditProfileFormStyler.ApplyRuntimeLayout(this, pnlCard, shadow, pnlRight);
        }

        private void LoadUserProfile()
        {
            lblStatus.Text = "";

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                // fallback mock
                txtFirstName.Text = oFirst = "Demo";
                txtLastName.Text = oLast = "User";
                txtUsername.Text = oUser = "demo_user";
                txtSection.Text = oSection = "BSCS-2A";
                txtYearLevel.Text = oYear = "2";
                txtContactNo.Text = oContact = "09XXXXXXXXX";
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // TODO: Adjust column names if yours differ
                    string q =
                        "SELECT FirstName, LastName, Username, Section, YearLevel, ContactNo " +
                        "FROM student_info " +
                        "WHERE StudentID = @id LIMIT 1;";

                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", currentUserId);

                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                txtFirstName.Text = oFirst = r["FirstName"].ToString();
                                txtLastName.Text = oLast = r["LastName"].ToString();
                                txtUsername.Text = oUser = r["Username"].ToString();
                                txtSection.Text = oSection = r["Section"].ToString();
                                txtYearLevel.Text = oYear = r["YearLevel"].ToString();
                                txtContactNo.Text = oContact = r["ContactNo"].ToString();
                            }
                            else
                            {
                                lblStatus.Text = "User data not found.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private void ResetFields()
        {
            txtFirstName.Text = oFirst;
            txtLastName.Text = oLast;
            txtUsername.Text = oUser;
            txtSection.Text = oSection;
            txtYearLevel.Text = oYear;
            txtContactNo.Text = oContact;

            txtOldPass.Clear();
            txtNewPass.Clear();
            txtConfirmPass.Clear();

            lblStatus.Text = "Fields reset.";
        }

        private void SaveProfile()
        {
            lblStatus.Text = "";

            // basic validation
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblStatus.Text = "First name, last name, and username are required.";
                return;
            }

            bool wantsPasswordChange =
                !string.IsNullOrWhiteSpace(txtOldPass.Text) ||
                !string.IsNullOrWhiteSpace(txtNewPass.Text) ||
                !string.IsNullOrWhiteSpace(txtConfirmPass.Text);

            if (wantsPasswordChange)
            {
                if (txtNewPass.Text != txtConfirmPass.Text)
                {
                    lblStatus.Text = "New password does not match confirmation.";
                    return;
                }

                if (txtNewPass.Text.Length < 4)
                {
                    lblStatus.Text = "New password is too short.";
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                // mock save
                oFirst = txtFirstName.Text.Trim();
                oLast = txtLastName.Text.Trim();
                oUser = txtUsername.Text.Trim();
                oSection = txtSection.Text.Trim();
                oYear = txtYearLevel.Text.Trim();
                oContact = txtContactNo.Text.Trim();
                lblStatus.Text = "Mock save complete (no DB).";
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1) Update account details
                    string updateInfo =
                        "UPDATE student_info SET " +
                        "FirstName=@fn, LastName=@ln, Username=@un, " +
                        "Section=@sec, YearLevel=@yr, ContactNo=@cn " +
                        "WHERE StudentID=@id;";

                    using (var cmd = new MySqlCommand(updateInfo, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@un", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@sec", txtSection.Text.Trim());
                        cmd.Parameters.AddWithValue("@yr", txtYearLevel.Text.Trim());
                        cmd.Parameters.AddWithValue("@cn", txtContactNo.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", currentUserId);

                        cmd.ExecuteNonQuery();
                    }

                    // 2) Optional password change
                    if (wantsPasswordChange)
                    {
                        // TODO: Adjust column name if different (ex: PasswordHash)
                        string checkOld =
                            "SELECT Password FROM student_info WHERE StudentID=@id LIMIT 1;";

                        string oldDb = null;
                        using (var cmdCheck = new MySqlCommand(checkOld, conn))
                        {
                            cmdCheck.Parameters.AddWithValue("@id", currentUserId);
                            object res = cmdCheck.ExecuteScalar();
                            if (res != null) oldDb = res.ToString();
                        }

                        if (oldDb == null || oldDb != txtOldPass.Text)
                        {
                            lblStatus.Text = "Old password is incorrect.";
                            return;
                        }

                        string updatePass =
                            "UPDATE student_info SET Password=@pw WHERE StudentID=@id;";

                        using (var cmdPass = new MySqlCommand(updatePass, conn))
                        {
                            cmdPass.Parameters.AddWithValue("@pw", txtNewPass.Text);
                            cmdPass.Parameters.AddWithValue("@id", currentUserId);
                            cmdPass.ExecuteNonQuery();
                        }
                    }

                    // update originals after save
                    oFirst = txtFirstName.Text.Trim();
                    oLast = txtLastName.Text.Trim();
                    oUser = txtUsername.Text.Trim();
                    oSection = txtSection.Text.Trim();
                    oYear = txtYearLevel.Text.Trim();
                    oContact = txtContactNo.Text.Trim();

                    txtOldPass.Clear();
                    txtNewPass.Clear();
                    txtConfirmPass.Clear();

                    lblStatus.Text = "Profile updated successfully.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Save failed: " + ex.Message;
            }
        }

        private void EditProfileForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            EditProfileFormStyler.PaintGradientBackground(this, e);
        }
    }
}
