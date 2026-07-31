
using System.Data;
using System.Globalization;
using System.Runtime.Versioning;

namespace GamesClub
{
    [SupportedOSPlatform("windows")]
    public partial class frmDashboard : Form
    {
        // ══════════════════════════════
        // Fields
        // ══════════════════════════════
        private readonly clsNetworkServer _server;
        private readonly clsDatabaseHelper _db = clsDatabaseHelper.Instance;
        // قاموس: StationId → UserControl الخاص به
        private readonly Dictionary<string, ucStationCard> _cards = new();
        // Timer لتحديث العداد محلياً
        private readonly System.Windows.Forms.Timer _uiTimer;

        // Navigation stack — للرجوع للخلف
        private readonly Stack<enScreenType> _navStack = new();
        private UserControl _current = null;

        // ══════════════════════════════
        // Constructor
        // ══════════════════════════════
        public frmDashboard()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            _server = new clsNetworkServer(5555);

            _uiTimer = new System.Windows.Forms.Timer { Interval = 1000 };

            //SetupServer();
            //SetupUI();

            //SetupForm();            
        }

        
        public void NavigateTo(enScreenType screen, object param = null)
        {
            // ✅ حفظ الشاشة الحالية في الـ Stack للرجوع لاحقاً
            if (_current != null)
                _navStack.Push(GetCurrentScreen());

            // ✅ تنظيف الشاشة السابقة
            pnlContent.Controls.Clear();
            _current?.Dispose();
            _current = null;

            // ✅ تحديث الـ Sidebar
            UpdateSidebar(screen);

            // ✅ إنشاء الشاشة الجديدة
            UserControl uc = CreateScreen(screen, param);

            // ✅ ربط الأحداث
            WireEvents(uc, screen);

            // ✅ عرض الشاشة
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            _current = uc;

            // ✅ زر الرجوع — يظهر فقط في الشاشات الفرعية
            UpdateBackButton(screen);

            // ✅ عنوان الصفحة
            lblPageTitle.Text = GetTitle(screen);

            /*
            // 1. تحديث أزرار الـ Sidebar 
            UpdateSidebar(screen); // 2. مسح الشاشة الحالية وتحرير الذاكرة 

            pnlContent.Controls.Clear(); 
            _current?.Dispose(); // 3. إنشاء UserControl الشاشة الجديدة 

            UserControl uc = screen switch
            {
                enScreenType.Dashboard => new ucControlPanel(),
                enScreenType.Games => new ucGames(),
                enScreenType.Rooms => new ucPlayRooms(),
                enScreenType.RoomDetail => new ucPlayRoom(),
                enScreenType.Members => new ucMembers(),
                enScreenType.Reports => new ucReports(),
                enScreenType.Settings => new ucSettings(),
                _ => new ucControlPanel()
            };

            // 4. ربط Events إذا احتاج 
            if (uc is ucControlPanel cp) cp.ControlPanelButtonClicked += id => NavigateTo(enScreenType.Dashboard, id);
            if (uc is ucPlayRoom rooms) rooms.RoomSelected += id => NavigateTo(enScreenType.RoomDetail, id);

            // 5. إضافة الشاشة الجديدة 
            uc.Dock = DockStyle.Fill; pnlContent.Controls.Add(uc); 
            _current = uc;

            // 6. زر رجوع + عنوان الصفحة 
            btnBack.Visible = screen != enScreenType.Dashboard;
            //btnBack.Visible = screen != enScreenType.RoomDetail;

            lblPageTitle.Text = GetTitle(screen);     
            */
        }
        

        
        // ✅ الرجوع للشاشة السابقة
        public void NavigateBack()
        {
            if (_navStack.Count == 0)
            {
                NavigateTo(enScreenType.Dashboard);
                return;
            }

            var previous = _navStack.Pop();

            // تنظيف بدون إضافة للـ Stack مجدداً
            pnlContent.Controls.Clear();
            _current?.Dispose();
            _current = null;

            UpdateSidebar(previous);

            var uc = CreateScreen(previous);
            WireEvents(uc, previous);

            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            _current = uc;

            UpdateBackButton(previous);
            lblPageTitle.Text = GetTitle(previous);
        }


