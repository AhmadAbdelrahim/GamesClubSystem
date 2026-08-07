
using GamesClubShared;
using GamesClub_BeL;

namespace GamesClub
{
    public sealed class ScreenFactory : IScreenFactory
    {
        private readonly RoomRepository _roomRepository;
           
        public ScreenFactory(RoomRepository roomRepository)
        {            
            _roomRepository = roomRepository;
        }

        public UserControl Build(NavigationRequest request)
        {
            return request.Screen switch
            {
                enScreenType.Dashboard => new ucControlPanel(),
                enScreenType.Games => new ucGames(),
                enScreenType.Rooms => new ucPlayRooms(_roomRepository),

                // ✅ PlayRoom تستقبل اسم الغرفة كـ param
                enScreenType.RoomDetail => request.Parameter is string roomId ? new ucPlayRoom(roomId) : throw new ArgumentException("RoomID required"),

                enScreenType.Members => new ucMembers(),
                enScreenType.Reports => new ucReports(),
                enScreenType.Settings => new ucSettings(),
                _ => new ucControlPanel()
            };
        }
    }
}