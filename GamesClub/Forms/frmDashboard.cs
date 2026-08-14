
using GamesClub.Managers;
using GamesClub.Services;
using GamesClub_BeL.Core;
using GamesClub_BeL.Services;
using GamesClub_DataAL.Repositories;
using GamesClubShared.Enums;
using GamesClubShared.Interfaces.InterfaceNavigation;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Interfaces.Services;
using GamesClubShared.Logging;
using GamesClubShared.Navigation;
using GamesClubShared.Network;
using GamesClubShared.Session;
using System.Data;
using System.Globalization;
using System.Runtime.Versioning;
using Timer = System.Windows.Forms.Timer;

namespace GamesClub
{
    [SupportedOSPlatform("windows")]
    public partial class frmDashboard : Form, INavigationHost
    {
        // ══════════════════════════════
        // Fields
        // ══════════════════════════════
        private readonly NetworkServer _server;
        private readonly SessionManager _sessionManager;
        private readonly ScreenEventBinder _screenBinder;
        private readonly ScreenFactory _screenFactory;
        private readonly StationManager _stationManager;
        private readonly RoomRepository _roomRepository;
        private readonly Navigator? _navigator;     //private Navigator _navigator = null!;
        private readonly Timer _uiTimer;

        // قاموس البطاقات (محطات اللعب)
        // قاموس: StationId → UserControl الخاص به
        private readonly Dictionary<string, ucStationCard> _cards = new();

        // الشاشة الحالية
        private UserControl? _current;              //private UserControl _current = null;

        // الخطوط
        private readonly Font _regularFont = new("Segoe UI", 10f, FontStyle.Regular);
        private readonly Font _boldFont = new("Segoe UI", 10f, FontStyle.Bold);
        private readonly Font _smallFont = new("Segoe UI", 9f, FontStyle.Regular);

        // مدير الـ Sidebar
        private SidebarManager? _sidebarManager;

        // ══════════════════════════════
        // Constructor
        // ══════════════════════════════
        public frmDashboard()
        {
            InitializeComponent();
            DoubleBuffered = true;

            // 1. السيرفر
            _server = new NetworkServer();

            // 2. الـ Repository (مرة واحدة فقط)
            _roomRepository = new RoomRepository();

            // 3. إنشاء كائن الـ Repository من DataAL (SESSIONS_DA)
            ISessionRepository sessionRepo = new SESSIONS_DA();

            // 4. إنشاء كائن الطابعة من UI
            IReceiptPrinter printer = new ReceiptManager();

            // 5. إنشاء SessionManager من Bel وتمرير التبعيات
            _sessionManager = new SessionManager(sessionRepo, printer);
            // إنشاء SessionManager وتمرير الواجهة (وليس الكائن المباشر)
            //_sessionManager = new SessionManager(DatabaseHelper.Instance, printer);

            // 6. الـ Screen Factory و Navigator
            _screenFactory = new ScreenFactory(_roomRepository);
            _navigator = new Navigator(pnlContent, _screenFactory);

            // 7.  StationManager وتمرير SessionManager
            _stationManager = new StationManager(_server,
                                                 _roomRepository,
                                                 _sessionManager,   // ISessionManager    
                                                 lblConnected,
                                                 () => _navigator.CurrentControl,
                                                 SendToStation);
            // 8. الـ Screen Binder
            _screenBinder = new ScreenEventBinder();
            _screenBinder.NavigationRequested += NavigateTo;
            _screenBinder.StopRequested += async id => { await SendToStation(id, NetCmd.Stop); };
            _screenBinder.LockRequested += async id => { await SendToStation(id, NetCmd.Lock); };
            _screenBinder.UnlockRequested += async id => { await SendToStation(id, NetCmd.Unlock); };
            _screenBinder.MessageRequested += async (id, msg) => { await SendMessageDirect(id, msg); };
            _screenBinder.MemberRequested += ShowMemberDetail;
            
            // 9. الـ UI Timer (لتحديث عداد المحطات)
            _uiTimer = new Timer { Interval = 1000 };

            // 10. الاشتراك في حدث تحديث الـ Repository (يأتي من خيط الـ Timer)
            _roomRepository.RoomChanged += OnRoomChanged;

            // 11. تهيئة مدير الـ Sidebar (بعد إنشاء عناصر التحكم)
            InitializeSidebarManager();

            // 12. إعداد السيرفر والواجهة
            SetupServer();
            SetupUI();
        }

