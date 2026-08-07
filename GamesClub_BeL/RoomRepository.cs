using System;
using System.Collections.Concurrent;
using System.Timers;

namespace GamesClub_BeL
{
    public sealed class RoomRepository : IDisposable
    {
        // ★ التغيير الجوهري 1: ConcurrentDictionary بدلاً من Dictionary العادي
        private readonly ConcurrentDictionary<string, RoomState> _rooms = new();

        // ★ التغيير الجوهري 2: مؤقت دقيق لحساب الوقت من جانب الخادم
        private readonly System.Timers.Timer _timer;

        private bool _disposed = false;

        public event EventHandler<RoomState>? RoomChanged;

        public IReadOnlyDictionary<string, RoomState> Rooms => _rooms;

        public RoomRepository()
        {
            // كل 1000 ملي ثانية (ثانية واحدة) يتم التحديث
            _timer = new System.Timers.Timer(1000);
            _timer.Elapsed += OnTimerElapsed;
            _timer.AutoReset = true;
            _timer.Start();
        }
        // ★ دالة حساب الوقت التي كنت ستكتبها في StationManager، تم نقلها هنا
        private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            // لا تقم بتكرار (foreach) على الـ ConcurrentDictionary مباشرة أثناء التحديث.
            // استخدم _rooms.ToArray() أو _rooms.Values لنسخ قائمة آمنة.
            foreach (var room in _rooms.Values)
            {
                // فقط الغرف النشطة والمتصلة هي التي تستهلك وقتاً
                if (room.IsRunning && room.IsOnline)
                {
                    // ★ استخدام Interlocked.Increment آمن للخيوط لمنع تضارب القراءة/الكتابة
                    Interlocked.Increment(ref room.Seconds);

                    // إعلام الـ UI (Form) بأن العداد تغير ليتم تحديث الشاشة
                    // ملاحظة: هذا الحدث سيتم استدعاؤه من خيط الـ Timer (غير خيط UI).
                    // لذلك، في جهة الاستقبال (StationManager)، يجب استخدام Control.Invoke.
                    RoomChanged?.Invoke(this, room);
                }
            }
        }

        public RoomState GetOrCreate(string stationId)
        {
            // ConcurrentDictionary.GetOrAdd تقوم بهذه العملية ذرياً (Atomic) بدون تعارضات
            return _rooms.GetOrAdd(stationId, new RoomState { StationId = stationId });
        }
        public bool TryGet(string stationId, out RoomState room)
        {
            return _rooms.TryGetValue(stationId, out room!);
        }
        // دالة مساعدة لإعلام الـ UI عند تغيير بيانات المحطة (مثل تغيير السعر أو اسم اللاعب)
        public void NotifyChanged(RoomState room)
        {
            RoomChanged?.Invoke(this, room);
        }
        // ★ التغيير الجوهري 3: إيقاف المؤقت عند إغلاق التطبيق لتجنب منع الخروج
        public void Dispose()
        {
            if (_disposed) return;

            _timer?.Stop();
            _timer?.Dispose();
            _rooms.Clear();
            _disposed = true;
        }
    }
}
