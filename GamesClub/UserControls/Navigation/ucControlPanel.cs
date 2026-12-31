using GamesClub.Services;
using GamesClub.UserControls.Controls;
using GamesClub_BeL;
using GamesClub_BeL.Core;
using GamesClub_BeL.Entities;
using GamesClubShared;
using GamesClubShared.Logging;
using GamesClubShared.Network;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using Timer = System.Windows.Forms.Timer;

namespace GamesClub.UserControls.Navigation
{
    public partial class ucControlPanel : UserControl
    {
        private readonly CancellationTokenSource _cts = new();

        // ─── Events ───
        public event Action<string>? OnRoomClicked;

        public event Action<string>? OnQuickPlayClicked;

        // ─── Fields ───
        private readonly RoomRepository _roomRepository;
        private readonly NetworkServer _networkServer;
        private readonly Reports_BL _reportsBL;
        private readonly Timer _updateTimer;
        private int _cachedTotalRooms = 0;

        // ─── Constructor ───
        public ucControlPanel(RoomRepository roomRepository, NetworkServer networkServer, Reports_BL reportsBL)
        {
            SetDoubleBuffered();
            InitializeComponent();

            _roomRepository = roomRepository ?? throw new ArgumentNullException(nameof(roomRepository));
            _networkServer = networkServer ?? throw new ArgumentNullException(nameof(networkServer));
            _reportsBL = reportsBL ?? throw new ArgumentNullException(nameof(reportsBL));
                      
            // إعداد المؤقت (كل ثانية)
            _updateTimer = new Timer { Interval = 1000 };
            _updateTimer.Tick += (s, e) => UpdateDynamicData();

            _initializeDashboardValues();
            UpdateDynamicData();
            // تحديث الأرقام الثابتة (مرة عند التحميل)
            LoadStaticData();

            _updateTimer.Start();
            _wireQuickCards();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            _updateTimer.Stop();
            _updateTimer.Dispose();

            _cts.Cancel();
            _cts.Dispose();

            base.OnHandleDestroyed(e);
        }

        private void _initializeDashboardValues()
        {
            lblActiveGames.Text = "0";
            lblTotalRooms.Text = "—";
            lblUptime.Text = "00:00:00";
            lblConnectedMembers.Text = "0";
        }

        // ✅ تفعيل DoubleBuffered بالقوة — يعمل على كل إصدارات .NET
        private void SetDoubleBuffered()
        {
            typeof(Control)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance)
                ?.SetValue(this, true);
        }

        // ✅ منع WM_ERASEBKGND = لا وميض للخلفية
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        // ✅ رسم الخلفية مرة واحدة فقط
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var brush = new SolidBrush(BackColor);
            e.Graphics.FillRectangle(brush, e.ClipRectangle);
        }

        // ─── تحميل البيانات الثابتة (عدد الطاولات الكلي) ───
        private async void LoadStaticData()     // void مقبول لـ fire-and-forget UI
        {
            try
            {
                _cachedTotalRooms = await _reportsBL.GetTotalTablesCountAsync(_cts.Token).ConfigureAwait(true); // true لأن نحدّث UI 
                //_cachedTotalRooms = await _reportsBL.GetTotalTablesCountAsync();
                lblTotalRooms.Text = _cachedTotalRooms.ToString();
            }
            catch (OperationCanceledException) { /* تم إلغاؤها عمداً */ }
            catch (Exception ex)
            {
                Logger.Log(ex, "Error loading total tables count.");
                if (!IsDisposed) lblTotalRooms.Text = "—";                
            }
        }

        // ─── تحديث البيانات الديناميكية (كل ثانية) ───
        private void UpdateDynamicData()
        {
            if (IsDisposed || !IsHandleCreated) return; // ✅ Guard ضروري 
            try
            {             
                // 1. الألعاب النشطة (عدد الغرف التي IsRunning == true)
                int activeGames = _roomRepository.Rooms.Values.Count(r => r.IsRunning && r.IsOnline);
                UiHelpers.SetText(lblActiveGames, activeGames.ToString());

                // 2. مدة التشغيل (أطول جلسة نشطة حالياً)
                var activeRooms = _roomRepository.Rooms.Values.Where(r => r.IsRunning && r.IsOnline);
                int maxSeconds = activeRooms.Any() ? activeRooms.Max(r => r.Seconds) : 0;
                UiHelpers.SetText(lblUptime, TimeSpan.FromSeconds(maxSeconds).ToString(@"hh\:mm\:ss"));

                // 3. الأعضاء المتصلون (عدد المحطات المتصلة بالشبكة)
                int connectedCount = _networkServer.GetConnectedStations().Count;
                UiHelpers.SetText(lblConnectedMembers, connectedCount.ToString());

                // ملاحظة: عدد غرف اللعب (lblTotalRooms) ثابت ولا يتغير كل ثانية، يتم تحديثه مرة واحدة.
                // لكن يمكن إضافة زر تحديث يدوي أو تحديث كل 5 دقائق إذا أردت.
            }
            catch (ObjectDisposedException)
            {
                _updateTimer.Stop();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, "UpdateDynamicData error.");
            }
        }

        private void _wireQuickCards()
        {
            _wireCard(pnlQuickCard, "Table1");
            _wireCard(uiPanel8, "PS1");
            _wireCard(uiPanel9, "Table2");
            _wireCard(uiPanel10, "PS2");

            pictureBox9.Image = Properties.Resources.Pool1Card_Gray;
            pictureBox3.Image = Properties.Resources.Pool1Card_Gray;
            pictureBox2.Image = Properties.Resources.PlayStation1Card_Gray;
            pictureBox6.Image = Properties.Resources.PlayStation1Card_Gray;

            btnPlay.Click += (_, _) => OnQuickPlayClicked?.Invoke("Table1");
            uiButton2.Click += (_, _) => OnQuickPlayClicked?.Invoke("PS1");
            uiButton3.Click += (_, _) => OnQuickPlayClicked?.Invoke("Table2");
            uiButton4.Click += (_, _) => OnQuickPlayClicked?.Invoke("PS2");
        }

        public void SetPlaying(string code, bool playing)
        {
            var button = code switch { "Table1" => btnPlay, "PS1" => uiButton2, "Table2" => uiButton3, _ => uiButton4 };
            button.Text = playing ? "إنهاء ودفع" : "تشغيل";
        }

        //الضغط على أي جزء في البطاقة، ما عدا زر «تشغيل»، يطلق حدث الغرفة برقمها، والمؤشر يبقى يد
        private void _wireCard(Control card, string roomId)
        {
            card.Cursor = Cursors.Hand;
            card.Click += (s, e) => OnRoomClicked?.Invoke(roomId);

            foreach (Control child in card.Controls)
            {
                if (child is Button or Sunny.UI.UIButton) continue;
                _wireCard(child, roomId);
            }
        }
    }
}