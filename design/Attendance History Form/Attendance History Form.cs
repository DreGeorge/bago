using System;
using System.Data;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public partial class AttendanceHistoryForm : Form
    {
        private Panel shadow;
        private readonly string currentUserId;

        public AttendanceHistoryForm(string userId)
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            currentUserId = userId;

            this.Load += AttendanceHistoryForm_Load;
            this.Resize += AttendanceHistoryForm_Resize;

            btnSearch.Click += BtnSearch_Click;
            btnPrint.Click += BtnPrint_Click;
            btnBack.Click += BtnBack_Click;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            AttendanceHistoryFormStyler.PaintGradientBackground(this, e);
            base.OnPaint(e);
        }

        private void AttendanceHistoryForm_Load(object sender, EventArgs e)
        {
            AttendanceHistoryFormStyler.SetupStaticUI(
                btnSearch, btnPrint, btnBack, dgvHistory
            );

            SetupHistoryGridWithDummyData();
            ApplyUI();
        }

        private void AttendanceHistoryForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = AttendanceHistoryFormStyler.ApplyRuntimeTweaks(
                this, pnlCard, shadow, lblTitle, lblSub
            );
        }

        // =========================
        // Temporary Grid Data
        // =========================

        private void SetupHistoryGridWithDummyData()
        {
            var dt = new DataTable();
            dt.Columns.Add("Date");
            dt.Columns.Add("Time In");
            dt.Columns.Add("Time Out");
            dt.Columns.Add("Status");

            // dummy sample rows
            dt.Rows.Add("2025-11-28", "08:12 AM", "05:02 PM", "Checked Out");
            dt.Rows.Add("2025-11-29", "08:05 AM", "04:58 PM", "Checked Out");
            dt.Rows.Add("2025-11-30", "08:20 AM", "05:10 PM", "Checked Out");
            dt.Rows.Add("2025-12-01", "08:15 AM", "", "Incomplete");

            dgvHistory.DataSource = dt;
        }

        // =========================
        // Buttons (No DB Yet)
        // =========================

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            if (from > to)
            {
                MessageBox.Show("Invalid range. From date must be before To date.");
                return;
            }

            // TODO DB:
            // Filter attendance records by date range later.

            MessageBox.Show($"Filter logs from {from:MMM dd, yyyy} to {to:MMM dd, yyyy} (DB later).");
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            // TODO Printing later.
            MessageBox.Show("Printing feature will be added later.");
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
