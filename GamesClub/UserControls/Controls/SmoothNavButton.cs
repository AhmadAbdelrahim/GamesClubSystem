using System.ComponentModel;


namespace GamesClub.UserControls.Controls
{
    /// <summary>
    /// زر Sidebar ذكي: يعطي Hover Animation ناعم بدل التغيير الفجائي.
    /// يرسم المؤشر الأزرق الجانبي والـ BackColor بـ Alpha تدريجي.
    /// </summary>
    [ToolboxItem(true)]
    public class SmoothNavButton : Button
    {
        // ── State ──────────────────────────────────────────────
        private float _hoverAlpha = 0f;   // 0 = عادي → 1 = Hover
        private bool _isHovered = false;
        private bool _isActive = false;
        private Image? _icon;
        private string _label = "";

        // ── Timer للـ Animation ────────────────────────────────
        private readonly System.Windows.Forms.Timer _animTimer;
        private const float ANIM_STEP = 0.08f; // سرعة الـ Fade

        // ── Colors ────────────────────────────────────────────
        private static readonly Color BgActive = ColorTranslator.FromHtml("#1c2d40");
        private static readonly Color BgHover = ColorTranslator.FromHtml("#161b22");
        private static readonly Color FgActive = ColorTranslator.FromHtml("#79c0ff");
        private static readonly Color FgNormal = ColorTranslator.FromHtml("#8b949e");
        private static readonly Color Indicator = ColorTranslator.FromHtml("#388bfd");

        // ── Properties ────────────────────────────────────────
        public bool IsActive
        {
            get => _isActive;
            set { if (_isActive == value) return; _isActive = value; Invalidate(); }
        }

        public Image? Icon
        {
            get => _icon;
            set { _icon = value; Invalidate(); }
        }

        public string Label
        {
            get => _label;
            set { _label = value ?? ""; Invalidate(); }
        }

        // ── Constructor ───────────────────────────────────────
        public SmoothNavButton()
        {
            SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

            Dock = DockStyle.Top;
            Height = 42;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            RightToLeft = RightToLeft.Yes;

            _animTimer = new() { Interval = 16 }; // ~60fps
            _animTimer.Tick += OnAnimTick;
        }

        // ── Animation Tick ────────────────────────────────────
        private void OnAnimTick(object? s, EventArgs e)
        {
            float target = _isHovered ? 1f : 0f;
            float diff = target - _hoverAlpha;

            if (MathF.Abs(diff) < 0.01f)
            {
                _hoverAlpha = target;
                _animTimer.Stop();
            }
            else
            {
                _hoverAlpha += diff * ANIM_STEP * 5f;
            }
            Invalidate();
        }

        // ── Mouse Events ──────────────────────────────────────
        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            _animTimer.Start();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            _animTimer.Start();
            base.OnMouseLeave(e);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Invalidate();
        }

        // ── Painting ──────────────────────────────────────────
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 1. خلفية الـ Active
            if (_isActive)
            {
                using var brush = new SolidBrush(BgActive);
                g.FillRectangle(brush, ClientRectangle);
            }
            else if (_hoverAlpha > 0f)
            {
                // Hover مع Alpha تدريجي
                var alpha = (int)(_hoverAlpha * 255);
                using var brush = new SolidBrush(Color.FromArgb(alpha,
                    ColorTranslator.FromHtml("#161b22")));
                g.FillRectangle(brush, ClientRectangle);
            }

            // 2. المؤشر الأزرق الجانبي (RTL: اليمين)
            if (_isActive)
            {
                using var brush = new SolidBrush(Indicator);
                g.FillRectangle(brush, new Rectangle(Width - 3, 0, 3, Height));
            }

            // 3. الأيقونة
            var iconRect = new Rectangle(Width - 38, (Height - 20) / 2, 20, 20);
            if (_icon is not null)
                g.DrawImage(_icon, iconRect);

            // 4. النص — لون يتغير بسلاسة بين Active وعادي
            var fg = _isActive ? FgActive : FgNormal;
            var font = _isActive
                ? new Font("Segoe UI", 10f, FontStyle.Bold)
                : new Font("Segoe UI", 10f);

            var textRect = new Rectangle(0, 0, Width - 42, Height);
            var fmt = new StringFormat
            {
                Alignment = StringAlignment.Far,  // RTL: محاذاة يمين
                LineAlignment = StringAlignment.Center
            };

            using var fgBrush = new SolidBrush(fg);
            g.DrawString(_label, font, fgBrush, textRect, fmt);

            font.Dispose();
        }

        // ── Dispose ───────────────────────────────────────────
        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing)
        //    {
        //        _animTimer.Stop();
        //        _animTimer.Dispose();
        //    }
        //    base.Dispose(disposing);
        //}

        //protected override void OnPaint(PaintEventArgs pe)
        //{
        //    base.OnPaint(pe);
        //}
    }
}
