
using GamesClubShared;

namespace GamesClub
{
    public sealed class ScreenEventBinder
    {
        // ══════════════════════════════
        // Fields
        // ══════════════════════════════

        public event Action<enScreenType, object?>? NavigationRequested;
        public event Action<string>? StopRequested;
        public event Action<string>? LockRequested;
        public event Action<string>? UnlockRequested;
        public event Action<string, string>? MessageRequested;
        public event Action<string>? MemberRequested;


        // ══════════════════════════════
        // Wire Events — ربط الأحداث
        // ══════════════════════════════

        public void Bind(UserControl screen)
        {
            foreach (Control control in screen.Controls)
            {
                ProcessControl(control);
            }
        }
        private void ProcessControl(Control control)
        {
            switch (control)
            {
                // لوحة التحكم — زر سريع للألعاب
                case ucControlPanel cp:                
                    cp.OnGameTypeClicked += gameType => {NavigationRequested?.Invoke(enScreenType.Games, gameType);};
                    cp.OnRoomClicked += roomId => {NavigationRequested?.Invoke(enScreenType.RoomDetail,roomId);};
                    break;

                // غرف اللعب — الضغط على غرفة يفتح تفاصيلها
                case ucPlayRooms rooms:                    
                    rooms.OnRoomSelected += roomId =>{NavigationRequested?.Invoke(enScreenType.RoomDetail,roomId);};
                    break;

                // غرفة اللعب — أوامر للجهاز عبر الشبكة
                case ucPlayRoom room:                   
                    room.OnStopRoom += id => {StopRequested?.Invoke(id);};
                    room.OnLockRoom += id => {LockRequested?.Invoke(id);};
                    room.OnUnlockRoom += id => {UnlockRequested?.Invoke(id);};
                    room.OnSendMessage += (id, msg) => {MessageRequested?.Invoke(id, msg);};
                    break;

                // الأعضاء — بحث وإضافة
                case ucMembers members:
                    members.OnMemberSelected += memberId =>{ MemberRequested?.Invoke(memberId);};

                    break;

                // التقارير — تصدير
                case ucReports _:       //reports
                    //reports.OnExportRequested += () => ExportReport();
                    break;

                // الإعدادات — حفظ
                case ucSettings _:      //settings
                    //settings.OnSettingsSaved += () => SetupUI();
                    break;
            }


            foreach (Control child in control.Controls)
            {
                ProcessControl(child);
            }
        }

    }
}