        // ══════════════════════════════
        // عناوين الشاشات
        // ══════════════════════════════
        private static string GetTitle(enScreenType screen)
        {
            return screen switch
            {
                enScreenType.Dashboard => "لوحة التحكم",
                enScreenType.Games => "الألعاب",
                enScreenType.Rooms => "غرف اللعب",
                enScreenType.RoomDetail => "غرفة اللعب",
                enScreenType.Members => "الأعضاء",
                enScreenType.Reports => "التقارير",
                enScreenType.Settings => "الإعدادات",
                _ => "نادي الألعاب"
            };
        }

        // ══════════════════════════════
        // تهيئة Sidebar Manager
        // ══════════════════════════════
        private void InitializeSidebarManager()
        {
            // يجب أن يكون ترتيب العناصر مطابقاً لترتيب GetScreenIndex
            Control[] navItems = {
                pnlNavItem_ControlPanel,
                pnlNavItem_Games,
                pnlNavItem_Rooms,
                pnlNavItem_Members,
                pnlNavItem_Reports,
                pnlNavItem_Settings,
                pnlNavItem_Logout
            };

            Control[] indicators = {
                pnlIndicator_ControlPanel,
                pnlIndicator_Games,
                pnlIndicator_Rooms,
                pnlIndicator_Members,
                pnlIndicator_Reports,
                pnlIndicator_Settings,
                pnlIndicator_Logout
            };

            Button[] navButtons = {
                btnNav_Dashboard,
                btnNav_Games,
                btnNav_Rooms,
                btnNav_Members,
                btnNav_Reports,
                btnNav_Settings,
                btnNav_Logout
            };

            _sidebarManager = new SidebarManager(
                navItems,
                indicators,
                navButtons,
                _regularFont,
                _boldFont
            );
        }

