namespace GamesClubShared.Utilities
{
    /// <summary>المكان الوحيد لحساب سعر الجلسة.</summary>
    public static class FeeCalculator
    {
        public static decimal Calculate(int seconds, decimal hourlyRate)
        {
            if (seconds <= 0 || hourlyRate <= 0) return 0;

            return Math.Round(seconds * hourlyRate / 3600m, 2, MidpointRounding.AwayFromZero);
        }
    }
}