using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Services;

namespace GamesClubShared.Navigation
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
        private readonly Control _host;        // pnlContent
        private readonly Stack<NavigationRequest> _backStack = new();
        private NavigationRequest? _request;
        private UserControl? _current;
        private bool _disposed;

        // ── Events ────────────────────────────────────────────
        public event EventHandler<NavigationEventArgs>? NavigationChanged;

        //private readonly Func<NavigationRequest, UserControl> _screenFactory;

        private readonly IScreenFactory _screenFactory;

        public enScreenType CurrentScreen { get; private set; }
        public UserControl? CurrentControl => _current;
        public bool CanGoBack => _backStack.Count > 0;
        public int HistoryCount => _backStack.Count;

        // ── Constructor ──────────────────────────────────────
        public Navigator(Control host, IScreenFactory screenFactory)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _screenFactory = screenFactory ?? throw new ArgumentNullException(nameof(screenFactory));
          
            // منع الوميض عند تبديل الشاشات
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) ?.SetValue(_host, true);
        }

        // ── Navigate ─────────────────────────────────────────
        public void Navigate(NavigationRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (_disposed)
                throw new ObjectDisposedException(nameof(Navigator));

            // حفظ الشاشة الحالية في الـ Back Stack         
            if (_current is not null && _request is not null)
                _backStack.Push(_request);

            LoadScreen(request);
        }

        public bool GoBack()
        {
            if (!CanGoBack) return false;

            LoadScreen(_backStack.Pop());

            return true;
        }

        private void LoadScreen(NavigationRequest request)
        {          
            // تجميد Layout التام
            _host.SuspendLayout();
            try
            {
                // ✅ 3. تدمير الشاشة القديمة أولاً
                DisposeCurrentScreen();

                // ✅ 4. إنشاء الشاشة الجديدة
                var screen = _screenFactory.Build(request);
                screen.Dock = DockStyle.Fill;

                // ✅ 5. تجميد Layout الشاشة الجديدة أيضاً
                screen.SuspendLayout();
                try
                {
                    _host.Controls.Add(screen);
                    screen.BringToFront();
                    _current = screen;
                    CurrentScreen = request.Screen;
                    _request = request;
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
            }

            // ✅ 7. إخطار المستمعين بعد الإظهار الكامل
            NavigationChanged?.Invoke(this, new NavigationEventArgs(request));
        }

        // ✅ Dispose آمن
        public void Dispose()
        {
            if (_disposed) return;
            DisposeCurrentScreen();
            _disposed = true;
        }
        private void DisposeCurrentScreen()
        {
            if (_current is null) return;

            var old = _current;
            _current = null;

            _host.Controls.Remove(old);

            // تأجيل الـ Dispose لإعطاء الـ UI وقت للتحديث
            old.Dispose();
        }
        public void ClearHistory()
        {
            _backStack.Clear();
        }
    }
}