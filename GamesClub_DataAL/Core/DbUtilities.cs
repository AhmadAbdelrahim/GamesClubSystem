using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;
using GamesClubShared.Configuration;

namespace GamesClub_DataAL.Core
{
    /// <summary>
    /// أدوات قاعدة البيانات المشتركة بين جميع كلاسات DA.
    /// لا يحتوي على business logic — فقط connection management.
    /// </summary>
    public abstract class DbUtilities
    {
        // ── Connection String ───────────────────────────────────
        // static: تُحسب مرة واحدة عند أول استخدام للكلاس
        private static readonly string _connStr = ConfigurationManager.Instance.GetConnectionString();

        // ── Sync Connection ─────────────────────────────────────
        /// <summary>
        /// يفتح اتصالاً متزامناً — لا تضع return conn داخل using
        /// ✅ الكلاس الوريث مسؤول عن الإغلاق عبر using var conn = OpenConnection()
        /// </summary>
        protected static SQLiteConnection OpenConnection()
        {
            // ✅ لا using هنا — المستدعي يتحكم بدورة حياة الاتصال
            var conn = new SQLiteConnection(_connStr);
            conn.Open();

            using var pragma = new SQLiteCommand("PRAGMA foreign_keys=ON;", conn);
            pragma.ExecuteNonQuery();

            return conn;
        }
        // دالة عامة (public) للاستخدام من خارج الكلاس
        public static SQLiteConnection OpenConnectionPublic()
        {
            return OpenConnection(); // تستدعي protected
        }

        // ── Async Connection ────────────────────────────────────
        /// <summary>
        /// يفتح اتصالاً غير متزامن — آمن مع CancellationToken
        /// </summary>
        protected static async Task<SQLiteConnection> OpenConnectionAsync(CancellationToken ct = default)
        {
            var conn = new SQLiteConnection(_connStr);
            try
            {
                await conn.OpenAsync(ct);

                await using var pragma = new SQLiteCommand("PRAGMA foreign_keys=ON;", conn);
                await pragma.ExecuteNonQueryAsync(ct);

                return conn;
            }
            catch
            {
                await conn.DisposeAsync();
                throw;
            }
        }
    }
}