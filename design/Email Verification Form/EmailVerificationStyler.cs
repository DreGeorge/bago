using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AttendanceTracker
{
    public static class EmailVerificationStyler
    {
        public static void SetupStaticUI(Button btnCheck, Label lblBackToLogin, Panel panelEmail)
        {
            // Button style
            btnCheck.BackColor = Color.FromArgb(80, 120, 255);
            btnCheck.ForeColor = Color.White;
            btnCheck.FlatStyle = FlatStyle.Flat;
            btnCheck.FlatAppearance.BorderSize = 0;
            btnCheck.Height = 50;

            // Input panel style
            panelEmail.BackColor = Color.FromArgb(245, 245, 245);
            panelEmail.Padding = new Padding(12, 0, 12, 0);

            // Light border
            panelEmail.Paint -= DrawLightBorder;
            panelEmail.Paint += DrawLightBorder;

            // Hover effects (NO lambdas)
            btnCheck.MouseEnter -= BtnCheck_MouseEnter;
            btnCheck.MouseLeave -= BtnCheck_MouseLeave;
            btnCheck.MouseEnter += BtnCheck_MouseEnter;
            btnCheck.MouseLeave += BtnCheck_MouseLeave;

            lblBackToLogin.MouseEnter -= LblBack_MouseEnter;
            lblBackToLogin.MouseLeave -= LblBack_MouseLeave;
            lblBackToLogin.MouseEnter += LblBack_MouseEnter;
            lblBackToLogin.MouseLeave += LblBack_MouseLeave;
        }

        // Runtime positioning + alignment
        public static Panel ApplyRuntimeTweaks(
            Form form,
            Panel pnlCard,
            Panel shadow,
            Label lblTitle,
            Panel panelEmail,
            Button btnCheck,
            Label lblBackToLogin,
            TextBox txtEmail)
        {
            CenterCard(form, pnlCard);
            ApplyRoundedCorners(pnlCard);

            shadow = EnsureShadow(form, pnlCard, shadow);
            UpdateShadow(pnlCard, shadow);

            // Vertical spacing (like LoginForm)
            panelEmail.Top = lblTitle.Bottom + 35;
            btnCheck.Top = panelEmail.Bottom + 30;
            lblBackToLogin.Top = btnCheck.Bottom + 30;

            CenterControlsHorizontally(pnlCard, lblTitle, panelEmail, btnCheck, lblBackToLogin);
            AlignInPanel(txtEmail, panelEmail);

            return shadow;
        }

        // Placeholder (NO lambdas)
        public static void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Text = placeholder;
            tb.ForeColor = Color.Gray;

            tb.Enter -= Placeholder_Enter;
            tb.Leave -= Placeholder_Leave;

            tb.Enter += Placeholder_Enter;
            tb.Leave += Placeholder_Leave;

            // store placeholder in Tag
            tb.Tag = placeholder;
        }

        private static void Placeholder_Enter(object sender, System.EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            string placeholder = tb.Tag as string;
            if (tb.Text == placeholder)
            {
                tb.Text = "";
                tb.ForeColor = Color.Black;
            }
        }

        private static void Placeholder_Leave(object sender, System.EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            string placeholder = tb.Tag as string;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = placeholder;
                tb.ForeColor = Color.Gray;
            }
        }

        // Gradient background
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

        // ===== helpers =====

        private static void BtnCheck_MouseEnter(object sender, System.EventArgs e)
        {
            Button b = sender as Button;
            if (b != null) b.BackColor = Color.FromArgb(60, 100, 230);
        }

        private static void BtnCheck_MouseLeave(object sender, System.EventArgs e)
        {
            Button b = sender as Button;
            if (b != null) b.BackColor = Color.FromArgb(80, 120, 255);
        }

        private static void LblBack_MouseEnter(object sender, System.EventArgs e)
        {
            Label l = sender as Label;
            if (l != null) l.ForeColor = Color.FromArgb(80, 120, 255);
        }

        private static void LblBack_MouseLeave(object sender, System.EventArgs e)
        {
            Label l = sender as Label;
            if (l != null) l.ForeColor = Color.Black;
        }

        private static void DrawLightBorder(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;

            using (Pen pen = new Pen(Color.FromArgb(220, 220, 220), 1))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            }
        }

        private static void AlignInPanel(TextBox tb, Panel p)
        {
            tb.AutoSize = false;
            tb.Height = 27;
            tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;

            tb.Top = (p.Height - tb.Height) / 2;
            tb.Left = p.Padding.Left;

            int w = p.ClientSize.Width - p.Padding.Horizontal;
            if (w > 0) tb.Width = w;
        }

        private static void CenterControlsHorizontally(
            Panel pnlCard,
            Label lblTitle,
            Panel panelEmail,
            Button btnCheck,
            Label lblBackToLogin)
        {
            panelEmail.Left = (pnlCard.Width - panelEmail.Width) / 2;
            btnCheck.Left = (pnlCard.Width - btnCheck.Width) / 2;
            lblBackToLogin.Left = (pnlCard.Width - lblBackToLogin.Width) / 2;
            lblTitle.Left = (pnlCard.Width - lblTitle.Width) / 2;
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
                shadow = new Panel();
                shadow.Size = pnlCard.Size;
                shadow.BackColor = Color.FromArgb(50, 0, 0, 0);
                shadow.Enabled = false;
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
