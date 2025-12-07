using System;
using System.Data;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class CheckInOutForm : Form
    {
        private Panel shadow;
        private readonly string currentUserId;

        // simple local state (temporary, no DB)
        private bool isCheckedIn = false;

        public CheckInOutForm(string userId)
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            currentUserId = userId;

            this.Load += CheckInOutForm_Load;
            this.Resize += CheckInOutForm_Resize;

            btnTimeIn.Click += BtnTimeIn_Click;
            btnTimeOut.Click += BtnTimeOut_Click;
            btnBack.Click += BtnBack_Click;

            timerClock.Tick += TimerClock_Tick;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            CheckInOutFormStyler.PaintGradientBackground(this, e);
            base.OnPaint(e);
        }

        private void CheckInOutForm_Load(object sender, EventArgs e)
        {
            CheckInOutFormStyler.SetupStaticUI(
                btnTimeIn, btnTimeOut, btnBack, dgvTodayLog
            );

            lblDateToday.Text = "Date: " + DateTime.Now.ToString("MMMM dd, yyyy");
            lblTimeNow.Text = "Time: " + DateTime.Now.ToString("hh:mm:ss tt");
            timerClock.Start();

            SetupTodayGrid();
            UpdateStatusLabel();
            UpdateButtonStates();
            ApplyUI();
        }

        private void CheckInOutForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = CheckInOutFormStyler.ApplyRuntimeTweaks(
                this, pnlCard, shadow, lblTitle
            );
        }

        private void TimerClock_Tick(object sender, EventArgs e)
        {
            lblTimeNow.Text = "Time: " + DateTime.Now.ToString("hh:mm:ss tt");
        }

        // =========================
        // Time In / Time Out (NO DB)
        // =========================

        private void BtnTimeIn_Click(object sender, EventArgs e)
        {
            if (isCheckedIn)
            {
                MessageBox.Show("You are already checked in.");
                return;
            }

            isCheckedIn = true;

            // TEMP display only (no DB)
            AddRowToGrid("Checked In", DateTime.Now, null);

            // TODO DB:
            // Create attendance record here later.

            UpdateStatusLabel();
            UpdateButtonStates();
        }

        private void BtnTimeOut_Click(object sender, EventArgs e)
        {
            if (!isCheckedIn)
            {
                MessageBox.Show("No active time in found.");
                return;
            }

            isCheckedIn = false;

            // TEMP display only (no DB)
            UpdateLastRowTimeOut(DateTime.Now);

            // TODO DB:
            // Update attendance record here later.

            UpdateStatusLabel();
            UpdateButtonStates();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // =========================
        // Grid + UI Helpers (NO DB)
        // =========================

        private void SetupTodayGrid()
        {
            var dt = new DataTable();
            dt.Columns.Add("Date");
            dt.Columns.Add("Time In");
            dt.Columns.Add("Time Out");
            dt.Columns.Add("Status");

            dgvTodayLog.DataSource = dt;
        }

        private void AddRowToGrid(string status, DateTime timeIn, DateTime? timeOut)
        {
            var dt = dgvTodayLog.DataSource as DataTable;
            if (dt == null) return;

            dt.Rows.Add(
                DateTime.Now.ToString("yyyy-MM-dd"),
                timeIn.ToString("hh:mm tt"),
                timeOut.HasValue ? timeOut.Value.ToString("hh:mm tt") : "",
                status
            );
        }

        private void UpdateLastRowTimeOut(DateTime timeOut)
        {
            var dt = dgvTodayLog.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0) return;

            var lastRow = dt.Rows[0]; // latest on top if you want
            lastRow["Time Out"] = timeOut.ToString("hh:mm tt");
            lastRow["Status"] = "Checked Out";
        }

        private void UpdateStatusLabel()
        {
            lblStatus.Text = isCheckedIn
                ? "Currently: Checked In"
                : "Currently: Checked Out";
        }

        private void UpdateButtonStates()
        {
            btnTimeIn.Enabled = !isCheckedIn;
            btnTimeOut.Enabled = isCheckedIn;
        }
    }
}
