using GamesClubShared.Enums;
using GamesClub.UserControls.Navigation;

namespace GamesClub.Services
{
    /// <summary>
    /// يربط أحداث الـ UI - مثل الضغط على زر - بإجراءات
    /// </summary>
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

        public event Action<string>? QuickPlayRequested;

        private readonly HashSet<UserControl> _boundScreens = new();

        // ══════════════════════════════
        // Wire Events — ربط الأحداث
        // ══════════════════════════════
        public void Bind(UserControl screen)
        {
            if (screen == null) return;
            // الشاشة اللي اتربطت مرة ما تتربطش تاني، فالضغطة الواحدة تنفذ مرة واحدة
            if (!_boundScreens.Add(screen)) return;
            ProcessControl(screen);
        }
        private void ProcessControl(Control control)
        {
            switch (control)
            {
                // لوحة التحكم — زر سريع للألعاب
                case ucControlPanel cp:
                    cp.OnRoomClicked += roomId => NavigationRequested?.Invoke(enScreenType.RoomDetail, roomId);
                    cp.OnQuickPlayClicked += code => QuickPlayRequested?.Invoke(code);
                    break;

                // غرف اللعب — الضغط على غرفة يفتح تفاصيلها
                case ucPlayRooms rooms:
                   rooms.OnRoomSelected += roomId => NavigationRequested?.Invoke(enScreenType.RoomDetail, roomId);
                    break;

                // غرفة اللعب — أوامر للجهاز عبر الشبكة
                case ucPlayRoom room:
                    room.OnStopRoom += id => StopRequested?.Invoke(id);
                    room.OnLockRoom += id => LockRequested?.Invoke(id);
                    room.OnUnlockRoom += id => UnlockRequested?.Invoke(id);
                    room.OnSendMessage += (id, msg) => MessageRequested?.Invoke(id, msg);
                    break;

                // الأعضاء — بحث وإضافة
                case ucMembers members:
                    members.OnMemberSelected += memberId => MemberRequested?.Invoke(memberId);
                    break;

                // التقارير — تصدير
                case ucReports _:       //reports
                    // reports.OnExportRequested += () => ExportReport(); // سيتم تفعيله لاحقاً
                    break;

                // الإعدادات — حفظ
                case ucSettings _:      //settings
                    // settings.OnSettingsSaved += () => SetupUI(); // سيتم تفعيله لاحقاً
                    break;
            }

            foreach (Control child in control.Controls)
            {
                ProcessControl(child);
            }
        }
    }
}