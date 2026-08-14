using System.Data;
using Timer = System.Timers.Timer;
using System.Threading;
using System.Threading.Tasks;
using GamesClubShared.Models;
using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Logging;

namespace GamesClub_BeL.Entities
{
    public class WaitingQueue_BL : IDisposable
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        // خصائص
        public int QueueId { get; set; }
        public string PlayerName { get; set; }
        public int? PlayerId { get; set; }
        public int GameTypeId { get; set; }
        public string? TablePref { get; set; }
        public int Position { get; set; }
        public string Status { get; set; } = "Waiting";
        public int? EstimatedWaitTime { get; set; }
        public bool NotificationSent { get; set; }
        public DateTime AddedAt { get; set; }
        public DateTime? CalledAt { get; set; }
        public DateTime? ServedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? CancelledReason { get; set; }

        private readonly IWaitingQueueRepository _repository;

        private readonly Reports_BL _reportsBL; // ★ حقن Reports_BL

        // ★ Cache Values
        private int _cachedAvgDuration = 1800; // 30 دقيقة افتراضياً
        private int _cachedAvailableTables = 1;
        private readonly Timer _cacheTimer;
        private bool _disposed = false;

        public WaitingQueue_BL(IWaitingQueueRepository repository, Reports_BL reportsBL)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _reportsBL = reportsBL ?? throw new ArgumentNullException(nameof(reportsBL));

            // ★ تهيئة الـ Cache وتحديثه فوراً
            RefreshCache();

            // ★ تحديث Cache كل 5 دقائق (300000 ملي ثانية)
            _cacheTimer = new Timer(300000);
            _cacheTimer.Elapsed += (s, e) => RefreshCache();
            _cacheTimer.AutoReset = true;
            _cacheTimer.Start();

