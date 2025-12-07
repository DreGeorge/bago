using design;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class RegisterForm : Form
    {
        private Panel shadow;

        public RegisterForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.Load += RegisterForm_Load;
            this.Resize += RegisterForm_Resize;

            btnRegister.Click += BtnRegister_Click;
            btnBackToLogin.Click += BtnBackToLogin_Click;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // GIF background (same as LoginForm)
            try
            {
                pbGifBackground.Image = Image.FromFile("space.gif");
                pbGifBackground.SendToBack();
                pnlCard.BringToFront();
            }
            catch
            {
                pbGifBackground.BackColor = Color.Black;
            }

            // UI styling (same palette + neon borders)
            RegisterFormStyler.SetupStaticUI(
                btnRegister,
                btnBackToLogin,
                pnlID,
                pnlEmail,
                pnlPassword,
                pnlFirstName,
                pnlLastName,
                pnlContact,
                pnlAddress
            );

            // Placeholders
            RegisterFormStyler.SetPlaceholder(txtID, "ID");
            RegisterFormStyler.SetPlaceholder(txtEmail, "Email");
            RegisterFormStyler.SetPlaceholder(txtPassword, "Password", isPassword: true);
            RegisterFormStyler.SetPlaceholder(txtFirstName, "First Name");
            RegisterFormStyler.SetPlaceholder(txtLastName, "Last Name");
            RegisterFormStyler.SetPlaceholder(txtContact, "Contact");
            RegisterFormStyler.SetPlaceholder(txtAddress, "Address");

            ApplyUI();
        }

        private void RegisterForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = RegisterFormStyler.ApplyRuntimeTweaks(
                this,
                pnlCard,
                shadow,
                lblTitle,
                pnlID,
                pnlEmail,
                pnlPassword,
                pnlFirstName,
                pnlLastName,
                pnlContact,
                pnlAddress,
                btnRegister,
                btnBackToLogin,
                txtID,
                txtEmail,
                txtPassword,
                txtFirstName,
                txtLastName,
                txtContact,
                txtAddress
            );
        }

        // ===== DB REGISTER LOGIC (UNCHANGED) =====
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;database=student_login_system;uid=root;pwd=marcus;";

            LoginRepository repo = new LoginRepository(connectionString);
            StudentRegistration info = new StudentRegistration(
                int.Parse(txtID.Text),
                txtEmail.Text,
                txtPassword.Text
            );
            repo.InsertStudent(info);

            StudentRepository repo2 = new StudentRepository(connectionString);
            Student info2 = new Student(
                txtFirstName.Text,
                txtLastName.Text,
                txtContact.Text,
                txtAddress.Text
            );

            repo2.InsertStudentInfo(info.Id, info2);

            MessageBox.Show("Registration Successful!");
            LoginForm form = new LoginForm();
            form.Show();
            this.Hide();
        }

        private void BtnBackToLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}
