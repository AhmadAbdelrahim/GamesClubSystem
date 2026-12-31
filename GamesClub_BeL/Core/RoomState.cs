using System;

namespace GamesClub_BeL.Core
{
    public sealed class RoomState
    {
        // ★ حقل خاص - يعدل فقط عبر الدوال الآمنة
        private int _seconds;

        public string StationId { get; set; } = string.Empty;
        public bool IsOnline { get; set; }
        public bool IsRunning { get; set; }
        public bool IsLocked { get; set; }
        public bool IsPaused { get; set; } // توسع مستقبلي
        public string PlayerName { get; set; } = string.Empty;
        public string GameType { get; set; } = string.Empty;
        public decimal HourlyRate { get; set; }
        public DateTime LastHeartbeat { get; set; }

        // ★ خاصية عامة للقراءة فقط (لا يمكن تعديلها من الخارج)
        public int Seconds => _seconds;

        // ★ دالة آمنة لزيادة العداد (بدلاً من Interlocked.Increment من الخارج)
        public void IncrementSeconds()
        {
            Interlocked.Increment(ref _seconds);
        }

        // ★ دالة لإعادة تعيين العداد بعد حفظ الجلسة
        public void ResetSeconds()
        {
            Interlocked.Exchange(ref _seconds, 0);
        }

        // ★ نسخ البيانات لإرسالها إلى طبقة الـ UI (لتجنب التعديلات غير المقصودة)
        public RoomState Snapshot() => (RoomState)this.MemberwiseClone();

        public void SetSeconds(int value) => Interlocked.Exchange(ref _seconds, Math.Max(0, value));
    }
}