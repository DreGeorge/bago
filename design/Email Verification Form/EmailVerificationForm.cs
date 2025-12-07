using design;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class EmailVerificationForm : Form
    {
        private Panel shadow;

        public EmailVerificationForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.Load += EmailVerificationForm_Load;
            this.Resize += EmailVerificationForm_Resize;

            btnCheck.Click += btnCheck_Click;
            lblBackToLogin.Click += lblBackToLogin_Click;
        }

        // gradient background (style only)
        protected override void OnPaint(PaintEventArgs e)
        {
            EmailVerificationStyler.PaintGradientBackground(this, e);
            base.OnPaint(e);
        }

        private void EmailVerificationForm_Load(object sender, EventArgs e)
        {
            // static design once
            EmailVerificationStyler.SetupStaticUI(btnCheck, lblBackToLogin, panelEmail);
            EmailVerificationStyler.SetPlaceholder(txtEmail, "Email");

            ApplyUI();
        }

        private void EmailVerificationForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = EmailVerificationStyler.ApplyRuntimeTweaks(
                this,
                pnlCard,
                shadow,
                lblTitle,
                panelEmail,
                btnCheck,
                lblBackToLogin,
                txtEmail
            );
        }

        // ======== ONLY LOGIC BELOW ========

        private void lblBackToLogin_Click(object sender, EventArgs e)
        {
            LoginForm reg = new LoginForm();
            reg.Show();
            this.Hide();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;database=student_login_system;uid=root;pwd=marcus;";
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT 1 
                                 FROM login_info 
                                 WHERE Email = @Email 
                                 LIMIT 1;";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);

                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        ChangePasswordForm c = new ChangePasswordForm(txtEmail.Text);
                        c.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Email Cannot Be Found.");
                    }
                }
            }
        }
    }
}