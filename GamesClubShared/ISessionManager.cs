using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared
{
    public interface ISessionManager
    {
        bool SaveSession(string stationId, int seconds, decimal hourlyRate, string playerName, string gameType);
    }
}
