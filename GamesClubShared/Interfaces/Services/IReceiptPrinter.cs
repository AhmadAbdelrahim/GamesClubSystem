using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Services
{
    public interface IReceiptPrinter
    {
        void PrintReceipt(string stationId, int seconds, decimal hourlyRate,
                          decimal totalFees, string playerName, string gameType,
                          DateTime sessionEndTime);
    }
}
