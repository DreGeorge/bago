using System;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class ProfileForm : Form
    {
        private Panel shadow;
        private readonly string currentUserId;

        private bool isEditing = false;

        public ProfileForm(string userId)
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            currentUserId = userId;

            this.Load += ProfileForm_Load;
            this.Resize += ProfileForm_Resize;

            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            btnBack.Click += BtnBack_Click;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ProfileFormStyler.PaintGradientBackground(this, e);
            base.OnPaint(e);
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            ProfileFormStyler.SetupStaticUI(btnEdit, btnSave, btnCancel, btnBack);

            LoadPlaceholderUserInfo();
            SetEditing(false);
            ApplyUI();
        }

        private void ProfileForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = ProfileFormStyler.ApplyRuntimeTweaks(
                this, pnlCard, shadow, lblTitle, lblSub
            );
        }

        // =========================
        // Temporary Data (No DB)
        // =========================

        private void LoadPlaceholderUserInfo()
        {
            txtUserId.Text = currentUserId;
            txtFirstName.Text = "Juan";
            txtLastName.Text = "Dela Cruz";
            txtContact.Text = "09XXXXXXXXX";
            txtAddress.Text = "Your Address Here";
            txtEmail.Text = "user@email.com";
        }

        // =========================
        // Edit / Save / Cancel
        // =========================

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            SetEditing(true);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!isEditing) return;

            // TODO DB later:
            // Save updated profile fields.

            MessageBox.Show("Profile updated (DB later).");
            SetEditing(false);
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (!isEditing) return;

            LoadPlaceholderUserInfo();
            SetEditing(false);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SetEditing(bool enable)
        {
            isEditing = enable;

            txtFirstName.ReadOnly = !enable;
            txtLastName.ReadOnly = !enable;
            txtContact.ReadOnly = !enable;
            txtAddress.ReadOnly = !enable;

            // keep these always read-only
            txtUserId.ReadOnly = true;
            txtEmail.ReadOnly = true;

            btnEdit.Enabled = !enable;
            btnSave.Enabled = enable;
            btnCancel.Enabled = enable;
        }
    }
}
