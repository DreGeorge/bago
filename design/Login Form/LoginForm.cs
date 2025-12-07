using design;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class LoginForm : Form
    {
        private Panel shadow;

        public LoginForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.Load += LoginForm_Load;
            this.Resize += LoginForm_Resize;

            btnLogin.Click += BtnLogin_Click;
            lblRegister.Click += LblRegister_Click;
            ForgotPasswordlbl.Click += ForgotPasswordlbl_Click;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // GIF background
            try
            {
                pbGifBackground.Image = Image.FromFile("space.gif");
                pbGifBackground.SendToBack();
            }
            catch
            {
                pbGifBackground.BackColor = Color.Black;
            }

            // UI styling
            LoginFormStyler.SetupStaticUI(
                btnLogin,
                lblRegister,
                panelUser,
                panelPass
            );

            // Placeholders (fixed now because SetPlaceholder exists again)
            LoginFormStyler.SetPlaceholder(txtID, "ID");
            LoginFormStyler.SetPlaceholder(txtPassword, "Password", isPassword: true);

            ApplyUI();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = LoginFormStyler.ApplyRuntimeTweaks(
                this,
                pnlCard,
                shadow,
                lblTitle,
                panelUser,
                panelPass,
                btnLogin,
                lblRegister,
                txtID,
                txtPassword,
                ForgotPasswordlbl
            );
        }

        // ===== DB LOGIN LOGIC (UNCHANGED) =====
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;database=student_login_system;uid=root;pwd=marcus;";
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT 1 
                         FROM login_info 
                         WHERE Id = @Id AND Password = @Password";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", txtID.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        // Open Dashboard safely (no CS0246)
                        OpenFormByName("AttendanceTracker.DashboardForm", txtID.Text);
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Wrong email or password.");
                    }
                }
            }
        }

        private void ForgotPasswordlbl_Click(object sender, EventArgs e)
        {
            OpenFormByName("AttendanceTracker.ForgotPasswordForm");
            this.Hide();
        }

        private void LblRegister_Click(object sender, EventArgs e)
        {
            OpenFormByName("AttendanceTracker.RegisterForm");
            this.Hide();
        }

        // ===== Safe form opener (prevents CS0246) =====
        private void OpenFormByName(string fullTypeName, params object[] args)
        {
            try
            {
                Type t = Type.GetType(fullTypeName);

                if (t == null)
                {
                    MessageBox.Show(
                        $"Form not found yet: {fullTypeName}\n\n" +
                        "Make sure the form exists AND its namespace is AttendanceTracker."
                    );
                    this.Show();
                    return;
                }

                Form f = (Form)Activator.CreateInstance(t, args);
                f.FormClosed += (s, e) => this.Show();
                f.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open form: {fullTypeName}\n\n{ex.Message}");
                this.Show();
            }
        }

        // keep auto-generated empty hooks
        private void LoginForm_Load_1(object sender, EventArgs e) { }
        private void btnLogin_Click_1(object sender, EventArgs e) { }
    }
}
