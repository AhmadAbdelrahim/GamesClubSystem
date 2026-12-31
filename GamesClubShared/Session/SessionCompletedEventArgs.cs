using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared.Session
{
    // ════════════════════════════════════════════════════════
    // GamesClub.Shared → SessionCompletedEventArgs.cs
    //
    // هذا الكلاس هو "الفاتورة" التي تُرسَل عند نهاية كل جلسة
    // يُستخدم في:
    //   ✅ GamesClub (المسؤول)    ← لحفظه في الداتابيز
    //   ✅ GamesClubClient (العميل) ← لإرساله عبر الشبكة
    // لهذا السبب هو في Shared وليس في أي مشروع منفرد
    // ════════════════════════════════════════════════════════

    /// <summary>
    /// يحمل كل بيانات الجلسة عند انتهائها
    /// يُنشأ مرة واحدة — للقراءة فقط (get بلا set)
    /// </summary>
    public sealed class SessionCompletedEventArgs : EventArgs
    {
        // ══════════════════════════════════════
        // بيانات الوقت
        // ══════════════════════════════════════
        /// <summary>
        /// يتم تجميع مصدر واحد للوقت من الداتابيز أو من النظام
        /// </summary>
        public TimeSpan Duration { get; }
        /// <summary>
        /// الوقت بصيغة نصية مثل "01:30:00"
        /// يُستخدم للعرض والطباعة
        /// </summary>
        public string TimeText { get; }
        /// <summary>
        /// الوقت بالثواني مثل 5400
        /// يُستخدم للحساب الدقيق في الداتابيز
        /// </summary>
        public int TimeInSecond { get; }
        // ══════════════════════════════════════
        // بيانات المال
        // ══════════════════════════════════════
        /// <summary>
        /// السعر في الساعة مثل 100.00 EGP
        /// </summary>
        public decimal RatePerHour { get; }
        /// <summary>
        /// الإجمالي المحسوب بدقة رقمين عشريين
        /// مثال: 150 ثانية × 100 EGP/hr = 4.17 EGP
        /// </summary>
        public decimal TotalFees { get; }
        // ══════════════════════════════════════
        // بيانات اللاعب والجهاز
        // ══════════════════════════════════════
        /// <summary>
        /// اسم اللاعب مثل "Ahmad"
        /// </summary>
        public string TablePlayer { get; }
        /// <summary>
        /// اسم الجهاز مثل "Table1" أو "PS2"
        /// </summary>
        public string TableTitle { get; }
        /// <summary>
        /// نوع اللعبة: "Pool" | "PlayStation" | "TableTennis"
        /// يُستخدم في التقارير وفلترة الداتابيز
        /// </summary>
        public string GameType { get; }
        /// <summary>
        /// تاريخ ووقت بدء الجلسة الفعلي
        /// يُحفظ في الداتابيز — لا يُستخدم DateTime.Now هنا
        /// </summary>
        public DateTime SessionDate { get; }
        /// <summary>
        /// معرف الرسالة الخارجي من المحطة
        /// لمنع حفظ الجلسة مرتين عند إعادة الإرسال
        /// </summary>
        public string? ExternalId { get; init; }
        // ══════════════════════════════════════
        // Constructor — يُنشأ من داخل كل كنترول
        // ══════════════════════════════════════
        public SessionCompletedEventArgs(
            string tableTitle,
            string tablePlayer,
            string gameType,
            int timeInSecond,
            string timeText,
            decimal ratePerHour,
            decimal totalFees,
            DateTime sessionDate)
        {
            ArgumentNullException.ThrowIfNull(tableTitle);
            ArgumentNullException.ThrowIfNull(tablePlayer);
            ArgumentNullException.ThrowIfNull(gameType);
            ArgumentNullException.ThrowIfNull(timeText);
            
            if (timeInSecond < 0)
                throw new ArgumentOutOfRangeException(nameof(timeInSecond));

            if (ratePerHour < 0)
                throw new ArgumentOutOfRangeException(nameof(ratePerHour));

            if (totalFees < 0)
                throw new ArgumentOutOfRangeException(nameof(totalFees));
            TableTitle = tableTitle;
            TablePlayer = tablePlayer;
            GameType = gameType;
            TimeInSecond = timeInSecond;
            TimeText = timeText;
            RatePerHour = ratePerHour;
            TotalFees = totalFees;
            SessionDate = sessionDate;
        }

        // ══════════════════════════════════════
        // دالة مساعدة للـ Debug والـ Log
        // ══════════════════════════════════════

        /// <summary>
        /// ملخص الجلسة كنص لأغراض الـ Debug
        /// مثال الإخراج: [Pool] Table1 | Ahmad | 01:30:00 | 150.00 EGP
        /// </summary>
        //public override string ToString() => $"[{GameType}] {TableTitle} | {TablePlayer} | {TimeText} | {TotalFees:F2} EGP";

        public bool HasPlayer => !string.IsNullOrWhiteSpace(TablePlayer);

        public override string ToString() => $"""                                                
                                                Game    : {GameType}
                                                Table   : {TableTitle}
                                                Player  : {TablePlayer}
                                                Time    : {TimeText}
                                                Fees    : {TotalFees:F2} EGP
                                                Date    : {SessionDate:dd/MM/yyyy HH:mm:ss}
                                                """;
    }
}