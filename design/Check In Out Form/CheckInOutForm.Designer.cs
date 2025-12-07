using System.Drawing;
using System.Windows.Forms;

namespace AttendanceTracker
{
    partial class CheckInOutForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlCard = new System.Windows.Forms.Panel();

            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDateToday = new System.Windows.Forms.Label();
            this.lblTimeNow = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();

            this.btnTimeIn = new System.Windows.Forms.Button();
            this.btnTimeOut = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.dgvTodayLog = new System.Windows.Forms.DataGridView();
            this.timerClock = new System.Windows.Forms.Timer(this.components);

            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodayLog)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblDateToday);
            this.pnlCard.Controls.Add(this.lblTimeNow);
            this.pnlCard.Controls.Add(this.lblStatus);

            this.pnlCard.Controls.Add(this.btnTimeIn);
            this.pnlCard.Controls.Add(this.btnTimeOut);
            this.pnlCard.Controls.Add(this.btnBack);

            this.pnlCard.Controls.Add(this.dgvTodayLog);

            this.pnlCard.Location = new System.Drawing.Point(160, 60);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(760, 560);
            this.pnlCard.TabIndex = 0;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(240, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(280, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Attendance Check-In";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblDateToday
            // 
            this.lblDateToday.AutoSize = true;
            this.lblDateToday.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDateToday.ForeColor = System.Drawing.Color.DimGray;
            this.lblDateToday.Location = new System.Drawing.Point(40, 90);
            this.lblDateToday.Name = "lblDateToday";
            this.lblDateToday.Size = new System.Drawing.Size(140, 25);
            this.lblDateToday.TabIndex = 1;
            this.lblDateToday.Text = "Date: -----------";

            // 
            // lblTimeNow
            // 
            this.lblTimeNow.AutoSize = true;
            this.lblTimeNow.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTimeNow.ForeColor = System.Drawing.Color.DimGray;
            this.lblTimeNow.Location = new System.Drawing.Point(40, 125);
            this.lblTimeNow.Name = "lblTimeNow";
            this.lblTimeNow.Size = new System.Drawing.Size(138, 25);
            this.lblTimeNow.TabIndex = 2;
            this.lblTimeNow.Text = "Time: -----------";

            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Black;
            this.lblStatus.Location = new System.Drawing.Point(40, 165);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(230, 25);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Currently: Checked Out";

            // 
            // btnTimeIn
            // 
            this.btnTimeIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimeIn.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnTimeIn.Location = new System.Drawing.Point(40, 210);
            this.btnTimeIn.Name = "btnTimeIn";
            this.btnTimeIn.Size = new System.Drawing.Size(320, 55);
            this.btnTimeIn.TabIndex = 4;
            this.btnTimeIn.Text = "Time In";
            this.btnTimeIn.UseVisualStyleBackColor = true;

            // 
            // btnTimeOut
            // 
            this.btnTimeOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimeOut.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnTimeOut.Location = new System.Drawing.Point(400, 210);
            this.btnTimeOut.Name = "btnTimeOut";
            this.btnTimeOut.Size = new System.Drawing.Size(320, 55);
            this.btnTimeOut.TabIndex = 5;
            this.btnTimeOut.Text = "Time Out";
            this.btnTimeOut.UseVisualStyleBackColor = true;

            // 
            // btnBack
            // 
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBack.Location = new System.Drawing.Point(610, 20);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(110, 35);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;

            // 
            // dgvTodayLog
            // 
            this.dgvTodayLog.AllowUserToAddRows = false;
            this.dgvTodayLog.AllowUserToDeleteRows = false;
            this.dgvTodayLog.BackgroundColor = System.Drawing.Color.White;
            this.dgvTodayLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTodayLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTodayLog.Location = new System.Drawing.Point(40, 290);
            this.dgvTodayLog.Name = "dgvTodayLog";
            this.dgvTodayLog.ReadOnly = true;
            this.dgvTodayLog.RowHeadersVisible = false;
            this.dgvTodayLog.RowTemplate.Height = 24;
            this.dgvTodayLog.Size = new System.Drawing.Size(680, 240);
            this.dgvTodayLog.TabIndex = 7;

            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;

            // 
            // CheckInOutForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 720);
            this.Controls.Add(this.pnlCard);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "CheckInOutForm";
            this.Text = "Attendance Check-In/Out";

            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodayLog)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDateToday;
        private System.Windows.Forms.Label lblTimeNow;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnTimeIn;
        private System.Windows.Forms.Button btnTimeOut;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridView dgvTodayLog;
        private System.Windows.Forms.Timer timerClock;
    }
}
