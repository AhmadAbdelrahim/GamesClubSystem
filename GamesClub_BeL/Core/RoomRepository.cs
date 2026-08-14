using System;
using System.Collections.Concurrent;
using System.Timers;
using GamesClubShared.Logging;
using Timer = System.Timers.Timer;

namespace GamesClub_BeL.Core
{
    public sealed class RoomRepository : IDisposable
    {
        private readonly ConcurrentDictionary<string, RoomState> _rooms = new();
        private readonly Timer _timer;
        private bool _disposed = false;

        public event EventHandler<RoomState>? RoomChanged;

        public IReadOnlyDictionary<string, RoomState> Rooms => _rooms;

        public RoomRepository()
        {
            _timer = new Timer(1000);
            _timer.Elapsed += OnTimerElapsed;
            _timer.AutoReset = true;
            _timer.Start();
        }

        private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            // ★ التكرار على نسخة آمنة من القيم (Snapshot)
            foreach (var room in _rooms.Values)
            {
                try
                {
                    if (room.IsRunning && room.IsOnline && !room.IsPaused)
                    {
                        room.IncrementSeconds();
                        OnRoomChanged(room);
                    }
                }
                catch (Exception ex)
                {
                    // ★ عزل الخطأ: لا يسمح لخطأ في غرفة واحدة بتعطيل التحديثات للغرف الأخرى
                    Logger.Log(ex, $"Error updating room {room.StationId}");
                }
            }
        }

        private void OnRoomChanged(RoomState room)
        {
            try
            {
                // ★ إرسال نسخة (Snapshot) من الحالة لتجنب تعديلها من خارج الـ Repository
                RoomChanged?.Invoke(this, room.Snapshot());
            }
            catch (Exception ex)
            {
                Logger.Log(ex, $"Error in RoomChanged event for station {room.StationId}");
            }
        }

        public RoomState GetOrCreate(string stationId)
        {
            return _rooms.GetOrAdd(stationId, new RoomState { StationId = stationId });
        }

        public bool TryGet(string stationId, out RoomState? room)
        {
            return _rooms.TryGetValue(stationId, out room);
        }

        public void NotifyChanged(RoomState room)
        {
            OnRoomChanged(room);
        }

        // ★ دالة متكاملة لإيقاف الجلسة وإعادة ضبط العداد (لتستخدمها StationManager)
        public RoomState? StopAndResetStation(string stationId)
        {
            if (_rooms.TryGetValue(stationId, out var room))
            {
                // 1. أخذ لقطة قبل التعديل - للاستخدام في الحفظ
                // عمل Snapshot قبل إعادة الضبط لحفظ البيانات في قاعدة البيانات
                var snapshot = room.Snapshot();

                // 2. إيقاف وإعادة تعيين
                room.IsRunning = false;                
                room.ResetSeconds();

                // 3. إعلام الـ UI بالحالة الجديدة (Seconds = 0, IsRunning = false)
                OnRoomChanged(room);

                // 4. إرجاع اللقطة - للحفظ
                return snapshot;
            }
            return null;
        }

        // ★ إعادة ضبط جميع المحطات (للطوارئ)
        public void ResetAll()
        {
            foreach (var room in _rooms.Values)
            {
                room.IsRunning = false;
                room.ResetSeconds();
                OnRoomChanged(room);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _timer.Stop();
            _timer.Elapsed -= OnTimerElapsed; // ★ مهم لمنع تسرب الذاكرة
            _timer.Dispose();
            _rooms.Clear();
            _disposed = true;
        }
    }
}