using GamesClubShared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IPaymentRepository
    {
        // ─── Sync ───
        PaymentModel? GetPaymentById(int paymentId);
        PaymentModel? GetPaymentBySessionId(int sessionId);
        PaymentModel? GetPaymentByReceiptNumber(string receiptNumber);
        DataTable GetAllPayments();
        DataTable GetPaymentsByUserId(int userId);
        DataTable GetPaymentsByDateRange(DateTime from, DateTime to);
        int AddPayment(PaymentModel payment);
        bool UpdatePayment(PaymentModel payment);
        bool DeletePayment(int paymentId);
        bool IsPaymentExists(int paymentId);
        bool IsPaymentExistsBySessionId(int sessionId);


        // ─── دوال مساعدة للخصومات والمبالغ ───

        /// <summary>
        /// جلب المبلغ الإجمالي لجلسة معينة (من جدول Sessions)
        /// </summary>
        decimal GetSessionTotalAmount(int sessionId);

        /// <summary>
        /// تحديث حقل الخصم في جدول Sessions
        /// </summary>
        bool UpdateSessionDiscount(int sessionId, decimal discountAmount, string reason, int userId);

        // ─── Async ───
        Task<decimal> GetSessionTotalAmountAsync(int sessionId, CancellationToken ct = default);
        Task<bool> UpdateSessionDiscountAsync(int sessionId, decimal discountAmount, string reason, int userId, CancellationToken ct = default);

        // ─── Async ───
        Task<PaymentModel?> GetPaymentByIdAsync(int paymentId, CancellationToken ct = default);
        Task<PaymentModel?> GetPaymentBySessionIdAsync(int sessionId, CancellationToken ct = default);
        Task<PaymentModel?> GetPaymentByReceiptNumberAsync(string receiptNumber, CancellationToken ct = default);
        Task<DataTable> GetAllPaymentsAsync(CancellationToken ct = default);
        Task<DataTable> GetPaymentsByUserIdAsync(int userId, CancellationToken ct = default);
        Task<DataTable> GetPaymentsByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<int> AddPaymentAsync(PaymentModel payment, CancellationToken ct = default);
        Task<bool> UpdatePaymentAsync(PaymentModel payment, CancellationToken ct = default);
        Task<bool> DeletePaymentAsync(int paymentId, CancellationToken ct = default);
        Task<bool> IsPaymentExistsAsync(int paymentId, CancellationToken ct = default);
        Task<bool> IsPaymentExistsBySessionIdAsync(int sessionId, CancellationToken ct = default);
    }
}