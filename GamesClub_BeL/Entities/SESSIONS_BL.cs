using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using GamesClubShared.Session;
using System;
using System.Data;

namespace GamesClub_BeL.Entities
{
    public class SESSIONS_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        public int Id { get; set; }
        public int GameTableId { get; set; }
        public int? PlayerId { get; set; }
        public string PlayerName { get; set; }
        public DateTime SessionStartTime { get; set; }
        public DateTime? SessionEndTime { get; set; }
        public int DurationSeconds { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalFees { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string PaymentStatus { get; set; } = "Pending";
        public string? PaymentMethod { get; set; }
        public string? Notes { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime? CanceledAt { get; set; }
        public int? CanceledByUserId { get; set; }
        public int? UpdatedBy { get; set; }
        public string? CancellationReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        private readonly ISessionRepository _repository;

        public SESSIONS_BL(ISessionRepository repository)
        { 
            _repository = repository; 
            ResetToDefault(); 
            Mode = enMode.AddNew; 
        }

        private SESSIONS_BL(ISessionRepository repository, SessionModel session) : this(repository)
        { 
            this.Id = session.Id; 
            this.GameTableId = session.GameTableId; 
            this.PlayerId = session.PlayerId; 
            this.PlayerName = session.PlayerName; 
            this.SessionStartTime = session.SessionStartTime; 
            this.SessionEndTime = session.SessionEndTime; 
            this.DurationSeconds = session.DurationSeconds; 
            this.HourlyRate = session.HourlyRate; 
            this.TotalFees = session.TotalFees; 
            this.DiscountAmount = session.DiscountAmount; 
            this.NetAmount = session.NetAmount; 
            this.PaymentStatus = session.PaymentStatus; 
            this.PaymentMethod = session.PaymentMethod; 
            this.Notes = session.Notes; 
            this.IsCancelled = session.IsCancelled; 
            this.CanceledAt = session.CanceledAt; 
            this.CanceledByUserId = session.CanceledByUserId; 
            this.CancellationReason = session.CancellationReason; 
            this.CreatedAt = session.CreatedAt; 
            this.UpdatedAt = session.UpdatedAt; 
            Mode = enMode.Update; 
        }

        public SESSIONS_BL? Find(int id)
        { 
            var s = _repository.GetSessionById(id); 
            return s == null ? null : new SESSIONS_BL(_repository, s); 
        }

        private bool _AddNew() 
        { 
            var model = BuildModel(); 
            int newId = _repository.StartSession(model); 
            if (newId > 0) 
            { 
                Id = newId; 
                Mode = enMode.Update; 
                return true; 
            } 
            return false; 
        }

        private bool _Update() 
        { 
            var model = BuildModel(this.Id); 
            return _repository.UpdateSession(model); 
        }

        public bool Save() 
        { 
            switch (Mode) 
            { 
                case enMode.AddNew: 
                    return _AddNew(); 
                case enMode.Update: 
                    return _Update(); 
                default: 
                    return false; 
            } 
        }


        // دوال خاصة بالجلسات
        public bool EndSession(int sessionId, decimal discountAmount, string paymentMethod, decimal amountPaid) => _repository.EndSession(sessionId, discountAmount, paymentMethod, amountPaid);

        public bool CancelSession(int sessionId, int canceledByUserId, string reason) => _repository.CancelSession(sessionId, canceledByUserId, reason);

        public DataTable GetActiveSessions() => _repository.GetActiveSessions();
        public DataTable GetSessionsByDateRange(DateTime from, DateTime to) => _repository.GetSessionsByDateRange(from, to);
        public DataTable GetSessionsByTable(int tableId) => _repository.GetSessionsByTable(tableId);
        public DataTable GetSessionsByPlayer(int playerId) => _repository.GetSessionsByPlayer(playerId);

        /// <summary>
        /// حفظ جلسة منتهية باستخدام SessionCompletedEventArgs
        /// </summary>
        public bool SaveSession(SessionCompletedEventArgs session) => _repository.SaveSession(session);


        public int GetSessionsCount() => _repository.GetSessionsCount();

        public bool DeleteSession(int id) => _repository.DeleteSession(id);

        public bool DeleteAllSessions() => _repository.DeleteAllSessions();

        /// <summary>
        /// حفظ جلسة منتهية (غير متزامن)
        /// </summary>
        public async Task<bool> SaveSessionAsync(SessionCompletedEventArgs session, CancellationToken ct = default) => await _repository.SaveSessionAsync(session, ct);

        /// <summary>
        /// جلب آخر N جلسة
        /// </summary>
        public DataTable GetRecentSessions(int count = 100) => _repository.GetRecentSessions(count);

        /// <summary>
        /// جلب آخر N جلسة (غير متزامن)
        /// </summary>
        public async Task<DataTable> GetRecentSessionsAsync(int count = 100, CancellationToken ct = default) => await _repository.GetRecentSessionsAsync(count, ct);

        /// <summary>
        /// جلب الجلسات حسب نوع اللعبة
        /// </summary>
        public DataTable GetSessionsByGameType(string gameType) => _repository.GetSessionsByGameType(gameType);

        /// <summary>
        /// جلب الجلسات حسب نوع اللعبة (غير متزامن)
        /// </summary>
        public async Task<DataTable> GetSessionsByGameTypeAsync(string gameType, CancellationToken ct = default) => await _repository.GetSessionsByGameTypeAsync(gameType, ct);

        public async Task<int> GetSessionsCountAsync() => await Task.Run(() => _repository.GetSessionsCount());

        // ─── دوال مساعدة للخصومات والمبالغ ───

        /// <summary>
        /// جلب المبلغ الإجمالي للجلسة (NetAmount)
        /// </summary>
        public decimal GetSessionTotalAmount(int sessionId)
        {
            // نفترض أن لدينا دالة GetSessionById في SESSIONS_BL
            var session = Find(sessionId);
            return session?.NetAmount ?? 0;
        }

        /// <summary>
        /// تطبيق خصم على جلسة وتحديث المبلغ الصافي
        /// </summary>
        public bool ApplyDiscountToSession(int sessionId, decimal discountAmount, string reason, int userId)
        {
            var session = Find(sessionId);
            if (session == null) return false;

            // تحديث الخصم وإعادة حساب المبلغ الصافي
            session.DiscountAmount = discountAmount;
            session.NetAmount = session.TotalFees - discountAmount;
            session.UpdatedAt = DateTime.Now;
            session.UpdatedBy = userId;
            session.Notes = (session.Notes ?? "") + $" | Discount: {discountAmount:F2} ({reason})";

            // حفظ التغييرات
            return session.Save();
        }

        public bool UpdatePaymentStatus(int sessionId, string status, string paymentMethod)
        {
            var session = Find(sessionId);
            if (session == null) return false;
            session.PaymentStatus = status;
            session.PaymentMethod = paymentMethod;
            session.UpdatedAt = DateTime.Now;
            return session.Save();
        }



        private void ResetToDefault() 
        { 
            Id = -1; 
            GameTableId = 0; 
            PlayerId = null; 
            PlayerName = string.Empty; 
            SessionStartTime = DateTime.Now; 
            SessionEndTime = null; 
            DurationSeconds = 0; 
            HourlyRate = 0; 
            TotalFees = 0; 
            DiscountAmount = 0; 
            NetAmount = 0; 
            PaymentStatus = "Pending"; 
            PaymentMethod = null; 
            Notes = null; 
            IsCancelled = false; 
            CanceledAt = null; 
            CanceledByUserId = null; 
            CancellationReason = null; 
            CreatedAt = DateTime.Now; 
            UpdatedAt = DateTime.Now; 
        }

        private SessionModel BuildModel(int? id = null) => new() 
        { 
            Id = id ?? this.Id, 
            GameTableId = this.GameTableId, 
            PlayerId = this.PlayerId, 
            PlayerName = this.PlayerName, 
            SessionStartTime = this.SessionStartTime, 
            SessionEndTime = this.SessionEndTime, 
            DurationSeconds = this.DurationSeconds, 
            HourlyRate = this.HourlyRate, 
            TotalFees = this.TotalFees, 
            DiscountAmount = this.DiscountAmount, 
            NetAmount = this.NetAmount, 
            PaymentStatus = this.PaymentStatus, 
            PaymentMethod = this.PaymentMethod, 
            Notes = this.Notes, 
            IsCancelled = this.IsCancelled, 
            CanceledAt = this.CanceledAt, 
            CanceledByUserId = this.CanceledByUserId, 
            CancellationReason = this.CancellationReason, 
            CreatedAt = this.CreatedAt, 
            UpdatedAt = this.UpdatedAt 
        };              
    }
}