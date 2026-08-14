using GamesClubShared.Enums;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GamesClub.Managers
{
    /// <summary>
    /// مسؤول عن إدارة وتحديث واجهة الـ Sidebar في لوحة التحكم.
    /// يقوم بتغيير الألوان، الخطوط، وإظهار/إخفاء المؤشرات بناءً على الشاشة النشطة.
    /// </summary>
    public class SidebarManager
    {
        // ─── المراجع لعناصر التحكم (للقراءة فقط) ───
        private readonly IReadOnlyList<Control> _navItems;
        private readonly IReadOnlyList<Control> _indicators;
        private readonly IReadOnlyList<Button> _navButtons;
        private readonly Font _regularFont;
        private readonly Font _boldFont;

        // ─── ألوان ثابتة (يمكن نقلها إلى إعدادات) ───
        private static readonly Color ActiveBackColor = Color.FromArgb(0, 5, 20);
        private static readonly Color InactiveBackColor = Color.Transparent;
        private static readonly Color ActiveForeColor = Color.FromArgb(0x79, 0xc0, 0xff);
        private static readonly Color InactiveForeColor = Color.FromArgb(0x8b, 0x94, 0x9e);

        /// <summary>
        /// ينشئ مدير الـ Sidebar مع مراجع عناصر التحكم والخطوط.
        /// </summary>
        /// <param name="navItems">قائمة بلوحات الخلفية لكل عنصر.</param>
        /// <param name="indicators">قائمة بلوحات المؤشر (الشريط الجانبي).</param>
        /// <param name="navButtons">قائمة بالأزرار.</param>
        /// <param name="regularFont">الخط العادي.</param>
        /// <param name="boldFont">الخط الغامق.</param>
        public SidebarManager(
            IReadOnlyList<Control> navItems,
            IReadOnlyList<Control> indicators,
            IReadOnlyList<Button> navButtons,
            Font regularFont,
            Font boldFont)
        {
            _navItems = navItems ?? throw new ArgumentNullException(nameof(navItems));
            _indicators = indicators ?? throw new ArgumentNullException(nameof(indicators));
            _navButtons = navButtons ?? throw new ArgumentNullException(nameof(navButtons));
            _regularFont = regularFont ?? throw new ArgumentNullException(nameof(regularFont));
            _boldFont = boldFont ?? throw new ArgumentNullException(nameof(boldFont));

            // التحقق من تساوي الأطوال لتجنب أخطاء IndexOutOfRange
            if (_navItems.Count != _indicators.Count || _navItems.Count != _navButtons.Count)
                throw new ArgumentException("All control arrays must have the same length.");
        }

        /// <summary>
        /// يقوم بتحديث الـ Sidebar بناءً على مؤشر الشاشة النشطة (0-based).
        /// </summary>
        /// <param name="activeIndex">مؤشر العنصر النشط.</param>
        public void UpdateSidebar(int activeIndex)
        {
            // 1. إخفاء جميع المؤشرات أولاً (لتفادي بقاء أي مؤشر من التنقل السابق)
            foreach (var indicator in _indicators)
                indicator.Visible = false;

            // 2. تحديث كل عنصر
            for (int i = 0; i < _navItems.Count; i++)
            {
                bool isActive = (i == activeIndex);

                // تحديث لون الخلفية
                _navItems[i].BackColor = isActive ? ActiveBackColor : InactiveBackColor;

                // تحديث رؤية المؤشر
                _indicators[i].Visible = isActive;

                // تحديث لون النص والخط
                _navButtons[i].ForeColor = isActive ? ActiveForeColor : InactiveForeColor;
                _navButtons[i].Font = isActive ? _boldFont : _regularFont;
            }
        }

        /// <summary>
        /// الحصول على مؤشر (Index) الشاشة بناءً على نوعها (enum).
        /// </summary>
        public static int GetScreenIndex(enScreenType screen)
        {
            return screen switch
            {
                enScreenType.Dashboard => 0,
                enScreenType.Games => 1,
                enScreenType.Rooms => 2,
                enScreenType.Members => 3,
                enScreenType.Reports => 4,
                enScreenType.Settings => 5,
                enScreenType.Logout => 6,
                _ => 0 // Default to Dashboard
            };
        }

        /// <summary>
        /// إعادة ضبط الـ Sidebar إلى الحالة الافتراضية (إخفاء جميع المؤشرات).
        /// </summary>
        public void ResetSidebar()
        {
            foreach (var item in _navItems)
                item.BackColor = InactiveBackColor;

            foreach (var indicator in _indicators)
                indicator.Visible = false;

            foreach (var btn in _navButtons)
            {
                btn.ForeColor = InactiveForeColor;
                btn.Font = _regularFont;
            }
        }
    }
}