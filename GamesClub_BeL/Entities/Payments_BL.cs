using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Logging;
using GamesClubShared.Models;
using GamesClubShared.Validators;
using System;
using System.Data;

namespace GamesClub_BeL.Entities
{
    public class Payments_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        // ─── خصائص الدفع ───
        public int PaymentId { get; set; }
        public int PaidByUserId { get; set; }
        public int SessionId { get; set; }
        public string? TransactionRef { get; set; }
        public string? ReceiptNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentMethod { get; set; } = "Cash";
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public string? Notes { get; set; }

        private readonly IPaymentRepository _repository;
        private readonly SESSIONS_BL _sessionsBL;

        // ─── Constructor ───
        public Payments_BL(IPaymentRepository repository, SESSIONS_BL sessionsBL)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _sessionsBL = sessionsBL ?? throw new ArgumentNullException(nameof(sessionsBL));

            ResetToDefault();
            Mode = enMode.AddNew;
        }

        private Payments_BL(IPaymentRepository repository, SESSIONS_BL sessionsBL, PaymentModel payment) : this(repository, sessionsBL)
        {
            this.PaymentId = payment.PaymentId;
            this.PaidByUserId = payment.PaidByUserId;
            this.SessionId = payment.SessionId;
            this.TransactionRef = payment.TransactionRef;
            this.ReceiptNumber = payment.ReceiptNumber;
            this.Amount = payment.Amount;
            this.PaymentDate = payment.PaymentDate;
            this.PaymentMethod = payment.PaymentMethod;
            this.Status = payment.Status;
            this.CreatedAt = payment.CreatedAt;
            this.UpdatedAt = payment.UpdatedAt;
            this.CreatedBy = payment.CreatedBy;
            this.UpdatedBy = payment.UpdatedBy;
            this.Notes = payment.Notes;
            Mode = enMode.Update;
        }

        // ─── Find ───
        public Payments_BL? Find(int paymentId)
        {
            var payment = _repository.GetPaymentById(paymentId);
            return payment == null ? null : new Payments_BL(_repository, _sessionsBL, payment);
        }

        public Payments_BL? FindBySessionId(int sessionId)
        {
            var payment = _repository.GetPaymentBySessionId(sessionId);
            return payment == null ? null : new Payments_BL(_repository, _sessionsBL, payment);
        }

        // ─── دوال الحفظ ───
        private bool _AddNew()
        {
            var model = BuildModel();
            int newId = _repository.AddPayment(model);
            if (newId > 0)
            {
                PaymentId = newId;
                Mode = enMode.Update;
                return true;
            }
            return false;
        }

        private bool _Update()
        {
            var model = BuildModel(this.PaymentId);
            return _repository.UpdatePayment(model);
        }

        public bool Save()
        {
            //دفعة من غير مستخدم أو من غير جلسة أو بمبلغ سالب ما تتحفظش من أي طريق
            if (PaidByUserId <= 0 || SessionId <= 0 || Amount < 0) return false;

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
        public DataTable GetAllPayments() => _repository.GetAllPayments();
        public DataTable GetPaymentsByUserId(int userId) => _repository.GetPaymentsByUserId(userId);
        public DataTable GetPaymentsByDateRange(DateTime from, DateTime to) => _repository.GetPaymentsByDateRange(from, to);
        //رقم دفعة غلط ما يتبعتش لطبقة البيانات. وحمايتها بصلاحية مدير هتيجي مع خطوة الشاشات والصلاحيات، زي حذف كل الجلسات، لأن حذف سجل دفع عملية خطيرة.
        public bool DeletePayment(int paymentId)
        {
            if (paymentId <= 0) return false;
            return _repository.DeletePayment(paymentId);
        }
        public bool IsPaymentExists(int paymentId) => _repository.IsPaymentExists(paymentId);
        public bool IsPaymentExistsBySessionId(int sessionId) => _repository.IsPaymentExistsBySessionId(sessionId);

        /// <summary>
        /// تسجيل دفعة جديدة لجلسة معينة
        /// </summary>
        /// <param name="sessionId">رقم الجلسة</param>
        /// <param name="userId">رقم المستخدم الذي سجل الدفع (الكاشير)</param>
        /// <param name="amount">المبلغ المدفوع</param>
        /// <param name="paymentMethod">طريقة الدفع (Cash, Card, Digital)</param>
        /// <param name="notes">ملاحظات إضافية (اختياري)</param>
        /// <returns>رقم الدفعة الجديدة، أو -1 في حالة الفشل</returns>
        public int RecordPayment(int sessionId, int userId, decimal amount, string paymentMethod, string? notes = null)
        {
            // 1. التحقق من صحة المدخلات          
            if (!PaymentValidator.IsRecordPaymentValid(sessionId, userId, amount, paymentMethod))
                throw new ArgumentException("Invalid payment data.");

            // 2. التحقق من عدم وجود دفعة سابقة لهذه الجلسة (لمنع التكرار)
            if (_repository.IsPaymentExistsBySessionId(sessionId))
            {
                Logger.Log($"⚠️ Payment already exists for session {sessionId}");
                return -1; // أو يمكن رمي استثناء مخصص
            }

            var session = _sessionsBL.Find(sessionId);
            if (session == null || session.IsCancelled) return -1;
            if (session.SessionEndTime == null) return -1;
            if (session.PaymentStatus == "Paid" || session.PaymentStatus == "Cancelled") return -1;
            if (amount != session.NetAmount) return -1;

            // 3. إنشاء رقم إيصال فريد (تنسيق: REC-YYYYMMDD-HHMMSS-XXXX)
            string receiptNumber = GenerateReceiptNumber();

            // 4. بناء كائن الدفعة
            var payment = new PaymentModel
            {
                PaidByUserId = userId,
                SessionId = sessionId,
                Amount = amount,
                PaymentDate = DateTime.Now,
                PaymentMethod = paymentMethod,
                Status = "Completed", // يمكن أن يكون "Pending" إذا كان النظام يسمح بذلك
                ReceiptNumber = receiptNumber,
                Notes = notes,
                CreatedBy = userId,
                UpdatedBy = userId,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // 5. حفظ الدفعة في قاعدة البيانات
            int newPaymentId = _repository.AddPayment(payment);

            if (newPaymentId > 0)
            {
                Logger.Log($"✅ Payment recorded: {receiptNumber} for session {sessionId}, amount {amount:F2}");
                            
                // 6. تحديث حالة الدفع في الجلسة
                bool statusUpdated = _sessionsBL.UpdatePaymentStatus(sessionId, "Paid", paymentMethod);
                if (!statusUpdated)
                {
                    Logger.Log($"⚠️ Payment {receiptNumber} saved but session {sessionId} status was not updated");
                    return -1;
                }
                return newPaymentId;
            }

            Logger.Log($"❌ Failed to record payment for session {sessionId}");
            return -1;
        }

        /// <summary>
        /// تطبيق خصم على جلسة معينة (نسبة مئوية أو قيمة ثابتة)
        /// </summary>
        /// <param name="sessionId">رقم الجلسة</param>
        /// <param name="discountValue">قيمة الخصم (نسبة مئوية أو قيمة ثابتة)</param>
        /// <param name="discountType">نوع الخصم: "Percentage" أو "Fixed"</param>
        /// <param name="reason">سبب الخصم (للتسجيل)</param>
        /// <param name="userId">رقم المستخدم الذي طبق الخصم</param>
        /// <returns>true إذا نجح التطبيق، false في حالة الفشل</returns>
        public bool ApplyDiscount(int sessionId, decimal discountValue, string discountType, string reason, int userId)
        {
            // 1. التحقق من صحة المدخلات
            if (sessionId <= 0) throw new ArgumentException("Session ID is required.", nameof(sessionId));
            if (discountValue <= 0) throw new ArgumentException("Discount value must be greater than zero.", nameof(discountValue));
            if (string.IsNullOrWhiteSpace(discountType)) throw new ArgumentException("Discount type is required.", nameof(discountType));
            if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Discount reason is required.", nameof(reason));
            if (userId <= 0) throw new ArgumentException("User ID is required.", nameof(userId));

            // 4. حساب قيمة الخصم
            decimal discountAmount = 0;

            // لو الجلسة مش موجودة أو مفيهاش مبلغ، الفشل يتسجل بسبب واضح بدل ما الدالة ترجع فشل ساكت
            decimal sessionTotal = _sessionsBL.GetSessionTotalAmount(sessionId);
            if (sessionTotal <= 0)
            {
                Logger.Log($"❌ Discount failed: session {sessionId} not found or has no fees");
                return false;
            }

            if (discountType.Equals("Percentage", StringComparison.OrdinalIgnoreCase))
            {
                if (discountValue > 100) return false;
                discountAmount = Math.Round(sessionTotal * (discountValue / 100), 2);
            }
            else if (discountType.Equals("Fixed", StringComparison.OrdinalIgnoreCase))
            {
                if (discountValue > sessionTotal) return false;
                discountAmount = Math.Round(discountValue, 2);
            }
            else
            {
                throw new ArgumentException("Invalid discount type. Use 'Percentage' or 'Fixed'.");
            }

            if (discountAmount <= 0) return false;

            // 5. تطبيق الخصم عبر SESSIONS_BL
            bool updated = _sessionsBL.ApplyDiscountToSession(sessionId, discountAmount, reason, userId);

            if (updated)
            {
                Logger.Log($"✅ Discount applied: {discountAmount:F2} ({discountType}) for session {sessionId}, reason: {reason}");

                // 6. تسجيل في AuditLog (اختياري)
                // _auditLogBL.AddLog("DiscountApplied", userId, "Session", sessionId, null, discountAmount.ToString(), reason);

                return true;
            }

            Logger.Log($"❌ Failed to apply discount for session {sessionId}");
            return false;
        }

        /// <summary>
        /// توليد رقم إيصال فريد
        /// التنسيق: REC-YYYYMMDD-HHMMSS-XXXX
        /// </summary>   
        private static string GenerateReceiptNumber()
        {
            return $"REC-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        }

        // ─── دوال مساعدة ───
        private void ResetToDefault()
        {
            PaymentId = -1;
            PaidByUserId = -1;
            SessionId = -1;
            TransactionRef = null;
            ReceiptNumber = null;
            Amount = 0;
            PaymentDate = DateTime.Now;
            PaymentMethod = "Cash";
            Status = "Pending";
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            CreatedBy = null;
            UpdatedBy = null;
            Notes = null;
        }

        private PaymentModel BuildModel(int? id = null)
        {
            return new PaymentModel
            {
                PaymentId = id ?? this.PaymentId,
                PaidByUserId = this.PaidByUserId,
                SessionId = this.SessionId,
                TransactionRef = this.TransactionRef,
                ReceiptNumber = this.ReceiptNumber,
                Amount = this.Amount,
                PaymentDate = this.PaymentDate,
                PaymentMethod = this.PaymentMethod,
                Status = this.Status,
                CreatedAt = this.CreatedAt,
                UpdatedAt = this.UpdatedAt,
                CreatedBy = this.CreatedBy,
                UpdatedBy = this.UpdatedBy,
                Notes = this.Notes
            };
        }
    }
}