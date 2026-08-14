using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System;
using System.Collections.Generic;

namespace GamesClub_BeL.Entities
{
    public class PlayerHistory_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        public int Id { get; set; }
        public int PlayerId { get; set; }
        public int TotalSessionCount { get; set; }
        public decimal TotalSpentAmount { get; set; }
        public int AverageSessionDuration { get; set; }
        public string? MostPlayedGame { get; set; }
        public int? FavoritePeakHour { get; set; }
        public DateTime? FirstVisitDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public DateTime UpdatedAt { get; set; }

        private readonly IPlayerHistoryRepository _repository;

        public PlayerHistory_BL(IPlayerHistoryRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ResetToDefault();
            Mode = enMode.AddNew;
        }

        private PlayerHistory_BL(IPlayerHistoryRepository repository, PlayerHistoryModel history) : this(repository)
        {
            this.Id = history.Id;
            this.PlayerId = history.PlayerId;
            this.TotalSessionCount = history.TotalSessionCount;
            this.TotalSpentAmount = history.TotalSpentAmount;
            this.AverageSessionDuration = history.AverageSessionDuration;
            this.MostPlayedGame = history.MostPlayedGame;
            this.FavoritePeakHour = history.FavoritePeakHour;
            this.FirstVisitDate = history.FirstVisitDate;
            this.LastModifiedDate = history.LastModifiedDate;
            this.UpdatedAt = history.UpdatedAt;
            Mode = enMode.Update;
        }

        public PlayerHistory_BL? Find(int playerId)
        {
            var history = _repository.GetByPlayerId(playerId);
            return history == null ? null : new PlayerHistory_BL(_repository, history);
        }

        private bool _AddNew()
        {
            var model = BuildModel();
            bool success = _repository.AddOrUpdate(model);
            if (success)
            {
                var saved = _repository.GetByPlayerId(PlayerId);
                if (saved != null) Id = saved.Id;
                Mode = enMode.Update;
                return true;
            }
            return false;
        }

        private bool _Update()
        {
            var model = BuildModel(this.Id);
            return _repository.AddOrUpdate(model);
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

        public List<PlayerHistoryModel> GetAll() => _repository.GetAll();
        public bool DeleteByPlayerId(int playerId) => _repository.DeleteByPlayerId(playerId);

        private void ResetToDefault()
        {
            Id = -1;
            PlayerId = -1;
            TotalSessionCount = 0;
            TotalSpentAmount = 0;
            AverageSessionDuration = 0;
            MostPlayedGame = null;
            FavoritePeakHour = null;
            FirstVisitDate = null;
            LastModifiedDate = null;
            UpdatedAt = DateTime.Now;
        }

        private PlayerHistoryModel BuildModel(int? id = null)
        {
            return new PlayerHistoryModel
            {
                Id = id ?? this.Id,
                PlayerId = this.PlayerId,
                TotalSessionCount = this.TotalSessionCount,
                TotalSpentAmount = this.TotalSpentAmount,
                AverageSessionDuration = this.AverageSessionDuration,
                MostPlayedGame = this.MostPlayedGame,
                FavoritePeakHour = this.FavoritePeakHour,
                FirstVisitDate = this.FirstVisitDate,
                LastModifiedDate = this.LastModifiedDate,
                UpdatedAt = this.UpdatedAt
            };
        }
    }
}