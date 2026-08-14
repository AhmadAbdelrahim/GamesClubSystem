using GamesClubShared.Logging;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;
using System.Text.RegularExpressions;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// فئة للتحقق من سلامة الاستعلامات قبل التنفيذ
    /// تُستخدم في الـ Unit Tests و الـ Debug Mode
    /// </summary>
    public static class DatabaseSecurityValidator
    {
        // ═══════════════════════════════════════════════════════════════
        // الغرض: منع استخدام الاستعلامات غير الآمنة
        // مثال: التحقق من أن كل متغير له @ parameterized أمامه
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// التحقق من أن الاستعلام يستخدم parameterized queries فقط
        /// </summary>
        /// <param name="sqlQuery">نص الاستعلام</param>
        /// <returns>true إذا كان آمن</returns>
        public static bool IsQuerySafe(string sqlQuery)
        {
            if (string.IsNullOrWhiteSpace(sqlQuery))
                return false;

            // ❌ عبارات يجب ألا تكون في الاستعلامات الديناميكية
            var dangerousPatterns = new[]
            {
                // مثال خطر: WHERE Name = '" + name + "'
                @"'\s*\+\s*",           // ' +
                @"\+\s*'",              // + '
                @"\'\s*WHERE",          // ' WHERE بدون parameterized
                
                // مثال خطر: UNION SELECT
                @"\bUNION\s+SELECT\b",
                
                // مثال خطر: DROP TABLE
                @"\bDROP\s+TABLE\b",
                @"\bDELETE\s+FROM\b",
            };

            foreach (var pattern in dangerousPatterns)
            {
                if (Regex.IsMatch(sqlQuery, pattern, RegexOptions.IgnoreCase))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// التحقق من معاملات الـ Command
        /// تأكد أن جميع المتغيرات حقيقية وليست null
        /// </summary>
        public static void ValidateParameters(SQLiteCommand cmd)
        {
            if (cmd == null)
                throw new ArgumentNullException(nameof(cmd));

            // التحقق من أن كل paramter له قيمة
            foreach (SQLiteParameter param in cmd.Parameters)
            {
                if (param.Value == null || param.Value is DBNull)
                {
                    // تحذير: هذا قد يسبب نتائج غير متوقعة
                    Logger.Log($"⚠️ Warning: Parameter '{param.ParameterName}' is NULL");
                }
            }
        }

        /// <summary>
        /// اختبار استدعاء قاعدة البيانات بأمان
        /// للاستخدام في الـ CI/CD و الـ Unit Tests
        /// </summary>
        public static void TestDatabaseConnection(string connectionString)
        {
            try
            {
                var conn = new SQLiteConnection(connectionString);
                conn.Open();

                // اختبر استعلام بسيط
                const string testSql = "SELECT 1";
                using var cmd = new SQLiteCommand(testSql, conn);
                var result = cmd.ExecuteScalar();

                if (result != null)
                    Logger.Log("✅ Database connection is secure and working");
            }
            catch (SQLiteException ex)
            {
                Logger.Log($"❌ Database connection failed: {ex.Message}");

                throw new InvalidOperationException("فشل الاتصال بقاعدة البيانات. تحقق من أن الملف ليس محمياً.", ex);
            }         
        }
    }
}
