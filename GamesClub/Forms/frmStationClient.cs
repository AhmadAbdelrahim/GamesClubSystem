
using System.Configuration;
using GamesClub.UserControls.Base;
using GamesClubShared.Enums;
using GamesClubShared.Network;
using GamesClubShared.Session;


namespace GamesClub
{
    public partial class frmStationClient : Form
    {
        // ══════════════════════════════
        // Fields
        // ══════════════════════════════
        private NetworkClient? _network;
        private frmLockScreen? _lockScreen;

        // ✅ الإعدادات من App.config      
        private readonly string _serverIp = System.Configuration.ConfigurationManager.AppSettings["ServerIP"] ?? "127.0.0.1";
        private readonly string _stationId = System.Configuration.ConfigurationManager.AppSettings["StationId"] ?? "Table1";
        private readonly string _gameType = System.Configuration.ConfigurationManager.AppSettings["GameType"] ?? "بلياردو";
        private readonly int _serverPort = int.TryParse(System.Configuration.ConfigurationManager.AppSettings["ServerPort"], out int p) ? p : 5555;
        private readonly string _token = System.Configuration.ConfigurationManager.AppSettings["StationToken"] ?? "";

        // ✅ المرجع للكنترول الفعلي
        private ucBaseGame? _gameControl;


        // ══════════════════════════════
        // Constructor
        // ══════════════════════════════
        public frmStationClient()
        {
            InitializeComponent();
            SetupForm();
            LoadGameControl();

            // ✅ أبدأ Timer الحالة هنا
            timerStatus.Interval = 2000; // كل 2 ثانية
            timerStatus.Start();         // ← إصلاح
        }
        // ══════════════════════════════
        // Setup
        // ══════════════════════════════
        private void SetupForm()
        {
            string stationName = _stationId switch
            {
                "Table1" => "ترابيزة 1",
                "Table2" => "ترابيزة 2",
                "PS1" => "جهاز 1",
                "PS2" => "جهاز 2",
                _ => _stationId
            };
            this.Text = $"نادي الألعاب — {stationName}";
            this.WindowState = FormWindowState.Maximized;
            lblStationInfo.Text = $"{_gameType} — {stationName}";
            lblNetworkStatus.Text = "🔴 جاري الاتصال...";
        }

        // ✅ تحديد نوع الكنترول من App.config
        private void LoadGameControl()
        {
            ucBaseGame ctrl = _gameType switch
            {
                "بلياردو" => new uc8Pool(),
                "بلاي ستيشن" => new ucPlayStation(),
                "Pool" => new uc8Pool(),
                "PlayStation" => new ucPlayStation(),
                _ => new uc8Pool()
            };

            // ✅ اشترك في حدث نهاية الجلسة
            ctrl.OnSessionComplete += OnSessionComplete;
            ctrl.Dock = DockStyle.None;
            ctrl.Anchor = AnchorStyles.None;
            
            ctrl.Location = new Point(
                (pnlGame.Width - ctrl.Width) / 2,
                (pnlGame.Height - ctrl.Height) / 2);

            pnlGame.Controls.Clear();
            pnlGame.Controls.Add(ctrl);

            _gameControl = ctrl;
        }

        // ══════════════════════════════
        // Network
        // ══════════════════════════════
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await ConnectToServerAsync();
        }

