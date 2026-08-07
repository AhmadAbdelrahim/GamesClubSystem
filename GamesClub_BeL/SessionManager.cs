using System.Data;
using System.Globalization;
using System.Runtime.Versioning;
using GamesClubShared;
using Timer = System.Windows.Forms.Timer;

namespace GamesClub_BeL
{
    //OLD
    /// <summary>
    /// مسؤول عن معالجة الجلسات القادمة من أجهزة العميل.
    /// - تحويل بيانات الشبكة إلى SessionCompletedEventArgs
    /// - حفظ الجلسة في قاعدة البيانات
    /// - إخطار جزء الطباعة بعد نجاح الحفظ
    /// </summary>

    //NEW
    /// <summary>
    /// مسؤول عن حفظ الجلسات المنتهية في قاعدة البيانات، وحساب الفواتير، والطباعة.
    /// </summary>
    public sealed class SessionManager : ISessionManager
    {
        // ══════════════════════════════
        // Fields
        // ══════════════════════════════

        private readonly DatabaseHelper _db;
        private readonly IReceiptPrinter _printer; // ★ يعتمد على الواجهة وليس التنفيذ

        //private readonly clsReceiptManager _receipt;
      
        public SessionManager(DatabaseHelper database, IReceiptPrinter printer)
        {
            _db = database ?? throw new ArgumentNullException(nameof(database));
            _printer = printer ?? throw new ArgumentNullException(nameof(printer));
        }

        /// <summary>
        /// حفظ جلسة منتهية باستخدام بيانات من الـ Repository (الخادم)
        /// </summary>
        public bool SaveSession(string stationId, int seconds, decimal hourlyRate, string playerName, string gameType)
        {
            try
            {
                // ★ 1. حساب المبلغ من جانب الخادم (آمن) بدلاً من الاعتماد على العميل
                decimal totalFees = Math.Round((decimal)seconds / 3600 * hourlyRate, 2);

                // ★ 2. وقت انتهاء الجلسة هو الآن (وليس وقت العميل)
                DateTime sessionEndTime = DateTime.Now;

                // ★ 3. بناء الكائن الخاص بالجلسة
                var session = new SessionCompletedEventArgs(
                    timeText: TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss"),
                    timeInSecond: seconds,
                    ratePerHour: hourlyRate,
                    totalFees: totalFees,
                    tablePlayer: playerName,
                    tableTitle: stationId,
                    gameType: gameType,
                    sessionDate: sessionEndTime
                );

                // ★ 4. الحفظ في قاعدة البيانات
                bool saved = _db.SaveSession(session);
                if (!saved)
                {
                    Logger.Log($"فشل حفظ جلسة المحطة {stationId}", enLogLevel.Warning);
                    return false;
                }

                // ★ 5. طباعة الإيصال عبر الواجهة (بدون معرفة التفاصيل)
                _printer.PrintReceipt(stationId, seconds, hourlyRate, totalFees, playerName, gameType, sessionEndTime);

                Logger.Log($"✅ تم حفظ جلسة المحطة {stationId} بنجاح. المبلغ: {totalFees} جنيه.", enLogLevel.Info);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Log(ex, $"خطأ غير متوقع أثناء حفظ جلسة المحطة {stationId}");
                return false;
            }
        }

        // ★ واجهة قديمة للتوافق (يمكن حذفها لاحقاً)
        [Obsolete("استخدم SaveSession مع المعاملات المباشرة بدلاً من NetworkMessage")]
        public bool Save(NetworkMessage msg)
        {
            decimal.TryParse(msg.Data, out decimal fees); // تجاهل المبلغ المرسل من العميل
            return SaveSession(
                msg.StationId,
                msg.Seconds,
                msg.HourlyRate,
                msg.PlayerName,
                msg.GameType
            );
        }        
    }
}