        // ══════════════════════════════
        // إرسال الأوامر للمحطات
        // ══════════════════════════════
        private async Task SendToStation(string stationId, string command)
        {
            try
            {
                await _server.SendAsync(stationId, new NetworkMessage
                {
                    Command = command,
                    StationId = stationId
                }).ConfigureAwait(false); // يُحسّن الأداء
            }
            catch (Exception ex)
            {
                // عرض الرسالة على الخيط الرئيسي فقط
                this.BeginInvoke(() =>
                {
                    MessageBox.Show(
                        $"فشل إرسال الأمر إلى الجهاز{stationId}\n\n{ex.Message}",
                        "خطأ في الاتصال",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                });
            }
        }

        private async Task SendMessageDirect(string stationId, string message)
        {
            if (!_server.IsConnected(stationId))
            {
                MessageBox.Show("الجهاز غير متصل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await _server.SendAsync(stationId, new NetworkMessage
            {
                StationId = stationId,
                Command = NetCmd.Message,
                Data = message
            });
        }

        private void ShowMemberDetail(string memberId)
        {
            // ✅ افتح popup أو navigate لتفاصيل العضو
            using var dlg = new frmMemberDetail(memberId);
            dlg.ShowDialog(this);
        }

        // ══════════════════════════════
        // أحداث الـ Repository (لتحديث الـ UI)
        // ══════════════════════════════
        private void OnRoomChanged(object? sender, RoomState room)
        {
            // ★ يتم استدعاؤها من خيط الـ Timer، لذا ننقلها إلى خيط الـ UI
            if (this.InvokeRequired)
                this.BeginInvoke(new Action(() => UpdateUIBasedOnRoom(room)));
            
            else
                UpdateUIBasedOnRoom(room);            
        }      

        private void UpdateUIBasedOnRoom(RoomState room)
        {
            // 1. تحديث البطاقة (ucStationCard) الخاصة بهذه المحطة إن وجدت
            if (_cards.TryGetValue(room.StationId, out var card))
                card.UpdateRoomState(room); // تحتاج إلى إضافة هذه الدالة في ucStationCard            

            // 2. إذا كانت الشاشة الحالية هي ucPlayRoom وتعرض هذه المحطة، حدّثها
            if (_current is ucPlayRoom playRoom && playRoom.RoomId == room.StationId)
                playRoom.UpdateLiveState(room); // تحتاج إلى إضافة هذه الدالة في ucPlayRoom            
        }    

        // ══════════════════════════════
        // Form Load
        // ══════════════════════════════
        private void frmDashboard_Load(object sender, EventArgs e)
        {            
            WireNavigationButtons();
            // زر الرجوع
            btnBack.Click += (_, _) => NavigateBack();
            // زر الخروج
            btnNav_Logout.Click += async (_, _) =>
            {
                try
                {
                    await OnLogout();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء تسجيل الخروج: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // الشاشة الافتراضية
            NavigateTo(enScreenType.Dashboard);
            tmrClock.Start();

            // تشغيل السيرفر بأمان بعد ظهور النافذة
            try
            {
                _server.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تشغيل السيرفر على المنفذ {_server.Port}.\nتأكد من أن المنفذ غير مستخدم.\n\nالخطأ: {ex.Message}",
                                "خطأ حرج", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblServerStatus.Text = $"🔴 Server متوقف";
            }


            //استرجاع المستخدم الحالي
            var currentUser = UserSession.CurrentUser;
            //lblWelcome.Text = $"مرحباً{currentUser?.FullName ?? "زائر"}";

            // إظهار/إخفاء بعض الأزرار حسب الصلاحية
            //btnAdminPanel.Visible = UserSession.IsCurrentUserAdmin();
        }

        private void WireNavigationButtons()
        {
            // ربط أزرار الـ Sidebar
            var navMap = new Dictionary<Button, enScreenType>
            {
                { btnNav_Dashboard, enScreenType.Dashboard },
                { btnNav_Games,     enScreenType.Games     },
                { btnNav_Rooms,     enScreenType.Rooms     },
                { btnNav_Members,   enScreenType.Members   },
                { btnNav_Reports,   enScreenType.Reports   },
                { btnNav_Settings,  enScreenType.Settings  },
                { btnNav_Logout,    enScreenType.Logout    },
            };
            foreach (var (btn, screen) in navMap)
            {
                btn.Click += (_, _) =>
                {
                    _navigator?.ClearHistory();
                    NavigateTo(screen);
                };
            }
        }

        // ══════════════════════════════
        // Logout
        // ══════════════════════════════
        private async Task OnLogout()
        {
            var confirm = MessageBox.Show("هل تريد تسجيل الخروج؟", "خروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            await _server.BroadcastAsync(new NetworkMessage
            { 
                Command = "SERVER_CLOSING",
                Data = "Manager logged out" 
            });
            Application.Exit();
        }

        // ══════════════════════════════
        // Clock
        // ══════════════════════════════    
        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt     dd/MM/yyyy", new CultureInfo("ar-EG"));
        }

        // ══════════════════════════════
        // Setup
        // ══════════════════════════════
        private void SetupUI()
        {
            // lblTitle يعرض اسم النادي
            lblTitle.Text = $"🎮 {Properties.Settings.Default.ClubName} — لوحة التحكم";

            // lblServerStatus مخفي — في StatusBar بدلاً منه
            lblServerStatus.Text = $"🟢 Server : {_server.Port}";
            lblServerStatus.Font = _smallFont;
        }
             
        private void SetupServer()
        {
            // ★ Timer لتحديث عداد المحطات المتصلة (كل ثانية)
            _uiTimer.Tick += UiTimer_Tick;
            _uiTimer.Start();
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            _stationManager.UpdateConnectedCount();
        }

        // ══════════════════════════════
        // Button Events
        // ══════════════════════════════        
        // ✅ زر إرسال رسالة لكل الأجهزة
        private async void btnBroadcast_Click(object sender, EventArgs e)
        {         
            string msg = txtbMessage.Text.Trim();
            if (string.IsNullOrWhiteSpace(msg)) return;
            try
            {
                await _server.BroadcastAsync(new NetworkMessage
                {
                    Command = NetCmd.Message,
                    Data = msg
                });
                txtbMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل إرسال الرسالة إلى جميع الأجهزة\n\n{ex.Message}", "خطأ في الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);                             
            }
        }

        private async void btnStopAll_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("إيقاف جميع الجلسات؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            var stations = _server.GetConnectedStations();

            //التحقق من وجود أجهزة متصلة
            if (stations.Count == 0)
            {
                MessageBox.Show("لا توجد أجهزة متصلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // قائمة لحفظ الأخطاء
            var errors = new List<string>();

            // إرسال متوازي للجميع
            var tasks = stations.Select(async id =>
            {
                try
                {
                    await SendToStation(id, NetCmd.Stop);
                }
                catch (Exception ex)
                {
                    // تخزين الخطأ بدلاً من عرضه فوراً
                    lock (errors)
                    {
                        errors.Add($"الجهاز {id}: {ex.Message}");
                    }
                }
            });

            await Task.WhenAll(tasks);

            // ✅ عرض ملخص واحد في النهاية
            if (errors.Count > 0)
            {
                MessageBox.Show($"تم إيقاف {stations.Count - errors.Count} جهاز بنجاح.\nفشل إيقاف {errors.Count} جهاز:\n\n{string.Join("\n", errors)}",
                                "نتيجة الإيقاف الجماعي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show($"✅ تم إيقاف جميع الأجهزة ({stations.Count}) بنجاح.", "إيقاف كامل", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ══════════════════════════════
        // Navigation (INavigationHost)
        // ══════════════════════════════
        public void NavigateTo(enScreenType screen, object? param = null)
        {
            _navigator?.Navigate(new NavigationRequest(screen, param));

            // ★ تحديث الـ Sidebar عبر المدير
            int index = SidebarManager.GetScreenIndex(screen);
            _sidebarManager?.UpdateSidebar(index);

            lblPageTitle.Text = GetTitle(screen);
            btnBack.Visible = _navigator?.CanGoBack ?? false;
        }

        // ✅ الرجوع للشاشة السابقة
        public void NavigateBack()
        {
            if (_navigator?.GoBack() != true) return;            

            //UpdateSidebar(_navigator.CurrentScreen);

            // ★ تحديث الـ Sidebar عبر المدير
            int index = SidebarManager.GetScreenIndex(_navigator.CurrentScreen);
            _sidebarManager?.UpdateSidebar(index);

            lblPageTitle.Text = GetTitle(_navigator.CurrentScreen);
            btnBack.Visible = _navigator?.CanGoBack ?? false;
        }

        // ══════════════════════════════
        // Cleanup
        // ══════════════════════════════     
        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            try
            {
                // أبلغ كل الأجهزة بإغلاق المسؤول
                // مهلة 1 ثانية كحد أقصى حتى لا تؤخر الإغلاق
                await _server.BroadcastAsync(new NetworkMessage { Command = "SERVER_CLOSING" }).WaitAsync(TimeSpan.FromSeconds(1));
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ دون إزعاج المستخدم
                Logger.Log(ex, "Failed to notify clients while closing.");
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // ★ إيقاف المؤقتات وفك الاشتراك من الأحداث
            _uiTimer.Stop();
            _uiTimer.Dispose();
            _uiTimer.Tick -= UiTimer_Tick;

            _stationManager.Dispose();

            // ★ فك الاشتراك من حدث الـ Repository وتحريره
            _roomRepository.RoomChanged -= OnRoomChanged;
            _roomRepository.Dispose();

            _server.Dispose();
            _current?.Dispose();

            // تحرير الخطوط
            _regularFont?.Dispose();
            _boldFont?.Dispose();
            _smallFont?.Dispose();

            base.OnFormClosed(e);
        }
    }
}