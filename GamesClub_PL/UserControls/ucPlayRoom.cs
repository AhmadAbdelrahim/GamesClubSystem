using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xunit.v3;

namespace GamesClub_PL
{
    public partial class ucPlayRoom : UserControl
    {
       


        // ✅ Events للـ Dashboard
        public event Action OnBackRequested;
        public event Action<string, SessionCompletedEventArgs> OnGameEnded;

        private readonly string _roomId;
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
        private int _seconds = 0;
        private bool _isRunning = false;

        public ucPlayRoom(string roomId)
        {
            InitializeComponent();
            _roomId = roomId;
            LoadRoom();
        }

        private void LoadRoom()
        {
            lblRoomName.Text = $"غرفة اللعب — {_roomId}";
            _timer.Tick += (_, _) =>
            {
                _seconds++;
                lblTopTimer.Text = TimeSpan.FromSeconds(_seconds).ToString(@"hh\:mm\:ss");
            };
        }

        // ✅ إنهاء اللعبة
        private void btnEndGame_Click(object sender, EventArgs e)
        {
            if (!_isRunning) return;

            _timer.Stop();
            _isRunning = false;

            decimal fees = Math.Round((_seconds / 3600m) * 50m, 2); // السعر من الإعدادات

            var args = new SessionCompletedEventArgs(
                timeText: TimeSpan.FromSeconds(_seconds).ToString(@"hh\:mm\:ss"),
                timeInSecond: _seconds,
                ratePerHour: 50m,
                totalFees: fees,
                tablePlayer: lblPlayerName.Text,
                tableTitle: _roomId,
                gameType: "بلياردو",
                sessionDate: DateTime.Now);

            // ✅ أبلغ الـ Dashboard
            OnGameEnded?.Invoke(_roomId, args);
        }

        // ✅ زر الرجوع داخل الشاشة (اختياري — الرئيسي في Dashboard)
        private void btnBack_Click(object sender, EventArgs e)
            => OnBackRequested?.Invoke();

        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing)
        //    {
        //        _timer.Stop();
        //        _timer.Dispose();
        //        components?.Dispose();
        //    }
        //    base.Dispose(disposing);
        //}








        public string RoomId { get; }

        // ✅ Events للـ Dashboard
        public event Action<string> OnStopRoom;
        public event Action<string> OnLockRoom;
        public event Action<string> OnUnlockRoom;
        public event Action<string, string> OnSendMessage;


        public void UpdateLiveStatus(NetworkMessage msg)
        {
            lblTopTimer.Text = TimeSpan.FromSeconds(msg.Seconds).ToString(@"hh\:mm\:ss");
            lblPlayerName.Text = msg.PlayerName;
            // تحديث الألوان حسب الحالة
        }

        private void btnStop_Click(object sender, EventArgs e) => OnStopRoom?.Invoke(RoomId);

        private void btnLock_Click(object sender, EventArgs e) => OnLockRoom?.Invoke(RoomId);

        private void btnSend_Click(object sender, EventArgs e) => OnSendMessage?.Invoke(RoomId, txtbMessage.Text.Trim());

    }
}