        private readonly INavigationHost _mainForm;



        // ══════════════════════════════
        // Factory — إنشاء الشاشات
        // ══════════════════════════════
        private UserControl CreateScreen(enScreenType screen, object param = null)
        {
            return screen switch
            {
                enScreenType.Dashboard => new ucControlPanel(),
                enScreenType.Games => new ucGames(),
                enScreenType.Rooms => new ucPlayRooms(),

                // ✅ PlayRoom تستقبل اسم الغرفة كـ param
                enScreenType.RoomDetail => param is string roomId ? new ucPlayRoom(roomId) : new ucPlayRooms(),

                //enScreenType.Members => new ucMembers(),
                enScreenType.Members => new ucMembers(_mainForm),
                enScreenType.Reports => new ucReports(),
                enScreenType.Settings => new ucSettings(_mainForm),
                _ => new ucControlPanel()
            };
        }


        // ══════════════════════════════
        // Wire Events — ربط الأحداث
        // ══════════════════════════════
        private void WireEvents(UserControl uc, enScreenType screen)
        {
            switch (uc)
            {
                // ✅ لوحة التحكم — زر سريع للألعاب
                case ucControlPanel cp:
                    cp.OnGameTypeClicked += gameType => NavigateTo(enScreenType.Games, gameType);
                    cp.OnRoomClicked += roomId => NavigateTo(enScreenType.RoomDetail, roomId);
                    break;

                // ✅ غرف اللعب — الضغط على غرفة يفتح تفاصيلها
                case ucPlayRooms rooms:
                    rooms.OnRoomSelected += roomId => NavigateTo(enScreenType.RoomDetail, roomId);
                    break;

                // ✅ غرفة اللعب — أوامر للجهاز عبر الشبكة
                case ucPlayRoom room:
                    room.OnStopRoom += async id => await SendToStation(id, NetCmd.Stop);
                    room.OnLockRoom += async id => await SendToStation(id, NetCmd.Lock);
                    room.OnUnlockRoom += async id => await SendToStation(id, NetCmd.Unlock);
                    room.OnSendMessage += async (id, msg) =>
                        await _server.SendAsync(id, new NetworkMessage
                        {
                            Command = NetCmd.Message,
                            Data = msg
                        });
                    break;

                // ✅ الأعضاء — بحث وإضافة
                case ucMembers members:
                    members.OnMemberSelected += memberId => ShowMemberDetail(memberId);
                    break;

                // ✅ التقارير — تصدير
                case ucReports reports:
                    //reports.OnExportRequested += () => ExportReport();
                    break;

                // ✅ الإعدادات — حفظ
                case ucSettings settings:
                    //settings.OnSettingsSaved += () => SetupUI();
                    break;
            }
        }

        // ══════════════════════════════
        // Back Button
        // ══════════════════════════════
        private void UpdateBackButton(enScreenType screen)
        {
            // ✅ يظهر فقط لو فيه شاشة سابقة في الـ Stack
            btnBack.Visible = _navStack.Count > 0;
        }

        private enScreenType GetCurrentScreen()
        {
            return _current switch
            {
                ucControlPanel => enScreenType.Dashboard,
                ucGames => enScreenType.Games,
                ucPlayRooms => enScreenType.Rooms,
                ucPlayRoom => enScreenType.RoomDetail,
                ucMembers => enScreenType.Members,
                ucReports => enScreenType.Reports,
                ucSettings => enScreenType.Settings,
                _ => enScreenType.Dashboard
            };
        }

        // ══════════════════════════════
        // Sidebar
        // ══════════════════════════════

        //private void UpdateSidebar(enScreenType active)
        //{
        //    // ✅ غرفة اللعب تُضيء زر "غرف اللعب" في الـ Sidebar
        //    var sidebarActive = active == enScreenType.RoomDetail ? enScreenType.Rooms : active;

