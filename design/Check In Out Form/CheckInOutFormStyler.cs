using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public static class CheckInOutFormStyler
    {
        public static void SetupStaticUI(
            Button btnTimeIn,
            Button btnTimeOut,
            Button btnBack,
            DataGridView dgv)
        {
            StylePrimaryButton(btnTimeIn);
            StyleDangerButton(btnTimeOut);
            StyleGhostButton(btnBack);
            StyleGrid(dgv);
        }

        public static Panel ApplyRuntimeTweaks(
            Form form,
            Panel pnlCard,
            Panel shadow,
            Label lblTitle)
        {
            CenterCard(form, pnlCard);
            ApplyRoundedCorners(pnlCard);

            shadow = EnsureShadow(form, pnlCard, shadow);
            UpdateShadow(pnlCard, shadow);

            lblTitle.Left = (pnlCard.Width - lblTitle.Width) / 2;
            return shadow;
        }

        public static void PaintGradientBackground(Form form, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, form.Width, form.Height);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(80, 140, 255),
                Color.FromArgb(160, 80, 255),
                45f))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private static void StylePrimaryButton(Button b)
        {
            b.BackColor = Color.FromArgb(80, 120, 255);
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;

            b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(60, 100, 230);
            b.MouseLeave += (s, e) => b.BackColor = Color.FromArgb(80, 120, 255);
        }

        private static void StyleDangerButton(Button b)
        {
            b.BackColor = Color.FromArgb(230, 80, 80);
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;

            b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(200, 60, 60);
            b.MouseLeave += (s, e) => b.BackColor = Color.FromArgb(230, 80, 80);
        }

        private static void StyleGhostButton(Button b)
        {
            b.BackColor = Color.White;
            b.ForeColor = Color.Black;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Color.LightGray;

            b.MouseEnter += (s, e) => b.BackColor = Color.Gainsboro;
            b.MouseLeave += (s, e) => b.BackColor = Color.White;
        }

        private static void StyleGrid(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgv.EnableHeadersVisualStyles = false;
        }

        private static void ApplyRoundedCorners(Panel pnlCard, int radius = 20)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.StartFigure();
                path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
                path.AddArc(new Rectangle(pnlCard.Width - radius, 0, radius, radius), 270, 90);
                path.AddArc(new Rectangle(pnlCard.Width - radius, pnlCard.Height - radius, radius, radius), 0, 90);
                path.AddArc(new Rectangle(0, pnlCard.Height - radius, radius, radius), 90, 90);
                path.CloseFigure();
                pnlCard.Region = new Region(path);
            }
        }

        private static void CenterCard(Form form, Panel pnlCard)
        {
            pnlCard.Left = (form.ClientSize.Width - pnlCard.Width) / 2;
            pnlCard.Top = (form.ClientSize.Height - pnlCard.Height) / 2;
        }

        private static Panel EnsureShadow(Form form, Panel pnlCard, Panel shadow)
        {
            if (shadow == null)
            {
                shadow = new Panel
                {
                    Size = pnlCard.Size,
                    BackColor = Color.FromArgb(50, 0, 0, 0),
                    Enabled = false
                };
                form.Controls.Add(shadow);
                shadow.SendToBack();
            }
            return shadow;
        }

        private static void UpdateShadow(Panel pnlCard, Panel shadow)
        {
            if (shadow == null) return;
            shadow.Size = pnlCard.Size;
            shadow.Location = new Point(pnlCard.Left + 5, pnlCard.Top + 5);
            shadow.SendToBack();
            pnlCard.BringToFront();
        }
    }
}
