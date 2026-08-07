using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_BeL
{
    public sealed class RoomState
    {
        // ★ تغيير جوهري: أصبح حقلاً (field) وليس خاصية، للسماح بـ Interlocked.Increment
        public int Seconds;

        public bool IsSessionEnded { get; set; }

        public string StationId { get; set; } = "";

        public bool IsOnline { get; set; }

        public bool IsRunning { get; set; }

        public bool IsLocked { get; set; }

        public string PlayerName { get; set; } = "";

        public string GameType { get; set; } = "";

        public decimal HourlyRate { get; set; }

        public DateTime LastHeartbeat { get; set; }


    }
}