        //    var items = new[]
        //    {
        //        (enScreenType.Dashboard, pnlNavItem_ControlPanel, pnlIndicator_ControlPanel, btnNav_Dashboard),
        //        (enScreenType.Games,     pnlNavItem_Games,        pnlIndicator_Games,        btnNav_Games),
        //        (enScreenType.Rooms,     pnlNavItem_Rooms,        pnlIndicator_Rooms,        btnNav_Rooms),
        //        (enScreenType.Members,   pnlNavItem_Members,      pnlIndicator_Members,      btnNav_Members),
        //        (enScreenType.Reports,   pnlNavItem_Reports,      pnlIndicator_Reports,      btnNav_Reports),
        //        (enScreenType.Settings,  pnlNavItem_Settings,     pnlIndicator_Settings,     btnNav_Settings),
        //    };

        //    foreach (var (type, pnl, indicator, btn) in items)
        //    {
        //        bool on = type == sidebarActive;
        //        pnl.BackColor = on ? Color.FromArgb(0x1c, 0x2d, 0x40) : Color.Transparent;
        //        indicator.Visible = on;
        //        btn.ForeColor = on ? Color.FromArgb(0x79, 0xc0, 0xff) : Color.FromArgb(0x8b, 0x94, 0x9e);
        //        btn.Font = new Font("Segoe UI", 10f, on ? FontStyle.Bold : FontStyle.Regular);
        //    }
        //}

        private void UpdateSidebar(enScreenType active)
        {
            var items = new[]{
                                (enScreenType.Dashboard, pnlNavItem_ControlPanel, pnlIndicator_ControlPanel, btnNav_Dashboard),
                                (enScreenType.Games, pnlNavItem_Games, pnlIndicator_Games, btnNav_Games),
                                (enScreenType.Rooms, pnlNavItem_Rooms, pnlIndicator_Rooms, btnNav_Rooms),
                                (enScreenType.Members, pnlNavItem_Members, pnlIndicator_Members, btnNav_Members),
                                (enScreenType.Reports, pnlNavItem_Reports, pnlIndicator_Reports, btnNav_Reports),
                                (enScreenType.Settings, pnlNavItem_Settings, pnlIndicator_Settings, btnNav_Settings),
                             };

            foreach (var (type, pnl, indicator, btn) in items)
            {
                bool on = type == active;
                pnl.BackColor = on ? Color.FromArgb(0x1c, 0x2d, 0x40) : Color.Transparent;
                indicator.Visible = on;
                btn.ForeColor = on ? Color.FromArgb(0x79, 0xc0, 0xff) : Color.FromArgb(0x8b, 0x94, 0x9e);
                btn.Font = new Font("Segoe UI", 10f, on ? FontStyle.Bold : FontStyle.Regular);
            }
        }


