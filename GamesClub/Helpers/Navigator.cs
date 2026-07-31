using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClub
{
    /// <summary>
    /// Navigator: مسؤول عن:
    /// - إنشاء UserControls (Factory Method)
    /// - تحميل الشاشة داخل pnlContent
    /// - التخلص الآمن من الشاشة القديمة
    /// - تاريخ التنقل (Back Stack)
    /// </summary>
    public sealed class Navigator : IDisposable
    {
        private readonly Panel _host;        // pnlContent
        private readonly INavigationHost _mainForm;
        private readonly Stack<enScreenType> _backStack = new();
        private ucBaseScreen? _current;
        private bool _disposed;

        // ── Events ────────────────────────────────────────────
        public event EventHandler<NavigationEventArgs>? NavigationChanged;

        public enScreenType CurrentScreen { get; private set; }
        public bool CanGoBack => _backStack.Count > 0;

        // ── Constructor ──────────────────────────────────────
        public Navigator(Panel host, INavigationHost mainForm)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _mainForm = mainForm ?? throw new ArgumentNullException(nameof(mainForm));

            // منع الوميض عند تبديل الشاشات
            typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) ?.SetValue(_host, true);
        }

        // ── Navigate ─────────────────────────────────────────
        public void Navigate(NavigationRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (_disposed)
                throw new ObjectDisposedException(nameof(Navigator));

            // حفظ الشاشة الحالية في الـ Back Stack
            if (_current is not null)
                _backStack.Push(CurrentScreen);

            LoadScreen(request);
        }

        public bool GoBack()
        {
            if (!CanGoBack) return false;

            var prev = _backStack.Pop();
            LoadScreen(new NavigationRequest(prev));
            return true;
        }

        // ── LoadScreen (Private) ──────────────────────────────
        //private void LoadScreen(NavigationRequest request)
        //{
        //    _host.SuspendLayout(); // منع الـ Repaint أثناء التبديل
        //    try
        //    {
        //        // 1. تدمير الشاشة القديمة بأمان
        //        DisposeCurrentScreen();

        //        // 2. إنشاء الشاشة الجديدة
        //        var screen = CreateScreen(request);
        //        screen.Dock = DockStyle.Fill;

        //        // 3. إضافتها للـ Panel
        //        _host.Controls.Add(screen);
        //        screen.BringToFront();
        //        _current = screen;
        //        CurrentScreen = request.Screen;

        //        // 4. إخطار المستمعين
        //        NavigationChanged?.Invoke(this,
        //            new NavigationEventArgs(request));
        //    }
        //    finally
        //    {
        //        _host.ResumeLayout(true); // يُعيد الرسم مرة واحدة فقط
        //    }
        //}

        // ── Factory Method ────────────────────────────────────
        private ucBaseScreen CreateScreen(NavigationRequest req) => req.Screen switch
        {
            //enScreenType.Dashboard => new ucControlPanel(_mainForm),
            //enScreenType.Games => new ucGames(_mainForm),
            //enScreenType.Rooms => new ucPlayRooms(_mainForm),
            //enScreenType.RoomDetail => new ucRoomDetail(_mainForm, req.Parameter as string ?? throw new ArgumentException("RoomDetail requires roomId")),
            //enScreenType.Members => new ucMembers(_mainForm),
            //enScreenType.Reports => new ucReports(_mainForm),
            //enScreenType.Settings => new ucSettings(_mainForm),
            _ => throw new ArgumentOutOfRangeException(nameof(req.Screen), req.Screen, "Unknown screen")
        };





        // ── Dispose Pattern ───────────────────────────────────
        //private void DisposeCurrentScreen()
        //{
        //    if (_current is null) return;

        //    _host.Controls.Remove(_current);
        //    _current.Dispose(); // تحرير كل موارد الشاشة
        //    _current = null;
        //}

        public void Dispose()
        {
            if (_disposed) return;
            DisposeCurrentScreen();
            _disposed = true;
        }


        // ✅ Dispose آمن
        private void DisposeCurrentScreen()
        {
            if (_current is null) return;

            var old = _current;
            _current = null;

            _host.Controls.Remove(old);

            // تأجيل الـ Dispose لإعطاء الـ UI وقت للتحديث
            old.BeginInvoke(() => old.Dispose());
        }









        private void LoadScreen(NavigationRequest request)
        {
            // ✅ 1. إخفاء الـ Host أثناء التبديل — يمنع رؤية البناء
            _host.Visible = false;

            // ✅ 2. تجميد Layout التام
            _host.SuspendLayout();
            try
            {
                // ✅ 3. تدمير الشاشة القديمة أولاً
                DisposeCurrentScreen();

                // ✅ 4. إنشاء الشاشة الجديدة
                var screen = CreateScreen(request);
                screen.Dock = DockStyle.Fill;

                // ✅ 5. تجميد Layout الشاشة الجديدة أيضاً
                screen.SuspendLayout();
                try
                {
                    _host.Controls.Add(screen);
                    screen.BringToFront();
                    _current = screen;
                    CurrentScreen = request.Screen;
                }
                finally
                {
                    screen.ResumeLayout(false);
                }
            }
            finally
            {
                // ✅ 6. استئناف Layout وإظهار كل شيء دفعة واحدة
                _host.ResumeLayout(true);
                _host.Visible = true;
            }

            // ✅ 7. إخطار المستمعين بعد الإظهار الكامل
            NavigationChanged?.Invoke(this, new NavigationEventArgs(request));
        }

       
    }
}
