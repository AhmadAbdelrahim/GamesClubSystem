using GamesClub_DataAL.Core;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Logging;
using GamesClubShared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClub_DataAL.Repositories
{
    public sealed class Payments_DA : DbUtilities, IPaymentRepository
    {
        // ─── INIT ───
        public void InitPaymentsDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS Payments (
                        PaymentId       INTEGER PRIMARY KEY AUTOINCREMENT,
                        PaidByUserId    INTEGER NOT NULL,
                        SessionId       INTEGER NOT NULL UNIQUE,
                        TransactionRef  TEXT UNIQUE,
                        ReceiptNumber   TEXT UNIQUE,
                        Amount          REAL NOT NULL,
                        PaymentDate     TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        PaymentMethod   TEXT NOT NULL,
                        Status          TEXT NOT NULL DEFAULT 'Pending',
                        CreatedAt       TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        UpdatedAt       TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        CreatedBy       INTEGER,
                        UpdatedBy       INTEGER,
                        Notes           TEXT,
                        FOREIGN KEY (SessionId) REFERENCES Sessions(Id),
                        FOREIGN KEY (PaidByUserId) REFERENCES Users(UserId)
                    );
                    CREATE INDEX IF NOT EXISTS idx_payments_method ON Payments(PaymentMethod);
                    CREATE INDEX IF NOT EXISTS idx_payments_userid ON Payments(PaidByUserId);
                    CREATE INDEX IF NOT EXISTS idx_payments_status ON Payments(Status);
                    CREATE INDEX IF NOT EXISTS idx_payments_date ON Payments(PaymentDate);
                    CREATE INDEX IF NOT EXISTS idx_payments_session ON Payments(SessionId);
                    CREATE INDEX IF NOT EXISTS idx_payments_receipt ON Payments(ReceiptNumber);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log("✅ Payments table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error initializing payments table:{ex.Message}");
                throw;
            }
        }

        // ─── READ (Sync) ───
        public PaymentModel? GetPaymentById(int paymentId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT PaymentId, PaidByUserId, SessionId, TransactionRef, ReceiptNumber,
                           Amount, PaymentDate, PaymentMethod, Status, CreatedAt, UpdatedAt,
                           CreatedBy, UpdatedBy, Notes
                    FROM Payments
                    WHERE PaymentId = @paymentId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@paymentId", paymentId);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapPayment(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentById({paymentId}):{ex.Message}");
                return null;
            }
        }

        public PaymentModel? GetPaymentBySessionId(int sessionId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT PaymentId, PaidByUserId, SessionId, TransactionRef, ReceiptNumber,
                           Amount, PaymentDate, PaymentMethod, Status, CreatedAt, UpdatedAt,
                           CreatedBy, UpdatedBy, Notes
                    FROM Payments
                    WHERE SessionId = @sessionId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapPayment(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentBySessionId({sessionId}):{ex.Message}");
                return null;
            }
        }

        public PaymentModel? GetPaymentByReceiptNumber(string receiptNumber)
        {
            if (string.IsNullOrWhiteSpace(receiptNumber)) return null;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT PaymentId, PaidByUserId, SessionId, TransactionRef, ReceiptNumber,
                           Amount, PaymentDate, PaymentMethod, Status, CreatedAt, UpdatedAt,
                           CreatedBy, UpdatedBy, Notes
                    FROM Payments
                    WHERE ReceiptNumber = @receiptNumber
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@receiptNumber", receiptNumber.Trim());
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapPayment(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentByReceiptNumber({receiptNumber}):{ex.Message}");
                return null;
            }
        }

        public DataTable GetAllPayments()
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT PaymentId, SessionId, PaidByUserId, Amount, PaymentMethod,
                           PaymentDate, Status, ReceiptNumber, TransactionRef,
                           Notes, CreatedAt, UpdatedAt
                    FROM Payments
                    ORDER BY PaymentDate DESC";

                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllPayments:{ex.Message}");
                return new DataTable();
            }
        }

        public DataTable GetPaymentsByUserId(int userId)
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT PaymentId, SessionId, Amount, PaymentMethod,
                           PaymentDate, Status, ReceiptNumber, Notes
                    FROM Payments
                    WHERE PaidByUserId = @userId
                    ORDER BY PaymentDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@userId", userId);
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentsByUserId({userId}):{ex.Message}");
                return new DataTable();
            }
        }

        public DataTable GetPaymentsByDateRange(DateTime from, DateTime to)
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT PaymentId, SessionId, PaidByUserId, Amount, PaymentMethod,
                           PaymentDate, Status, ReceiptNumber, Notes
                    FROM Payments
                    WHERE DATE(PaymentDate) BETWEEN DATE(@from) AND DATE(@to)
                    ORDER BY PaymentDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentsByDateRange:{ex.Message}");
                return new DataTable();
            }
        }

        // ─── READ (Async) ───
        public async Task<PaymentModel?> GetPaymentByIdAsync(int paymentId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT PaymentId, PaidByUserId, SessionId, TransactionRef, ReceiptNumber,
                           Amount, PaymentDate, PaymentMethod, Status, CreatedAt, UpdatedAt,
                           CreatedBy, UpdatedBy, Notes
                    FROM Payments
                    WHERE PaymentId = @paymentId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@paymentId", paymentId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapPayment(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentByIdAsync({paymentId}):{ex.Message}");
                return null;
            }
        }

        public async Task<PaymentModel?> GetPaymentBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT PaymentId, PaidByUserId, SessionId, TransactionRef, ReceiptNumber,
                           Amount, PaymentDate, PaymentMethod, Status, CreatedAt, UpdatedAt,
                           CreatedBy, UpdatedBy, Notes
                    FROM Payments
                    WHERE SessionId = @sessionId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapPayment(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentBySessionIdAsync({sessionId}):{ex.Message}");
                return null;
            }
        }

        public async Task<PaymentModel?> GetPaymentByReceiptNumberAsync(string receiptNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(receiptNumber)) return null;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT PaymentId, PaidByUserId, SessionId, TransactionRef, ReceiptNumber,
                           Amount, PaymentDate, PaymentMethod, Status, CreatedAt, UpdatedAt,
                           CreatedBy, UpdatedBy, Notes
                    FROM Payments
                    WHERE ReceiptNumber = @receiptNumber
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@receiptNumber", receiptNumber.Trim());
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapPayment(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentByReceiptNumberAsync({receiptNumber}):{ex.Message}");
                return null;
            }
        }

        public async Task<DataTable> GetAllPaymentsAsync(CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT PaymentId, SessionId, PaidByUserId, Amount, PaymentMethod,
                           PaymentDate, Status, ReceiptNumber, TransactionRef,
                           Notes, CreatedAt, UpdatedAt
                    FROM Payments
                    ORDER BY PaymentDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllPaymentsAsync:{ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetPaymentsByUserIdAsync(int userId, CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT PaymentId, SessionId, Amount, PaymentMethod,
                           PaymentDate, Status, ReceiptNumber, Notes
                    FROM Payments
                    WHERE PaidByUserId = @userId
                    ORDER BY PaymentDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@userId", userId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentsByUserIdAsync({userId}):{ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetPaymentsByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT PaymentId, SessionId, PaidByUserId, Amount, PaymentMethod,
                           PaymentDate, Status, ReceiptNumber, Notes
                    FROM Payments
                    WHERE DATE(PaymentDate) BETWEEN DATE(@from) AND DATE(@to)
                    ORDER BY PaymentDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPaymentsByDateRangeAsync:{ex.Message}");
                return new DataTable();
            }
        }

        // ─── WRITE (Sync) ───
        public int AddPayment(PaymentModel payment)
        {
            if (!ValidatePayment(payment)) return -1;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    INSERT INTO Payments
                        (PaidByUserId, SessionId, TransactionRef, ReceiptNumber,
                         Amount, PaymentDate, PaymentMethod, Status,
                         CreatedBy, UpdatedBy, Notes)
                    VALUES
                        (@paidByUserId, @sessionId, @transactionRef, @receiptNumber,
                         @amount, @paymentDate, @paymentMethod, @status,
                         @createdBy, @updatedBy, @notes);
                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPayment(cmd, payment);
                var result = cmd.ExecuteScalar();
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddPayment:{ex.Message}");
                return -1;
            }
        }

        public bool UpdatePayment(PaymentModel payment)
        {
            if (!ValidatePayment(payment) || payment.PaymentId <= 0) return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    UPDATE Payments SET
                        PaidByUserId = @paidByUserId,
                        SessionId = @sessionId,
                        TransactionRef = @transactionRef,
                        ReceiptNumber = @receiptNumber,
                        Amount = @amount,
                        PaymentDate = @paymentDate,
                        PaymentMethod = @paymentMethod,
                        Status = @status,
                        UpdatedBy = @updatedBy,
                        Notes = @notes,
                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                    WHERE PaymentId = @paymentId";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPayment(cmd, payment);
                cmd.Parameters.AddWithValue("@paymentId", payment.PaymentId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdatePayment({payment.PaymentId}):{ex.Message}");
                return false;
            }
        }

        public bool DeletePayment(int paymentId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM Payments WHERE PaymentId = @paymentId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@paymentId", paymentId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeletePayment({paymentId}):{ex.Message}");
                return false;
            }
        }

        public bool IsPaymentExists(int paymentId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM Payments WHERE PaymentId = @paymentId LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@paymentId", paymentId);
                return cmd.ExecuteScalar() != null;
            }
            catch { return false; }
        }

        public bool IsPaymentExistsBySessionId(int sessionId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM Payments WHERE SessionId = @sessionId LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                return cmd.ExecuteScalar() != null;
            }
            catch { return false; }
        }

        // ─── WRITE (Async) ───
        public async Task<int> AddPaymentAsync(PaymentModel payment, CancellationToken ct = default)
        {
            if (!ValidatePayment(payment)) return -1;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    INSERT INTO Payments
                        (PaidByUserId, SessionId, TransactionRef, ReceiptNumber,
                         Amount, PaymentDate, PaymentMethod, Status,
                         CreatedBy, UpdatedBy, Notes)
                    VALUES
                        (@paidByUserId, @sessionId, @transactionRef, @receiptNumber,
                         @amount, @paymentDate, @paymentMethod, @status,
                         @createdBy, @updatedBy, @notes);
                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPayment(cmd, payment);
                var result = await cmd.ExecuteScalarAsync(ct);
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (OperationCanceledException) { return -1; }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddPaymentAsync:{ex.Message}");
                return -1;
            }
        }

        public async Task<bool> UpdatePaymentAsync(PaymentModel payment, CancellationToken ct = default)
        {
            if (!ValidatePayment(payment) || payment.PaymentId <= 0) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    UPDATE Payments SET
                        PaidByUserId = @paidByUserId,
                        SessionId = @sessionId,
                        TransactionRef = @transactionRef,
                        ReceiptNumber = @receiptNumber,
                        Amount = @amount,
                        PaymentDate = @paymentDate,
                        PaymentMethod = @paymentMethod,
                        Status = @status,
                        UpdatedBy = @updatedBy,
                        Notes = @notes,
                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                    WHERE PaymentId = @paymentId";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPayment(cmd, payment);
                cmd.Parameters.AddWithValue("@paymentId", payment.PaymentId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdatePaymentAsync({payment.PaymentId}):{ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeletePaymentAsync(int paymentId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM Payments WHERE PaymentId = @paymentId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@paymentId", paymentId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeletePaymentAsync({paymentId}):{ex.Message}");
                return false;
            }
        }

        public async Task<bool> IsPaymentExistsAsync(int paymentId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM Payments WHERE PaymentId = @paymentId LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@paymentId", paymentId);
                return await cmd.ExecuteScalarAsync(ct) != null;
            }
            catch { return false; }
        }

        public async Task<bool> IsPaymentExistsBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM Payments WHERE SessionId = @sessionId LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                return await cmd.ExecuteScalarAsync(ct) != null;
            }
            catch { return false; }
        }


        // ─── دوال مساعدة للخصومات والمبالغ ───

        public decimal GetSessionTotalAmount(int sessionId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COALESCE(NetAmount, 0) FROM Sessions WHERE Id = @sessionId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                var result = cmd.ExecuteScalar();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetSessionTotalAmount({sessionId}): {ex.Message}");
                return 0;
            }
        }

        public bool UpdateSessionDiscount(int sessionId, decimal discountAmount, string reason, int userId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
            UPDATE Sessions
            SET DiscountAmount = @discount,
                UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
            WHERE Id = @sessionId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@discount", discountAmount);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateSessionDiscount({sessionId}): {ex.Message}");
                return false;
            }
        }

        // ─── Async ───

        public async Task<decimal> GetSessionTotalAmountAsync(int sessionId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT COALESCE(NetAmount, 0) FROM Sessions WHERE Id = @sessionId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                var result = await cmd.ExecuteScalarAsync(ct);
                return Convert.ToDecimal(result ?? 0);
            }
            catch (OperationCanceledException) { return 0; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetSessionTotalAmountAsync({sessionId}): {ex.Message}");
                return 0;
            }
        }

        public async Task<bool> UpdateSessionDiscountAsync(int sessionId, decimal discountAmount, string reason, int userId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    UPDATE Sessions
                                    SET DiscountAmount = @discount,
                                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                                    WHERE Id = @sessionId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@discount", discountAmount);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateSessionDiscountAsync({sessionId}): {ex.Message}");
                return false;
            }
        }



        // ─── PRIVATE HELPERS ───

        private static bool ValidatePayment(PaymentModel p)
        {
            if (p == null) return false;
            if (p.PaidByUserId <= 0) return false;
            if (p.SessionId <= 0) return false;
            if (p.Amount <= 0) return false;
            if (string.IsNullOrWhiteSpace(p.PaymentMethod)) return false;
            return true;
        }

        private static PaymentModel MapPayment(DbDataReader r) => new()
        {
            PaymentId = r.GetInt32(r.GetOrdinal("PaymentId")),
            PaidByUserId = r.GetInt32(r.GetOrdinal("PaidByUserId")),
            SessionId = r.GetInt32(r.GetOrdinal("SessionId")),
            TransactionRef = r.IsDBNull(r.GetOrdinal("TransactionRef")) ? null : r.GetString(r.GetOrdinal("TransactionRef")),
            ReceiptNumber = r.IsDBNull(r.GetOrdinal("ReceiptNumber")) ? null : r.GetString(r.GetOrdinal("ReceiptNumber")),
            Amount = r.GetDecimal(r.GetOrdinal("Amount")),
            PaymentDate = DateTime.Parse(r.GetString(r.GetOrdinal("PaymentDate"))),
            PaymentMethod = r.GetString(r.GetOrdinal("PaymentMethod")),
            Status = r.GetString(r.GetOrdinal("Status")),
            CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))),
            UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt"))),
            CreatedBy = r.IsDBNull(r.GetOrdinal("CreatedBy")) ? null : r.GetInt32(r.GetOrdinal("CreatedBy")),
            UpdatedBy = r.IsDBNull(r.GetOrdinal("UpdatedBy")) ? null : r.GetInt32(r.GetOrdinal("UpdatedBy")),
            Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? null : r.GetString(r.GetOrdinal("Notes"))
        };

        private static void BindPayment(SQLiteCommand cmd, PaymentModel p)
        {
            cmd.Parameters.AddWithValue("@paidByUserId", p.PaidByUserId);
            cmd.Parameters.AddWithValue("@sessionId", p.SessionId);
            cmd.Parameters.AddWithValue("@transactionRef", (object?)p.TransactionRef ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@receiptNumber", (object?)p.ReceiptNumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@amount", p.Amount);
            cmd.Parameters.AddWithValue("@paymentDate", p.PaymentDate.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@paymentMethod", p.PaymentMethod.Trim());
            cmd.Parameters.AddWithValue("@status", p.Status ?? "Pending");
            cmd.Parameters.AddWithValue("@createdBy", (object?)p.CreatedBy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@updatedBy", (object?)p.UpdatedBy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@notes", (object?)p.Notes ?? DBNull.Value);
        }
    }
}