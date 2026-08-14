
using System.Drawing.Drawing2D;
using GamesClubShared.Enums;
using GamesClubShared.Interfaces.InterfaceNavigation;
using GamesClubShared.Utilities;

namespace GamesClub.UserControls.Base
{
    /// <summary>
    /// القاعدة المشتركة لكل شاشات التطبيق.
    /// تحتوي كل الكود المشترك (ثيم، تنقل، Dispose).
    /// كل شاشة ترث منها وتضيف منطقها فقط.
    /// </summary>
    public abstract class ucBaseScreen : UserControl
    {
        // الوصول لمحرك التنقل بدون معرفة frmMain
        protected INavigationHost Navigation { get; private set; }

        protected ucBaseScreen(INavigationHost navigation)
        {
            Navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));

            // ✅ 1. تفعيل DoubleBuffered قبل كل شيء
            EnableDoubleBuffering();

            // ✅ 2. SetStyle للرسم الأمثل
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            UpdateStyles(); // تطبيق فوري

            // ✅ 3. إعدادات أساسية
            BackColor = ThemeColors.Background;
            ForeColor = ThemeColors.TextPrimary;
            Font = ThemeColors.FontDefault;
            RightToLeft = RightToLeft.Yes;
            AutoScroll = false; // كل شاشة تضبط AutoScroll بنفسها

            //SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);

            ApplyBaseTheme();
        }

        // ✅ DoubleBuffered عبر Reflection — يعمل على Framework و .NET 8
        private void EnableDoubleBuffering()
        {
            var prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            prop?.SetValue(this, true);
        }

        // ✅ منع مسح الخلفية (WM_ERASEBKGND = 0x0014)
        // هذا هو السبب الرئيسي للوميض الأبيض/الرمادي
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                // WS_EX_COMPOSITED: يجمع كل الرسم في Buffer واحد
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        // ✅ رسم الخلفية مرة واحدة فقط بدون تداخل
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // لا نستدعي base.OnPaintBackground لمنع الرسم المزدوج
            if (DesignMode) { base.OnPaintBackground(e); return; }

            using var brush = new SolidBrush(BackColor);
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) OnScreenLeaving();
            base.Dispose(disposing);
        }

        // ── Utility ───────────────────────────────────────────
        // تفعيل DoubleBuffered لأي DataGridView في الشاشة
        protected static void SetGridDoubleBuffered(DataGridView grid)
        {
            typeof(DataGridView)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance)
                ?.SetValue(grid, true);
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

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // ucBaseScreen
            // 
            Name = "ucBaseScreen";
            Size = new Size(342, 392);
            ResumeLayout(false);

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
