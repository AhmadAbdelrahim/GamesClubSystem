using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GamesClub_BeL;

namespace GamesClub_PL
{
    public partial class ucPlayRooms : UserControl
    {
        // ✅ الحدث اللي بيستقبله Dashboard
        // ✅ Event — Dashboard يستمع له
        public event Action<string> OnRoomSelected;

        public ucPlayRooms()
        {
            InitializeComponent();
            //LoadRooms();

        }

        //private void LoadRooms()
        //{
        //    // مثال — في الواقع تجيب من DB
        //    var rooms = new[]
        //    {
        //    new { Id = "table-1",   Name = "Table 1",   Type = "بلياردو",  Players = "1/2", Active = true  },
        //    new { Id = "console-1", Name = "Console 1", Type = "جهاز",     Players = "0/2", Active = false },
        //    new { Id = "console-2", Name = "Console 2", Type = "جهاز",     Players = "0/2", Active = false },
        //    new { Id = "snooker-1", Name = "Snooker 1", Type = "ترابيزة",  Players = "0/2", Active = false },
        //};

        //    // بناء الـ Cards ديناميكياً
        //    flowRooms.Controls.Clear();
        //    foreach (var room in rooms)
        //    {
        //        var card = new ucRoomCard(room.Id, room.Name, room.Type, room.Players, room.Active);

        //        // ✅ عند الضغط — أطلق الـ Event
        //        card.OnJoinClicked += roomId => OnRoomSelected?.Invoke(roomId);

        //        flowRooms.Controls.Add(card);
        //    }

        //    lblTotal.Text = $"إجمالي الغرف: {rooms.Length} غرف";
        //}

        //private void btnRefresh_Click(object sender, EventArgs e) => LoadRooms();

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // فلترة حسب نوع اللعبة
            string filter = cmbFilter.SelectedItem?.ToString() ?? "جميع الألعاب";
            // ... منطق الفلترة
        }





        private void RoomCard_Click(object sender, EventArgs e)
        {
            // عند الضغط على أي غرفة
            if (sender is Control ctrl && ctrl.Tag is string roomId)
                OnRoomSelected?.Invoke(roomId);
        }
    }
}