        private async Task ConnectToServerAsync()
        {
            _network = new NetworkClient(_serverIp, _stationId, _gameType, _token, _serverPort);
            _network.OnCommandReceived += ExecuteServerCommand;
            _network.ConnectionChanged += online =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(() =>
                {
                    lblNetworkStatus.Text = online ? "🟢 متصل بالمسؤول" : "🟡 جاري إعادة الاتصال...";
                    lblNetworkStatus.ForeColor = online ? Color.LimeGreen : Color.Orange;
                });
            };
            await _network.ConnectAsync();
        }

        // ══════════════════════════════
        // استقبال أوامر من المسؤول
        // ══════════════════════════════
        // ✅ تنفيذ الأمر من المدير
        private void ExecuteServerCommand(NetworkMessage msg)
        {
            // ✅ Invoke آمن
            if (this.IsDisposed) return;

            this.Invoke(() =>
            {
                switch (msg.Command)
                {
                    case "SERVER_CLOSING":
                        MessageBox.Show( "تم إغلاق النظام من المسؤول.\n" + "يرجى مراجعة الكاشير.", "انقطع الاتصال",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        lblNetworkStatus.Text = "🔴 المسؤول أغلق النظام";
                        lblNetworkStatus.ForeColor = Color.OrangeRed;

                 
                        //MessageBox.Show("The manager has closed the system.\n" + "Please contact the cashier.", "Server Disconnected",
                        //    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;

                    case NetCmd.Stop:
                        // ✅ إيقاف الجلسة
                        _gameControl?.ForceStop();
                        //ctrl8Pool1.ForceStop(); // دالة جديدة
                        break;

                    case NetCmd.Lock:
                        // ✅ قفل الشاشة
                        ShowLockScreen("⏰ انتهت الجلسة\nيرجى الدفع عند الكاشير");
                        break;

                    case NetCmd.Unlock:
                        // ✅ افتح الشاشة
                        HideLockScreen();
                        break;

                    case NetCmd.Message:
                        // ✅ رسالة من الكاشير
                        ShowCashierMessage(msg.Data);
                        break;
                }
            });
        }


        // ══════════════════════════════
        // عند انتهاء الجلسة من الكنترول
        // ══════════════════════════════      
        private async void OnSessionComplete(object? sender, SessionCompletedEventArgs e)
        {
            if (_network != null)
                await _network.SendSessionEndAsync(e.TimeInSecond, e.TablePlayer);
        }

        // ══════════════════════════════
        // Timer — يرسل الحالة كل 2 ثانية
        // ══════════════════════════════
        private async void timerStatus_Tick(object sender, EventArgs e)
        {
            // ✅ اقرأ الحالة من الكنترول وأرسلها
            if (_network?.IsConnected != true) return;
            if (_gameControl == null) return;

            // ✅ حدّث الـ Client بالحالة الفعلية
            _network.UpdateCurrentStatus(_gameControl.IsRunning, _gameControl.CurrentSeconds, _gameControl.TablePlayer);

            await _network.SendStatusAsync(_gameControl.IsRunning, _gameControl.CurrentSeconds, _gameControl.TablePlayer);


                        
            //if (_network?.IsConnected == true && _gameControl != null)
            //{
            //    await _network.SendStatusAsync(_gameControl.IsRunning, _gameControl.CurrentSeconds, _gameControl.TablePlayer);
            //}
        }

        // ✅ إرسال حالة الجلسة للمدير كل ثانية
        // استدعِها من timer1_Tick في الكنترول
        public async Task ReportStatusAsync(bool isRunning, int seconds, string playerName)
        {
            if (_network?.IsConnected == true)
                await _network.SendStatusAsync(isRunning, seconds, playerName);
        }

        // ══════════════════════════════
        // Helpers
        // ══════════════════════════════
        private void ShowLock(string message)
        {
            if (_lockScreen != null) return;
            _lockScreen = new frmLockScreen(message);
            _lockScreen.Show(this);
        }

        private void ShowLockScreen(string message)
        {
            if (_lockScreen != null) return;
            _lockScreen = new frmLockScreen(message);
            _lockScreen.FormClosed += (s, e) => _lockScreen = null;
            _lockScreen.Show(this);
        }

        private void ShowCashierMessage(string msg)
        {
            MessageBox.Show(msg, "📢 رسالة من الكاشير",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1,
            MessageBoxOptions.DefaultDesktopOnly);


        }

        private void HideLockScreen()
        {
            if (_lockScreen == null) return;
            _lockScreen.AllowClose = true;
            _lockScreen.Close();
            _lockScreen = null;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerStatus.Stop();
            _network?.Dispose();
            base.OnFormClosed(e);
        }       
    }
}