            ResetToDefault();
            Mode = enMode.AddNew;
        }

        // ─── Constructor الخاص (للتحديث - يُستخدم بواسطة Find) ───
        private WaitingQueue_BL(IWaitingQueueRepository repository, Reports_BL reportsBL, WaitingQueueModel item) : this(repository, reportsBL)
        {
            this.QueueId = item.QueueId;
            this.PlayerName = item.PlayerName;
            this.PlayerId = item.PlayerId;
            this.GameTypeId = item.GameTypeId;
            this.TablePref = item.TablePref;
            this.Position = item.Position;
            this.Status = item.Status;
            this.EstimatedWaitTime = item.EstimatedWaitTime;
            this.NotificationSent = item.NotificationSent;
            this.AddedAt = item.AddedAt;
            this.CalledAt = item.CalledAt;
            this.ServedAt = item.ServedAt;
            this.CancelledAt = item.CancelledAt;
            this.CancelledReason = item.CancelledReason;
            Mode = enMode.Update;
        }

        // ─── Find ───
        public WaitingQueue_BL? Find(int queueId)
        {
            var item = _repository.GetQueueItemById(queueId);
            return item == null ? null : new WaitingQueue_BL(_repository, _reportsBL, item);
        }

        // ─── CRUD ───
        private bool _AddNew()
        {
            var model = BuildModel();
            int newId = _repository.AddToQueue(model.PlayerName, model.TablePref ?? "Any", model.PlayerId, model.GameTypeId);
            if (newId > 0)
            {
                QueueId = newId;
                Mode = enMode.Update;
                return true;
            }
            return false;
        }

        private bool _Update()
        {
            var model = BuildModel(this.QueueId);
            return _repository.UpdateQueueItem(model);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew: return _AddNew();
                case enMode.Update: return _Update();
                default: return false;
            }
        }

        public void InitWaitingQueueDatabase() => _repository.InitWaitingQueueDatabase();

        // ─── دوال الاستعلام ───
        public DataTable GetWaitingQueue() => _repository.GetWaitingQueue();
        public DataTable GetAllQueueItems() => _repository.GetAllQueueItems();
        public int GetCurrentQueuePosition(string playerName) => _repository.GetCurrentQueuePosition(playerName);
        public bool IsPlayerInQueue(string playerName) => _repository.IsPlayerInQueue(playerName);
        public int GetQueueCount() => _repository.GetQueueCount();
        public List<WaitingQueueModel> GetAllQueueItemsAsModels() => _repository.GetAllQueueItemsAsModels();
       

        // ─── دوال التحديث السريع ───
        public bool RemoveFromQueue(int queueId) => _repository.RemoveFromQueue(queueId);
        public bool UpdateQueueStatus(int queueId, string newStatus) => _repository.UpdateQueueStatus(queueId, newStatus);
        public bool UpdateQueuePosition(int queueId, int newPosition) => _repository.UpdateQueuePosition(queueId, newPosition);
        public bool UpdateQueueStatusWithReason(int queueId, string newStatus, string reason) => _repository.UpdateQueueStatusWithReason(queueId, newStatus, reason);
        public int AddToQueue(string playerName, string tablePref = "Any", int? playerId = null, int gameTypeId = 1) => _repository.AddToQueue(playerName, tablePref, playerId, gameTypeId);


        // ─── دوال Async ───
        public async Task<DataTable> GetWaitingQueueAsync(CancellationToken ct = default) => await _repository.GetWaitingQueueAsync(ct);
        public async Task<DataTable> GetAllQueueItemsAsync(CancellationToken ct = default) => await _repository.GetAllQueueItemsAsync(ct);
        public async Task<int> GetCurrentQueuePositionAsync(string playerName, CancellationToken ct = default) => await _repository.GetCurrentQueuePositionAsync(playerName, ct);
        public async Task<bool> IsPlayerInQueueAsync(string playerName, CancellationToken ct = default) => await _repository.IsPlayerInQueueAsync(playerName, ct);
        public async Task<bool> RemoveFromQueueAsync(int queueId, CancellationToken ct = default) => await _repository.RemoveFromQueueAsync(queueId, ct);
        public async Task<bool> UpdateQueueStatusAsync(int queueId, string newStatus, CancellationToken ct = default) => await _repository.UpdateQueueStatusAsync(queueId, newStatus, ct);
        public async Task<bool> UpdateQueuePositionAsync(int queueId, int newPosition, CancellationToken ct = default) => await _repository.UpdateQueuePositionAsync(queueId, newPosition, ct);
        public async Task<int> GetQueueCountAsync(CancellationToken ct = default) => await _repository.GetQueueCountAsync(ct);

        // ★ دالة تحديث الـ Cache (آمنة للخيوط)
        private void RefreshCache()
        {
            try
            {
                // جلب متوسط المدة من Reports_BL
                int avgDuration = _reportsBL.GetAverageSessionDuration();
                if (avgDuration > 0) _cachedAvgDuration = avgDuration;

                // جلب عدد الطاولات المتاحة
                int availableTables = _reportsBL.GetAvailableTablesCount();
                if (availableTables > 0) _cachedAvailableTables = availableTables;

                Logger.Log($"✅ Cache updated: AvgDuration={_cachedAvgDuration}s, AvailableTables={_cachedAvailableTables}");
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ RefreshCache failed: {ex.Message}");
                // في حال الخطأ، نحتفظ بالقيم القديمة
            }
        }

        // دالة تستخدم متوسط المدة الحقيقي   
        public int CalculateEstimatedWaitTime(int position)
        {
            if (position <= 0) return 0;

            // 1. إذا لم توجد طاولات متاحة، الوقت غير محدد (نرجع قيمة كبيرة جداً)
            if (_cachedAvailableTables <= 0)
                return int.MaxValue;

            // 2. حساب الوقت المتوقع = (المركز / عدد الطاولات المتاحة) × متوسط المدة
            double estimatedSeconds = (double)position / _cachedAvailableTables * _cachedAvgDuration;

            // 3. تحويل الثواني إلى دقائق (للعرض) مع التقريب لأعلى
            return (int)Math.Ceiling(estimatedSeconds / 60.0);
        }

        private void ResetToDefault()
        {
            QueueId = -1;
            PlayerName = string.Empty;
            PlayerId = null;
            GameTypeId = 1;
            TablePref = "Any";
            Position = 0;
            Status = "Waiting";
            EstimatedWaitTime = null;
            NotificationSent = false;
            AddedAt = DateTime.Now;
            CalledAt = null;
            ServedAt = null;
            CancelledAt = null;
            CancelledReason = null;
        }

        private WaitingQueueModel BuildModel(int? queueId = null) => new()
        {
            QueueId = queueId ?? this.QueueId,
            PlayerName = this.PlayerName,
            PlayerId = this.PlayerId,
            GameTypeId = this.GameTypeId,
            TablePref = this.TablePref,
            Position = this.Position,
            Status = this.Status,
            EstimatedWaitTime = this.EstimatedWaitTime,
            NotificationSent = this.NotificationSent,
            AddedAt = this.AddedAt,
            CalledAt = this.CalledAt,
            ServedAt = this.ServedAt,
            CancelledAt = this.CancelledAt,
            CancelledReason = this.CancelledReason
        };

        // ─── تنفيذ IDisposable لإيقاف المؤقت ───
        public void Dispose()
        {
            if (_disposed) return;
            _cacheTimer?.Stop();
            _cacheTimer?.Dispose();
            _disposed = true;
        }
    }
}