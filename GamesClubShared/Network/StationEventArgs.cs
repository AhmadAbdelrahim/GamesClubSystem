using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared.Network
{
    public sealed class StationEventArgs : EventArgs
    {
        public string StationId { get; }
        public string? IPAddress { get; }
        public DateTime ConnectedTime { get; }

        public StationEventArgs(string stationId, string? ipAddress = null, DateTime? connectedTime = null)
        {
            StationId = stationId;
            IPAddress = ipAddress;
            ConnectedTime = connectedTime ?? DateTime.Now;
        }
    }
}
