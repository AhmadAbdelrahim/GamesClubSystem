using GamesClub_BeL.Core;
using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Services;
using GamesClubShared.Navigation;

namespace GamesClub.Services
{
    /// <summary>
    /// يبني UserControl (UI)
    /// </summary>
    public sealed class ScreenFactory : IScreenFactory
    {
        private readonly RoomRepository _roomRepository;
           
        public ScreenFactory(RoomRepository roomRepository)
        {
            _roomRepository = roomRepository ?? throw new ArgumentNullException(nameof(roomRepository));
        }

        public UserControl Build(NavigationRequest request)
        {
            return request.Screen switch
            {
                enScreenType.Dashboard => new ucControlPanel(),
                enScreenType.Games => new ucGames(),
                enScreenType.Rooms => new ucPlayRooms(_roomRepository),

                // ✅ PlayRoom تستقبل اسم الغرفة كـ param              
                enScreenType.RoomDetail when request.Parameter is string roomId && !string.IsNullOrEmpty(roomId) => new ucPlayRoom(roomId, _roomRepository),
                enScreenType.RoomDetail => throw new ArgumentException("RoomID required for RoomDetail"),

                enScreenType.Members => new ucMembers(),
                enScreenType.Reports => new ucReports(),
                enScreenType.Settings => new ucSettings(),
                _ => new ucControlPanel()
            };
        }
    }
}