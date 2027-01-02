
using GamesClub.Managers;
using GamesClub.Services;
using GamesClub.UserControls.Navigation;
using GamesClub_BeL.Core;
using GamesClub_BeL.Entities;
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
        private readonly Navigator? _navigator;
        private readonly Timer _uiTimer;

        private readonly QuickSessionController _quick;

        // الخطوط
        private readonly Font _regularFont = new("Segoe UI", 10f, FontStyle.Regular);
        private readonly Font _boldFont = new("Segoe UI", 10f, FontStyle.Bold);
        private readonly Font _smallFont = new("Segoe UI", 9f, FontStyle.Regular);

        // مدير الـ Sidebar
        private SidebarManager? _sidebarManager;

        private bool _closeConfirmed;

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
            _quick = new QuickSessionController(sessionRepo);

            // 4. إنشاء كائن الطابعة من UI
            IReceiptPrinter printer = new ReceiptManager();

            // 5. إنشاء SessionManager من Bel وتمرير التبعيات
            _sessionManager = new SessionManager(sessionRepo, printer);
              
            // 6. الـ Screen Factory و Navigator            
            IReportRepository reportRepo = new Reports_DA();

            Reports_BL reportsBL = new Reports_BL(reportRepo);

            // تمرير _server و reportsBL
            _screenFactory = new ScreenFactory(_roomRepository, _server, reportsBL);

            _navigator = new Navigator(pnlContent, _screenFactory);

            _enableDoubleBuffering(this);

            // 7.  StationManager وتمرير SessionManager
            _stationManager = new StationManager(_server,
                                                  _roomRepository,
                                                  _sessionManager,
                                                  this,
                                                  () => _navigator.CurrentControl,
                                                  SendToStation,
                                                  sessionRepo);
            // 8. الـ Screen Binder
            _screenBinder = new ScreenEventBinder();
            _screenBinder.NavigationRequested += NavigateTo;
            _screenBinder.StopRequested += async id => { await SendToStation(id, NetCmd.Stop); };
            _screenBinder.LockRequested += async id => { await SendToStation(id, NetCmd.Lock); };
            _screenBinder.UnlockRequested += async id => { await SendToStation(id, NetCmd.Unlock); };
            _screenBinder.MessageRequested += async (id, msg) => { await SendMessageDirect(id, msg); };
            _screenBinder.MemberRequested += ShowMemberDetail;

            _screenBinder.QuickPlayRequested += code =>
            {
                if (_server.IsConnected(code))
                {
                    MessageBox.Show("هذا الجهاز تديره المحطة.");
                    return;
                }
                _quick.Toggle(this, code);
                RefreshQuickButtons();
            };

            _navigator.NavigationChanged += (s, e) =>
            {
                if (_navigator.CurrentControl != null)
                {
                    _screenBinder.Bind(_navigator.CurrentControl);
                    RefreshQuickButtons();
                    _enableDoubleBuffering(_navigator.CurrentControl);
                }                   
            };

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
        private void RefreshQuickButtons()
        {
            if (_navigator?.CurrentControl is not ucControlPanel panel) return;
            foreach (var code in new[] { "Table1", "PS1", "Table2", "PS2" })
            {
                bool stationRunning = _roomRepository.Rooms.TryGetValue(code, out var room) && room.IsRunning;
                panel.SetPlaying(code, _quick.IsPlaying(code) || stationRunning);
            }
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
        private async Task<bool> SendToStation(string stationId, string command)
        {
            //أي أمر لجهاز مش متصل يظهر تنبيه هادي بدل رسالة خطأ، زي الرسالة بالظبط
            if (!_server.IsConnected(stationId))
            {
                MessageBox.Show("الجهاز غير متصل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            try
            {
                bool sent = await _server.SendAsync(stationId, new NetworkMessage
                {
                    Command = command,
                    StationId = stationId
                });
                if (!sent) MessageBox.Show("لم يصل الأمر. تأكد من اتصال الجهاز.");
                return sent;
            }
            catch (Exception ex)
            {
                Logger.Log(ex, $"Failed to send command to station {stationId}.");

                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke(() =>
                    {
                        if (IsDisposed)
                            return;

                        MessageBox.Show(
                            $"فشل إرسال الأمر إلى الجهاز {stationId}\n\n{ex.Message}",
                            "خطأ في الاتصال",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    });
                }

                return false;
            }
        }

        private async Task SendMessageDirect(string stationId, string message)
        {
            if (!_server.IsConnected(stationId))
            {
                MessageBox.Show("الجهاز غير متصل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _server.SendAsync(stationId, new NetworkMessage
                {
                    StationId = stationId,
                    Command = NetCmd.Message,
                    Data = message
                });
            }
            catch (Exception ex)
            {
                Logger.Log(ex, $"Failed to send message to station {stationId}.");
                MessageBox.Show(
                    $"فشل إرسال الرسالة إلى الجهاز {stationId}\n\n{ex.Message}",
                    "خطأ في الاتصال",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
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
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    if (!IsDisposed)
                    {
                        UpdateUIBasedOnRoom(room);
                        RefreshQuickButtons();
                    }
                }));
            }
            else
            {
                UpdateUIBasedOnRoom(room);
            }  
        }      

        private void UpdateUIBasedOnRoom(RoomState room)
        {            
            // إذا كانت الشاشة الحالية هي ucPlayRoom وتعرض هذه المحطة، حدّثها            
            if (_navigator?.CurrentControl is ucPlayRoom playRoom && playRoom.RoomId == room.StationId)
                playRoom.UpdateLiveState(room);
        }    

        // ══════════════════════════════
        // Form Load
        // ══════════════════════════════
        private void frmDashboard_Load(object sender, EventArgs e)
        {
            btnBroadcast.Click += btnBroadcast_Click;
            btnStopAll.Click += btnStopAll_Click;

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
            };
            foreach (var (btn, screen) in navMap)
            {
                btn.Click += (_, _) =>
                {
                    if (screen == enScreenType.Settings && !UserSession.RequireAdmin()) return;
                    _navigator?.ClearHistory();
                    NavigateTo(screen);
                };
            }
        }

        // ══════════════════════════════
        // Logout
        // ══════════════════════════════
        private Task OnLogout()
        {
            var confirm = MessageBox.Show("هل تريد تسجيل الخروج؟", "خروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes) 
                Close();

            return Task.CompletedTask;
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

            lblUserName.Text = UserSession.CurrentUser?.FullName ?? "";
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
        private async void btnBroadcast_Click(object? sender, EventArgs e)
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

        private async void btnStopAll_Click(object? sender, EventArgs e)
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
                bool sent = await SendToStation(id, NetCmd.Stop);
                if (!sent)
                {
                    lock (errors)
                    {
                        errors.Add($"الجهاز {id}");
                    }
                }
            });

            await Task.WhenAll(tasks);

            // ✅ عرض ملخص واحد في النهاية
            if (errors.Count > 0)
            {
               MessageBox.Show($"تم إرسال أمر الإيقاف إلى {stations.Count - errors.Count} جهاز.\nفشل الإرسال إلى {errors.Count} جهاز:\n\n{string.Join("\n", errors)}", "نتيجة الإيقاف الجماعي", MessageBoxButtons.OK, MessageBoxIcon.Warning);



            }
            else
            {
                MessageBox.Show($"✅ تم إرسال أمر الإيقاف إلى جميع الأجهزة ({stations.Count}).", "إيقاف كامل", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (_closeConfirmed)
            {
                base.OnFormClosing(e);
                return;
            }

            bool hasOpen = new[] { "Table1", "PS1", "Table2", "PS2" }.Any(_quick.IsPlaying) || _roomRepository.Rooms.Values.Any(r => r.IsRunning);

            if (hasOpen && e.CloseReason == CloseReason.UserClosing && MessageBox.Show("توجد جلسات مفتوحة. هل تريد الإغلاق؟", "تأكيد",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }

            // ✅ منع الإغلاق مؤقتاً للانتظار
            e.Cancel = true;

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
                await _server.BroadcastAsync(new NetworkMessage { Command = "SERVER_CLOSING" }).WaitAsync(cts.Token);
            }
            catch (Exception ex)
            {
                Logger.Log(ex, "Failed to notify clients");
            }
            finally
            {
                _closeConfirmed = true;
                Close();
            }            
        }        

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // ✅ 1. إيقاف Timers وفك اشتراكاتها قبل Dispose
            // ★ إيقاف المؤقتات وفك الاشتراك من الأحداث
            tmrClock.Stop();
            _uiTimer.Stop();
            _uiTimer.Tick -= UiTimer_Tick;            // ✅ فك قبل Dispose

            // ✅ 2. فك اشتراكات Repository
            // ★ فك الاشتراك من حدث الـ Repository وتحريره
            _roomRepository.RoomChanged -= OnRoomChanged;

            // ✅ 3. Dispose بالترتيب الصحيح
            _uiTimer.Dispose();
            _stationManager.Dispose();
            _roomRepository.Dispose();
            _server.Dispose();

            // ✅ 4. موارد UI
            _regularFont?.Dispose();
            _boldFont?.Dispose();
            _smallFont?.Dispose();

            base.OnFormClosed(e);
        }

        private void _enableDoubleBuffering(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(control, true);

            foreach (Control child in control.Controls)
                _enableDoubleBuffering(child);
        }
    }
}