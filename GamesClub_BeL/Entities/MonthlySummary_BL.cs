using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System;
using System.Collections.Generic;

namespace GamesClub_BeL.Entities
{
    public class MonthlySummary_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        // ─── خصائص الملخص الشهري ───
        public int MonthlySummaryId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string SummaryMonth { get; set; } = string.Empty;
        public int TotalSessions { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPending { get; set; }
        public decimal CashPayments { get; set; }
        public decimal CardPayments { get; set; }
        public decimal DigitalPayments { get; set; }
        public decimal NetProfit { get; set; }
        public int? GeneratedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? TopGame { get; set; }
        public string? TopPlayer { get; set; }
        public int AverageSessionDuration { get; set; }

        private readonly IMonthlySummaryRepository _repository;

        // ─── Constructor ───
        public MonthlySummary_BL(IMonthlySummaryRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ResetToDefault();
            Mode = enMode.AddNew;
        }

        private MonthlySummary_BL(IMonthlySummaryRepository repository, MonthlySummaryModel summary) : this(repository)
        {
            this.MonthlySummaryId = summary.MonthlySummaryId;
            this.Year = summary.Year;
            this.Month = summary.Month;
            this.SummaryMonth = summary.SummaryMonth;
            this.TotalSessions = summary.TotalSessions;
            this.TotalRevenue = summary.TotalRevenue;
            this.TotalDiscount = summary.TotalDiscount;
            this.TotalPending = summary.TotalPending;
            this.CashPayments = summary.CashPayments;
            this.CardPayments = summary.CardPayments;
            this.DigitalPayments = summary.DigitalPayments;
            this.NetProfit = summary.NetProfit;
            this.GeneratedByUserId = summary.GeneratedByUserId;
            this.CreatedAt = summary.CreatedAt;
            this.TopGame = summary.TopGame;
            this.TopPlayer = summary.TopPlayer;
            this.AverageSessionDuration = summary.AverageSessionDuration;
            Mode = enMode.Update;
        }

        // ─── Find ───
        public MonthlySummary_BL? Find(int year, int month)
        {
            var summary = _repository.GetByMonth(year, month);
            return summary == null ? null : new MonthlySummary_BL(_repository, summary);
        }

        public MonthlySummary_BL? Find(string yearMonth)
        {
            var summary = _repository.GetByMonth(yearMonth);
            return summary == null ? null : new MonthlySummary_BL(_repository, summary);
        }

        // ─── دوال الحفظ ───
        private bool _AddNew()
        {
            var model = BuildModel();
            bool success = _repository.AddOrUpdate(model);
            if (success)
            {
                // نعيد جلب الإحصائيات للحصول على الـ ID الجديد
                var saved = _repository.GetByMonth(Year, Month);
                if (saved != null)
                {
                    MonthlySummaryId = saved.MonthlySummaryId;
                }
                Mode = enMode.Update;
                return true;
            }
            return false;
        }

        private bool _Update()
        {
            var model = BuildModel(this.MonthlySummaryId);
            return _repository.AddOrUpdate(model);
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
        public List<MonthlySummaryModel> GetByYear(int year)
            => _repository.GetByYear(year);

        public List<MonthlySummaryModel> GetByDateRange(DateTime from, DateTime to)
            => _repository.GetByDateRange(from, to);

        public List<MonthlySummaryModel> GetAll()
            => _repository.GetAll();

        public bool DeleteByMonth(int year, int month)
            => _repository.DeleteByMonth(year, month);

        public bool DeleteByMonth(string yearMonth)
            => _repository.DeleteByMonth(yearMonth);

        // ─── دوال مساعدة ───
        private void ResetToDefault()
        {
            MonthlySummaryId = -1;
            Year = DateTime.Now.Year;
            Month = DateTime.Now.Month;
            SummaryMonth = DateTime.Now.ToString("yyyy-MM");
            TotalSessions = 0;
            TotalRevenue = 0;
            TotalDiscount = 0;
            TotalPending = 0;
            CashPayments = 0;
            CardPayments = 0;
            DigitalPayments = 0;
            NetProfit = 0;
            GeneratedByUserId = null;
            CreatedAt = DateTime.Now;
            TopGame = null;
            TopPlayer = null;
            AverageSessionDuration = 0;
        }

        private MonthlySummaryModel BuildModel(int? id = null)
        {
            return new MonthlySummaryModel
            {
                MonthlySummaryId = id ?? this.MonthlySummaryId,
                Year = this.Year,
                Month = this.Month,
                SummaryMonth = this.SummaryMonth,
                TotalSessions = this.TotalSessions,
                TotalRevenue = this.TotalRevenue,
                TotalDiscount = this.TotalDiscount,
                TotalPending = this.TotalPending,
                CashPayments = this.CashPayments,
                CardPayments = this.CardPayments,
                DigitalPayments = this.DigitalPayments,
                NetProfit = this.NetProfit,
                GeneratedByUserId = this.GeneratedByUserId,
                CreatedAt = this.CreatedAt,
                TopGame = this.TopGame,
                TopPlayer = this.TopPlayer,
                AverageSessionDuration = this.AverageSessionDuration
            };
        }
    }
}