        // ══════════════════════════════
        // Form Load
        // ══════════════════════════════
        private void frmDashboard_Load(object sender, EventArgs e)
        {
            // ✅ ربط أزرار الـ Sidebar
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
                    _navStack.Clear(); // ✅ Sidebar يمسح الـ Stack
                    NavigateTo(screen);
                };
            }

            // ✅ زر الرجوع
            btnBack.Click += (_, _) => NavigateBack();

            // ✅ زر الخروج
            btnNav_Logout.Click += (_, _) => OnLogout();

            // ✅ الشاشة الافتراضية
            NavigateTo(enScreenType.Dashboard);
            tmrClock.Start();
        }


        //private void frmDashboard_Load(object sender, EventArgs e)
        //{
        //    // Handler واحد لكل أزرار الـ 
        //    foreach (var btn in new[] { btnNav_Dashboard, btnNav_Games, btnNav_Rooms, btnNav_Members, btnNav_Reports, btnNav_Settings })
        //    {
        //        btn.Click += (s, _) =>
        //        {
        //            if (Enum.TryParse<enScreenType>(((Button)s).Tag?.ToString(), out var scr)) NavigateTo(scr);
        //        };
        //    }

        //    btnBack.Click += (_, _) => NavigateTo(enScreenType.Dashboard);

        //    // تحميل لوحة التحكم أول ما يفتح التطبيق 
        //    NavigateTo(enScreenType.Dashboard);
        //    tmrClock.Start();
        //}


        // ══════════════════════════════
        // Members Helper
        // ══════════════════════════════
        private void ShowMemberDetail(string memberId)
        {
            // ✅ افتح popup أو navigate لتفاصيل العضو
            using var dlg = new frmMemberDetail(memberId);
            dlg.ShowDialog(this);
        }

        // ══════════════════════════════
        // Reports Helper
        // ══════════════════════════════
        private void ExportReport()
        {
            // ✅ تصدير التقرير — يُنفَّذ في ucReports نفسه
        }

        // ══════════════════════════════
        // Logout
        // ══════════════════════════════
        private void OnLogout()
        {
            var confirm = MessageBox.Show("هل تريد تسجيل الخروج؟", "خروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _server.BroadcastAsync(new NetworkMessage
            {
                Command = "SERVER_CLOSING",
                Data = "Manager logged out"
            }).Wait();

            Application.Restart();
        }

        // ══════════════════════════════
        // Clock
        // ══════════════════════════════    
        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt", new CultureInfo("ar-EG"));
        }

        // ══════════════════════════════
        // Titles
        // ══════════════════════════════     
        private string GetTitle(enScreenType s) => s switch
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





        // ══════════════════════════════
        // Setup
        // ══════════════════════════════
        private void SetupUI()
        {
            // ✅ lblTitle يعرض اسم النادي
            lblTitle.Text = $"🎮 {Properties.Settings.Default.ClubName}" + " — لوحة التحكم";

            // ✅ lblServerStatus مخفي — في StatusBar بدلاً منه
            lblServerStatus.Text = $"🟢 Server: 5555";
            lblServerStatus.Font = new Font("Segoe UI", 9);
        }

        private void SetupServer()
        {
            _server.OnStationConnected += id => this.Invoke(() => OnStationConnected(id));
            _server.OnStationDisconnected += id => this.Invoke(() => OnStationDisconnected(id));
            _server.OnMessageReceived += msg => this.Invoke(() => OnMessageReceived(msg));
            _server.Start();

            // ✅ Timer يحدّث العداد كل ثانية
            _uiTimer.Tick += (s, e) => UpdateAllTimers();
            _uiTimer.Start();
        }





        //private void SetupForm()
        //{
        //    this.Text = "نادي الألعاب — اللوحة الرئيسية";
        //    this.WindowState = FormWindowState.Maximized;
        //    this.BackColor = Color.FromArgb(26, 31, 46);
        //    flowStations.BackColor = Color.FromArgb(26, 31, 46);
        //    flowStations.Padding = new Padding(10);
        //}

        //private void SetupServer()
        //{
        //    _server.OnStationConnected += OnStationConnected;
        //    _server.OnStationDisconnected += OnStationDisconnected;
        //    _server.OnMessageReceived += OnMessageReceived;
        //    _server.Start();

        //    lblServerStatus.Text = "🟢 Server Running :5555";
        //    lblServerStatus.ForeColor = Color.LimeGreen;
        //}

        // ══════════════════════════════
        // Server Events
        // ══════════════════════════════
        // ✅ جهاز جديد اتصل
        private void OnStationConnected(string stationId)
        {
            // ✅ لو الكارت موجود من قبل (Reconnect) — حدّثه
            if (_cards.ContainsKey(stationId))
            {
                _cards[stationId].SetOnline();
            }
            else
            {
                var card = new ucStationCard(stationId);
                card.OnStopClicked += async id => await SendToStation(id, NetCmd.Stop);
                card.OnLockClicked += async id => await SendToStation(id, NetCmd.Lock);
                card.OnUnlockClicked += async id => await SendToStation(id, NetCmd.Unlock);
                card.OnMessageClicked += async id => await SendMessageTo(id);

                _cards[stationId] = card;
                //flowStations.Controls.Add(card);
            }

            UpdateConnectedCount();

            lblConnected.Text = $"Connected: {_server.GetConnectedStations().Count}";
        }





        // ✅ جهاز قطع اتصاله
        private void OnStationDisconnected(string stationId)
        {
            if (_cards.TryGetValue(stationId, out var card))
                card.SetOffline();

            UpdateConnectedCount();

            // ✅ أبلغ المسؤول بصوت
            System.Media.SystemSounds.Exclamation.Play();


            //this.Invoke(() =>
            //{
            //    MarkStationOffline(stationId);
            //    UpdateConnectedCount();               
            //});
        }

        // ✅ استقبال رسالة من جهاز
        private void OnMessageReceived(NetworkMessage msg)
        {
            if (!_cards.TryGetValue(msg.StationId, out var card)) return;

            switch (msg.Command)
            {
                case NetCmd.Status:
                case NetCmd.Heartbeat:
                    // ✅ حدّث الكارت بالبيانات الجديدة
                    card.UpdateStatus(msg.IsRunning, msg.Seconds, msg.PlayerName, msg.GameType);

                    // ✅ لو الشاشة الحالية هي غرفة اللعب دي — حدّثها
                    if (_current is ucPlayRoom room && room.RoomId == msg.StationId)
                        room.UpdateLiveStatus(msg);
                    break;

                case NetCmd.SessionEnd:
                    // ✅ احفظ الجلسة في الداتابيز
                    SaveRemoteSession(msg);
                    card.SetSessionEnded();
                    break;

                case NetCmd.Connect:
                    card.SetGameType(msg.GameType);
                    card.SetOnline();
                    break;
            }
        }



        // ══════════════════════════════
        // Timer — يحدّث العداد محلياً
        // ══════════════════════════════
        private void UpdateAllTimers()
        {
            foreach (var card in _cards.Values)
                card.TickIfRunning();
        }

        // ══════════════════════════════
        // Session Save حفظ جلسة Client في الداتابيز
        // ══════════════════════════════
        private void SaveRemoteSession(NetworkMessage msg)
        {
            // ✅ بناء EventArgs من بيانات الشبكة
            if (!decimal.TryParse(msg.Data, out decimal fees))
                fees = 0;

            var args = new SessionCompletedEventArgs(timeText: TimeSpan.FromSeconds(msg.Seconds).ToString(@"hh\:mm\:ss"),
                timeInSecond: msg.Seconds,
                ratePerHour: msg.HourlyRate,
                totalFees: fees,
                tablePlayer: msg.PlayerName,
                tableTitle: msg.StationId,
                gameType: msg.GameType,
                sessionDate: msg.Timestamp);

            bool saved = _db.SaveSession(args);

            // ✅ أظهر الإيصال على المسؤول أيضاً
            if (saved)
                ShowRemoteReceipt(msg, fees);
        }



        // ✅ الإيصال يظهر عند المسؤول
        private void ShowRemoteReceipt(NetworkMessage msg, decimal fees)
        {
            var dt = new DataTable();
            dt.Columns.Add("Station");
            dt.Columns.Add("Player");
            dt.Columns.Add("Game");
            dt.Columns.Add("Duration");
            dt.Columns.Add("Total (EGP)");
            dt.Columns.Add("Date");

            dt.Rows.Add(msg.StationId, msg.PlayerName, msg.GameType, TimeSpan.FromSeconds(msg.Seconds).ToString(@"hh\:mm\:ss"), $"{fees:F2}", msg.Timestamp.ToString("dd/MM/yyyy HH:mm"));

            // ✅ اطبع الإيصال من جانب المسؤول
            if (MessageBox.Show(
                                $"Session ended on {msg.StationId}\n" +
                                $"Player: {msg.PlayerName}\n" +
                                $"Total: {fees:F2} EGP\n\nPrint receipt?",
                                "Session Complete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information) == DialogResult.Yes)
            {
                using var printer = new clsGenericPrinter(dt, $"Receipt — {msg.StationId}")
                {
                    HeaderBackColor = Color.DarkGreen,
                    ShowPageNumbers = false
                };
                printer.PrintWithPreview();
            }
        }


        // ══════════════════════════════
        // Commands Helper
        // ══════════════════════════════
        private void UpdateConnectedCount()
        {
            int count = _server.GetConnectedStations().Count;
            lblConnected.Text = $"متصل : {count}";
        }

        // ══════════════════════════════
        // إرسال الأوامر
        // ══════════════════════════════      
        private async Task SendToStation(string stationId, string command)
        {
            await _server.SendAsync(stationId, new NetworkMessage { Command = command, StationId = stationId });
        }

        private async Task SendMessageTo(string stationId)
        {
            string msg = Microsoft.VisualBasic.Interaction.InputBox("أدخل الرسالة لإرسالها:", $"رسالة → {stationId}", "");
            if (string.IsNullOrWhiteSpace(msg)) return;

            await _server.SendAsync(stationId, new NetworkMessage { Command = NetCmd.Message, Data = msg });
        }

        // ══════════════════════════════
        // Button Events
        // ══════════════════════════════        
        // ✅ زر إرسال رسالة لكل الأجهزة
        private async void btnBroadcast_Click(object sender, EventArgs e)
        {
            string msg = txtbMessage.Text.Trim();
            if (string.IsNullOrWhiteSpace(msg)) return;

            await _server.BroadcastAsync(new NetworkMessage
            {
                Command = NetCmd.Message,
                Data = msg
            });
            txtbMessage.Clear();
        }

        private async void btnStopAll_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("إيقاف جميع الجلسات؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            // ✅ أرسل Stop لكل الأجهزة المتصلة
            foreach (var id in _server.GetConnectedStations())
                await SendToStation(id, NetCmd.Stop);
        }

        // ══════════════════════════════
        // Cleanup
        // ══════════════════════════════
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // ✅ أبلغ كل الأجهزة بإغلاق المسؤول
            _server.BroadcastAsync(new NetworkMessage
            {
                Command = "SERVER_CLOSING",
                Data = "Manager is closing"
            }).Wait();

            _uiTimer.Stop();
            _uiTimer.Dispose();
            _server.Dispose();
            _current?.Dispose();
            base.OnFormClosed(e);
        }

        






        /*

        // ✅ تحديث كارت الجهاز
        private void UpdateStationCard(NetworkMessage msg)
        {
            if (!_stationCards.TryGetValue(msg.StationId, out var card)) return;

            // ✅ جلب الـ Labels بالاسم         
            var lblGame = GetLabel(card, "lblGame");
            var lblStatus = GetLabel(card, "lblStatus");
            var lblPlayer = GetLabel(card, "lblPlayer");
            var lblTime = GetLabel(card, "lblTime");

            //if (msg.Command == NetCmd.Status || msg.Command == NetCmd.Heartbeat)       
            if (msg.Command is NetCmd.Status or NetCmd.Heartbeat)
            {
                if (lblGame != null) lblGame.Text = msg.GameType;
                if (lblPlayer != null) lblPlayer.Text = string.IsNullOrEmpty(msg.PlayerName) ? "—" : msg.PlayerName;
                if (lblTime != null) lblTime.Text = TimeSpan.FromSeconds(msg.Seconds).ToString(@"hh\:mm\:ss");

                if (lblStatus != null)
                {
                    lblStatus.Text = msg.IsRunning ? "🟢 تشغيل" : "⚪ عاطل";
                    lblStatus.ForeColor = msg.IsRunning ? Color.LimeGreen : Color.Gray;
                }

                card.BackColor = msg.IsRunning ? Color.FromArgb(20, 0, 80, 0) : Color.FromArgb(22, 34, 56);
            }

            if (msg.Command == NetCmd.SessionEnd)
            {
                if (lblStatus != null)
                {
                    lblStatus.Text = "✅ انتهت الجلسة - Session Done";
                    lblStatus.ForeColor = Color.FromArgb(192, 221, 122);
                }
            }
        }

        private void MarkStationOffline(string stationId)
        {
            if (!_stationCards.TryGetValue(stationId, out var card)) return;

            card.BackColor = Color.FromArgb(50, 50, 50);
            var lbl = GetLabel(card, "lblStatus");
            if (lbl != null)
            {
                lbl.Text = "🔴 غير متصل";
                lbl.ForeColor = Color.OrangeRed;
            }
        }
        */


    }
}