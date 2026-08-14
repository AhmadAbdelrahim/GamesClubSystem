using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System;
using System.Collections.Generic;

namespace GamesClub_BeL.Entities
{
    public class PlayerStatistics_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        // ─── خصائص الإحصائيات ───
        public int PlayerStatisticId { get; set; }
        public int PlayerId { get; set; }
        public int TotalSessionsCount { get; set; }
        public int TotalHoursPlayed { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal TotalDiscountReceived { get; set; }
        public string? FavoriteGameType { get; set; }
        public int? MostUsedTable { get; set; }
        public int AverageSessionDuration { get; set; }
        public DateTime? FirstSessionDate { get; set; }
        public DateTime? LastSessionDate { get; set; }
        public int DaysSinceLastPlay { get; set; }
        public DateTime UpdatedAt { get; set; }

        private readonly IPlayerStatisticsRepository _repository;

        // ─── Constructor ───
        public PlayerStatistics_BL(IPlayerStatisticsRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ResetToDefault();
            Mode = enMode.AddNew;
        }

        private PlayerStatistics_BL(IPlayerStatisticsRepository repository, PlayerStatisticsModel stats) : this(repository)
        {
            this.PlayerStatisticId = stats.PlayerStatisticId;
            this.PlayerId = stats.PlayerId;
            this.TotalSessionsCount = stats.TotalSessionsCount;
            this.TotalHoursPlayed = stats.TotalHoursPlayed;
            this.TotalSpent = stats.TotalSpent;
            this.TotalDiscountReceived = stats.TotalDiscountReceived;
            this.FavoriteGameType = stats.FavoriteGameType;
            this.MostUsedTable = stats.MostUsedTable;
            this.AverageSessionDuration = stats.AverageSessionDuration;
            this.FirstSessionDate = stats.FirstSessionDate;
            this.LastSessionDate = stats.LastSessionDate;
            this.DaysSinceLastPlay = stats.DaysSinceLastPlay;
            this.UpdatedAt = stats.UpdatedAt;
            Mode = enMode.Update;
        }

        // ─── Find ───
        public PlayerStatistics_BL? Find(int playerId)
        {
            var stats = _repository.GetByPlayerId(playerId);
            return stats == null ? null : new PlayerStatistics_BL(_repository, stats);
        }

        // ─── دوال الحفظ ───
        private bool _AddNew()
        {
            var model = BuildModel();
            bool success = _repository.UpdateOrInsert(model); // UpdateOrInsert تتعامل مع الإضافة والتحديث معاً
            if (success)
            {
                // نعيد جلب الإحصائيات للحصول على الـ ID الجديد
                var saved = _repository.GetByPlayerId(PlayerId);
                if (saved != null)
                {
                    PlayerStatisticId = saved.PlayerStatisticId;
                }
                Mode = enMode.Update;
                return true;
            }
            return false;
        }

        private bool _Update()
        {
            var model = BuildModel(this.PlayerStatisticId);
            return _repository.UpdateOrInsert(model);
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

        // ─── دوال الاستعلام العامة ───
        public List<PlayerStatisticsModel> GetAll() => _repository.GetAll();
        public bool DeleteByPlayerId(int playerId) => _repository.DeleteByPlayerId(playerId);

        // ─── دوال مساعدة ───
        private void ResetToDefault()
        {
            PlayerStatisticId = -1;
            PlayerId = -1;
            TotalSessionsCount = 0;
            TotalHoursPlayed = 0;
            TotalSpent = 0;
            TotalDiscountReceived = 0;
            FavoriteGameType = null;
            MostUsedTable = null;
            AverageSessionDuration = 0;
            FirstSessionDate = null;
            LastSessionDate = null;
            DaysSinceLastPlay = 0;
            UpdatedAt = DateTime.Now;
        }

        private PlayerStatisticsModel BuildModel(int? id = null)
        {
            return new PlayerStatisticsModel
            {
                PlayerStatisticId = id ?? this.PlayerStatisticId,
                PlayerId = this.PlayerId,
                TotalSessionsCount = this.TotalSessionsCount,
                TotalHoursPlayed = this.TotalHoursPlayed,
                TotalSpent = this.TotalSpent,
                TotalDiscountReceived = this.TotalDiscountReceived,
                FavoriteGameType = this.FavoriteGameType,
                MostUsedTable = this.MostUsedTable,
                AverageSessionDuration = this.AverageSessionDuration,
                FirstSessionDate = this.FirstSessionDate,
                LastSessionDate = this.LastSessionDate,
                DaysSinceLastPlay = this.DaysSinceLastPlay,
                UpdatedAt = this.UpdatedAt
            };
        }
    }
}