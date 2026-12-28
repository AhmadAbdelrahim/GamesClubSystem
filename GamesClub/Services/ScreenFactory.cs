using GamesClub.UserControls.Navigation;
using GamesClub_BeL.Core;
using GamesClub_BeL.Entities;
using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Services;
using GamesClubShared.Navigation;
using GamesClubShared.Network;

namespace GamesClub.Services
{
    /// <summary>
    /// يبني UserControl (UI)
    /// </summary>
    public sealed class ScreenFactory : IScreenFactory
    {
        private readonly RoomRepository _roomRepository;
        private readonly NetworkServer _networkServer;
        private readonly Reports_BL _reportsBL;

        public ScreenFactory(RoomRepository roomRepository, NetworkServer networkServer, Reports_BL reportsBL)
        {
            _roomRepository = roomRepository ?? throw new ArgumentNullException(nameof(roomRepository));
            _networkServer = networkServer ?? throw new ArgumentNullException(nameof(networkServer));
            _reportsBL = reportsBL ?? throw new ArgumentNullException(nameof(reportsBL));
        }

        public UserControl Build(NavigationRequest request)
        {
            return request.Screen switch
            {
                enScreenType.Dashboard => new ucControlPanel(_roomRepository, _networkServer, _reportsBL),
                enScreenType.Games => new ucGames(),
                enScreenType.Rooms => new ucPlayRooms(_roomRepository),

                // ✅ PlayRoom تستقبل اسم الغرفة كـ param              
                enScreenType.RoomDetail when request.Parameter is string roomId && !string.IsNullOrEmpty(roomId) => new ucPlayRoom(roomId, _roomRepository),
                enScreenType.RoomDetail => throw new ArgumentException("RoomID required for RoomDetail"),

                enScreenType.Members => new ucMembers(),
                enScreenType.Reports => new ucReports(),
                enScreenType.Settings => new ucSettings(),
                _ => new ucControlPanel(_roomRepository, _networkServer, _reportsBL)
            };
        }
    }
}