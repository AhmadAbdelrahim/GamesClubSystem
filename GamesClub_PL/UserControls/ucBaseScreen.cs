using GamesClub_PL.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace GamesClub_PL.UserControls
{
    /// <summary>
    /// القاعدة المشتركة لكل شاشات التطبيق.
    /// تحتوي كل الكود المشترك (ثيم، تنقل، Dispose).
    /// كل شاشة ترث منها وتضيف منطقها فقط.
    /// </summary>
    public abstract class ucBaseScreen : UserControl
    {
        // الوصول لمحرك التنقل بدون معرفة frmMain
        protected readonly INavigationHost Navigation;

        protected ucBaseScreen(INavigationHost navigation)
        {
            Navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));

            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);

            ApplyBaseTheme();
        }

        // ── Theme مشترك ──────────────────────────────────────
        private void ApplyBaseTheme()
        {
            BackColor = ThemeColors.Background;
            ForeColor = ThemeColors.TextPrimary;
            Font = ThemeColors.FontDefault;
            RightToLeft = RightToLeft.Yes;
            AutoScroll = true;
            Padding = new Padding(20);
        }

        // ── Helpers للتنقل ───────────────────────────────────
        protected void GoTo(enScreenType screen, object? param = null) => Navigation.NavigateTo(screen, param);

        protected void GoToDashboard() => GoTo(enScreenType.Dashboard);
        protected void GoToRooms() => GoTo(enScreenType.Rooms);

        // ── Virtual Lifecycle Hooks ───────────────────────────
        // كل شاشة تتجاوز ما تحتاجه فقط
        protected virtual void OnScreenLoaded() { } // بعد العرض
        protected virtual void OnScreenLeaving() { } // قبل المغادرة

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            OnScreenLoaded();
        }

        // ── Dispose آمن ──────────────────────────────────────
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                OnScreenLeaving(); // إيقاف الـ Timers، حفظ الحالة

            base.Dispose(disposing);
        }

        // ── Utility: رسم Panel بزوايا منحنية ────────────────
        protected static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
