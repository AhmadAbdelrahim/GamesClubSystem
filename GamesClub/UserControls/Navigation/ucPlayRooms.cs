
using GamesClub.Services;
using GamesClub_BeL.Core;
using GamesClubShared;

namespace GamesClub
{
    public partial class ucPlayRooms : UserControl
    {
        // ✅ الحدث اللي بيستقبله Dashboard
        // ✅ Event — Dashboard يستمع له
        public event Action<string> OnRoomSelected;
        private readonly RoomRepository _repository;

        public ucPlayRooms(RoomRepository repository)
        {
            InitializeComponent();
            UiHelpers.ComingSoon(btnNewRoom);
            _repository = repository;

            _repository.RoomChanged += Repository_RoomChanged;
            Disposed += (_, _) => _repository.RoomChanged -= Repository_RoomChanged;
            LoadRooms();
            uiDataGridView1.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                string stationId = uiDataGridView1.Rows[e.RowIndex].Tag?.ToString() ?? "";
                if (stationId != "") OnRoomSelected?.Invoke(stationId);
            };
        }

        private void LoadRooms()
        {
            uiDataGridView1.Rows.Clear();
            foreach (RoomState room in _repository.Rooms.Values)
            {
                int rowIndex = uiDataGridView1.Rows.Add(
                    room.StationId,
                    room.IsRunning ? "شغالة" : "متاحة",
                    room.PlayerName,
                    TimeSpan.FromSeconds(room.Seconds).ToString(@"hh\:mm\:ss"),
                    "افتح");
                uiDataGridView1.Rows[rowIndex].Tag = room.StationId;
            }
        }

        private void Repository_RoomChanged(object? sender, RoomState room)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => Repository_RoomChanged(sender, room));

                return;
            }

            UpdateRoom(room);
        }
        private void UpdateRoom(RoomState room)
        {

        }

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
