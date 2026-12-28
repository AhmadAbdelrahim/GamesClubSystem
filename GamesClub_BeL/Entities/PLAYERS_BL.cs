using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System.Data;

namespace GamesClub_BeL.Entities
{
    public class PLAYERS_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        // ══════════════════════════════════════
        // خصائص اللاعب (أداء عالي - خصائص عادية)
        // ══════════════════════════════════════
        public int PlayerId { get; set; }
        public string PlayerName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public int TotalSessions { get; set; }
        public decimal TotalSpent { get; set; }
        public bool IsRegular { get; set; }
        public double DiscountPercentage { get; set; }
        public int? PreferredGameTypeId { get; set; }
        public int? PreferredTableId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastSessionDate { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? Notes { get; set; }
        public byte[]? ProfileImage { get; set; } // ⭐ تخزين صورة العضو كبايتات

        // التبعية المحقونة (تعرف الواجهة فقط)
        private readonly IPlayerRepository _repository;

        // ══════════════════════════════════════
        // Constructor الأساسي (إضافة جديد)
        // ══════════════════════════════════════
        public PLAYERS_BL(IPlayerRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ResetToDefault();
            Mode = enMode.AddNew;
        }

        // Constructor الخاص (للتحديث - يُستخدم بواسطة Find)
        private PLAYERS_BL(IPlayerRepository repository, PlayerModel player) : this(repository)
        {
            this.PlayerId = player.PlayerId;
            this.PlayerName = player.PlayerName;
            this.PhoneNumber = player.PhoneNumber;
            this.Email = player.Email;
            this.TotalSessions = player.TotalSessions;
            this.TotalSpent = player.TotalSpent;
            this.IsRegular = player.IsRegular;
            this.DiscountPercentage = player.DiscountPercentage;
            this.PreferredGameTypeId = player.PreferredGameTypeId;
            this.PreferredTableId = player.PreferredTableId;
            this.IsActive = player.IsActive;
            this.CreatedAt = player.CreatedAt;
            this.LastSessionDate = player.LastSessionDate;
            this.UpdatedAt = player.UpdatedAt;
            this.Notes = player.Notes;
            this.ProfileImage = player.ProfileImage; // ★ تحميل الصورة من قاعدة البيانات
            Mode = enMode.Update;
        }

        // ══════════════════════════════════════
        // دوال البحث (Find)
        // ══════════════════════════════════════
        public PLAYERS_BL? Find(int playerId)
        {
            var player = _repository.GetPlayerById(playerId);
            return player == null ? null : new PLAYERS_BL(_repository, player);
        }

        public PLAYERS_BL? Find(string playerName)
        {
            var player = _repository.GetPlayerByName(playerName);
            return player == null ? null : new PLAYERS_BL(_repository, player);
        }

        // ══════════════════════════════════════
        // دوال CRUD (محسّنة للأداء - استعلام واحد)
        // ══════════════════════════════════════
        private bool _AddNewPlayer()
        {
            // بناء كائن PlayerModel من الخصائص الحالية (مرة واحدة)
            var player = BuildPlayerModel();

            // تنفيذ INSERT والحصول على الـ ID مباشرةً (استعلام واحد)
            int newId = _repository.AddPlayer(player);

            if (newId > 0)
            {
                PlayerId = newId;          // تحديث المعرف محلياً
                Mode = enMode.Update;      // ★ تغيير الوضع بعد النجاح (مسؤولية الدالة)
                return true;
            }
            return false;
        }

        private bool _UpdatePlayer()
        {
            // ★ الأفضل: تمرير PlayerId أثناء بناء الكائن (سطر واحد، أوضح وأسرع)
            var player = BuildPlayerModel(this.PlayerId);
            return _repository.UpdatePlayer(player);
        }

        // ══════════════════════════════════════
        // دالة Save (بسيطة ومنطقية)
        // ══════════════════════════════════════
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    return _AddNewPlayer(); // الدالة تُحدّث Mode داخلياً عند النجاح

                case enMode.Update:
                    return _UpdatePlayer();

                default:
                    return false;
            }
        }

        // ══════════════════════════════════════
        // دوال الاستعلام العامة (تعتمد على _repository)
        // ══════════════════════════════════════
        public DataTable GetAllPlayers() => _repository.GetAllPlayers();

        /// <summary>
        /// تعطيل اللاعب (Soft Delete) - يجعله غير نشط بدلاً من حذفه
        /// </summary>
        public bool DeactivatePlayer(int playerId) => _repository.DeactivatePlayer(playerId);

        /// <summary>
        /// حذف اللاعب نهائياً (Hard Delete) - استخدم بحذر
        /// </summary>
        public bool DeletePlayer(int playerId) => _repository.DeletePlayer(playerId);

        /// <summary>
        /// تحديث تاريخ آخر جلسة وزيادة عدد الجلسات
        /// </summary>
        public bool UpdatePlayerLastSession(int playerId, DateTime lastSessionDate)
            => _repository.UpdatePlayerLastSession(playerId, lastSessionDate);

        // ══════════════════════════════════════
        // دوال للتقارير والإحصائيات - تمرير مباشر إلى الـ Repository
        // ══════════════════════════════════════

        /// <summary>
        /// جلب أفضل N لاعب حسب إجمالي الإنفاق (TotalSpent)
        /// </summary>
        public DataTable GetTopPlayers(int count) => _repository.GetTopPlayers(count);

        /// <summary>
        /// جلب اللاعبين الدائمين (IsRegular = true)
        /// </summary>
        public DataTable GetRegularPlayers() => _repository.GetRegularPlayers();

        /// <summary>
        /// جلب اللاعبين حسب نوع اللعبة المفضل
        /// </summary>
        public DataTable GetPlayersByGameType(int gameTypeId) => _repository.GetPlayersByGameType(gameTypeId);

        /// <summary>
        /// تحديث إحصائيات اللاعب (TotalSessions و TotalSpent) بناءً على جلساته في جدول Sessions
        /// </summary>
        public bool UpdatePlayerStatistics(int playerId) => _repository.UpdatePlayerStatistics(playerId);

        // ══════════════════════════════════════
        // دوال مساعدة خاصة (Private Helpers)
        // ══════════════════════════════════════
        private void ResetToDefault()
        {
            PlayerId = -1;
            PlayerName = string.Empty;
            PhoneNumber = null;
            Email = null;
            TotalSessions = 0;
            TotalSpent = 0;
            IsRegular = false;
            DiscountPercentage = 0;
            PreferredGameTypeId = null;
            PreferredTableId = null;
            IsActive = true;
            CreatedAt = DateTime.Now;
            LastSessionDate = null;
            UpdatedAt = DateTime.Now;
            Notes = null;
            ProfileImage = null;
        }

        // ★ بناء كائن PlayerModel (مرة واحدة عند الحفظ فقط)
        // التحميل الزائد (Overload) لتقبل PlayerId اختيارياً
        private PlayerModel BuildPlayerModel(int? playerId = null)
        {
            return new PlayerModel
            {
                PlayerId = playerId ?? this.PlayerId,
                PlayerName = this.PlayerName,
                PhoneNumber = this.PhoneNumber,
                Email = this.Email,
                TotalSessions = this.TotalSessions,
                TotalSpent = this.TotalSpent,
                IsRegular = this.IsRegular,
                DiscountPercentage = this.DiscountPercentage,
                PreferredGameTypeId = this.PreferredGameTypeId,
                PreferredTableId = this.PreferredTableId,
                IsActive = this.IsActive,
                CreatedAt = this.CreatedAt,
                LastSessionDate = this.LastSessionDate,
                UpdatedAt = this.UpdatedAt,
                Notes = this.Notes,
                ProfileImage = this.ProfileImage
            };
        }
    }
}