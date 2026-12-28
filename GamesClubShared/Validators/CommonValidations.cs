
namespace GamesClubShared.Validators
{
    /// <summary>
    /// دوال تحقق عامة مشتركة تستخدمها جميع Validators
    /// </summary>
    public static class CommonValidations
    {     
        /// <summary>
        /// التحقق من صحة المعرف (ID)
        /// </summary>
        public static bool IsValidId(int id) => id > 0;

        /// <summary>
        /// التحقق من صحة المعرف (ID) مع إمكانية null
        /// </summary>
        public static bool IsValidId(int? id) => id.HasValue && id.Value > 0;

        /// <summary>
        /// التحقق من صحة الاسم (غير فارغ، الطول بين الحدين)
        /// </summary>
        public static bool IsValidName(string name, int minLength = 2, int maxLength = 100)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (name.Length < minLength || name.Length > maxLength) return false;
            return true;
        }

        /// <summary>
        /// التحقق من صحة البريد الإلكتروني (اختياري، لكن إذا وُجد يجب أن يكون صحيحاً)
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;

            string trimmedEmail = email.Trim();
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$";

            if (!System.Text.RegularExpressions.Regex.IsMatch(trimmedEmail, pattern))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(trimmedEmail);
                return addr.Address == trimmedEmail;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// التحقق من صحة رقم الهاتف (اختياري، الأرقام فقط)
        /// </summary>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true;

            string trimmedPhone = phone.Trim();
            string digits = trimmedPhone.StartsWith("+")? trimmedPhone.Substring(1) : trimmedPhone;

            return digits.Length >= 10 && digits.Length <= 15 && digits.All(char.IsDigit);
        }

        /// <summary>
        /// التحقق من أن القيمة موجبة (> 0)
        /// </summary>
        public static bool IsPositive(decimal value) => value > 0;

        /// <summary>
        /// التحقق من أن القيمة موجبة أو صفر (>= 0)
        /// </summary>
        public static bool IsNonNegative(decimal value) => value >= 0;

        /// <summary>
        /// التحقق من أن القيمة نسبة مئوية صحيحة (0 - 100)
        /// </summary>
        public static bool IsPercentage(decimal value) => value >= 0 && value <= 100;

        /// <summary>
        /// التحقق من أن القيمة نسبة مئوية صحيحة (0 - 100) - مزدوج
        /// </summary>
        public static bool IsPercentage(double value) => value >= 0 && value <= 100;

        /// <summary>
        /// التحقق من صحة نطاق تاريخي (من <= إلى)
        /// </summary>
        public static bool IsValidDateRange(DateTime from, DateTime to) => from <= to;

        /// <summary>
        /// التحقق من أن السلسلة ليست فارغة
        /// </summary>
        public static bool IsNotEmpty(string value) => !string.IsNullOrWhiteSpace(value);

        /// <summary>
        /// التحقق من أن قيمة الوقت بالثواني موجبة
        /// </summary>
        public static bool IsValidSeconds(int seconds) => seconds >= 0;

        /// <summary>
        /// التحقق من أن كلمة المرور قوية (8 أحرف على الأقل)
        /// </summary>
        public static bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) return false;
            if (password.Length < 8) return false;
            return true;
        }

        /// <summary>
        /// التحقق من أن القيمة ليست مستقبلية (لا تتجاوز التاريخ الحالي)
        /// </summary>
        public static bool IsNotFutureDate(DateTime date) => date <= DateTime.Now;

        /// <summary>
        /// التحقق من صحة حالة الدفع
        /// </summary>
        public static bool IsValidPaymentStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return false;
            var validStatuses = new[] { "Pending", "Paid", "Partially Paid", "Cancelled" };
            return validStatuses.Contains(status);
        }

        /// <summary>
        /// التحقق من صحة طريقة الدفع
        /// </summary>
        public static bool IsValidPaymentMethod(string method)
        {
            if (string.IsNullOrWhiteSpace(method)) return false;
            var validMethods = new[] { "Cash", "Card", "Digital", "Online", "Cheque" };
            return validMethods.Contains(method);
        }

        /// <summary>
        /// التحقق من صحة حالة قائمة الانتظار
        /// </summary>
        public static bool IsValidQueueStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return false;
            var validStatuses = new[] { "Waiting", "Called", "Served", "Cancelled" };
            return validStatuses.Contains(status);
        }
    }
}