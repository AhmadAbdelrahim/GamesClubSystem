using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClubShared.Configuration
{
    public static class AppSettings
    {
        public static string ClubName { get; set; } = "Pool Club";
        public static string RecoveryCode { get; set; } = "POOL2024";
        public static decimal LastHourlyRate { get; set; } = 100;
        public static string ServerIP { get; set; } = "127.0.0.1";
    }
}
