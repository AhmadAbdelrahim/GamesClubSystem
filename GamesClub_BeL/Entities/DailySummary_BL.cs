using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System;
using System.Collections.Generic;

namespace GamesClub_BeL.Entities
{
    public class DailySummary_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        // ─── خصائص الملخص اليومي ───
        public int DailySummaryId { get; set; }
        public DateTime SummaryDate { get; set; }
        public int TotalSessions { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPending { get; set; }
        public decimal CashPayments { get; set; }
        public decimal CardPayments { get; set; }
        public decimal DigitalPayments { get; set; }
        public decimal NetProfit { get; set; }
        public int? GeneratedByUserId { get; set; }
        public DateTime GeneratedAt { get; set; }

        private readonly IDailySummaryRepository _repository;

        // ─── Constructor ───
        public DailySummary_BL(IDailySummaryRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ResetToDefault();
            Mode = enMode.AddNew;
        }

        private DailySummary_BL(IDailySummaryRepository repository, DailySummaryModel summary) : this(repository)
        {
            this.DailySummaryId = summary.DailySummaryId;
            this.SummaryDate = summary.SummaryDate;
            this.TotalSessions = summary.TotalSessions;
            this.TotalRevenue = summary.TotalRevenue;
            this.TotalDiscount = summary.TotalDiscount;
            this.TotalPending = summary.TotalPending;
            this.CashPayments = summary.CashPayments;
            this.CardPayments = summary.CardPayments;
            this.DigitalPayments = summary.DigitalPayments;
            this.NetProfit = summary.NetProfit;
            this.GeneratedByUserId = summary.GeneratedByUserId;
            this.GeneratedAt = summary.GeneratedAt;
            Mode = enMode.Update;
        }

        // ─── Find ───
        public DailySummary_BL? Find(DateTime date)
        {
            var summary = _repository.GetByDate(date);
            return summary == null ? null : new DailySummary_BL(_repository, summary);
        }

        // ─── دوال الحفظ ───
        private bool _AddNew()
        {
            var model = BuildModel();
            bool success = _repository.AddOrUpdate(model);
            if (success)
            {
                // نعيد جلب الإحصائيات للحصول على الـ ID الجديد
                var saved = _repository.GetByDate(SummaryDate);
                if (saved != null)
                {
                    DailySummaryId = saved.DailySummaryId;
                }
                Mode = enMode.Update;
                return true;
            }
            return false;
        }

        private bool _Update()
        {
            var model = BuildModel(this.DailySummaryId);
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
        public List<DailySummaryModel> GetByDateRange(DateTime from, DateTime to)
            => _repository.GetByDateRange(from, to);

        public List<DailySummaryModel> GetAll()
            => _repository.GetAll();

        public bool DeleteByDate(DateTime date)
            => _repository.DeleteByDate(date);

        // ─── دوال مساعدة ───
        private void ResetToDefault()
        {
            DailySummaryId = -1;
            SummaryDate = DateTime.Now.Date;
            TotalSessions = 0;
            TotalRevenue = 0;
            TotalDiscount = 0;
            TotalPending = 0;
            CashPayments = 0;
            CardPayments = 0;
            DigitalPayments = 0;
            NetProfit = 0;
            GeneratedByUserId = null;
            GeneratedAt = DateTime.Now;
        }

        private DailySummaryModel BuildModel(int? id = null)
        {
            return new DailySummaryModel
            {
                DailySummaryId = id ?? this.DailySummaryId,
                SummaryDate = this.SummaryDate,
                TotalSessions = this.TotalSessions,
                TotalRevenue = this.TotalRevenue,
                TotalDiscount = this.TotalDiscount,
                TotalPending = this.TotalPending,
                CashPayments = this.CashPayments,
                CardPayments = this.CardPayments,
                DigitalPayments = this.DigitalPayments,
                NetProfit = this.NetProfit,
                GeneratedByUserId = this.GeneratedByUserId,
                GeneratedAt = this.GeneratedAt
            };
        }
    }
}