using GamesClub_DataAL.Core;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Logging;
using GamesClubShared.Models;
using GamesClubShared.Validators;
using System;
using System.Data;
using System.Data.Common; // لاستخدام DbDataReader
using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_DataAL.Repositories
{
    public sealed class USERS_DA : DbUtilities, IUsersRepository
    {
        // ══════════════════════════════════════
        // INIT
        // ══════════════════════════════════════
        public void InitUsersDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        UserId      INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username    TEXT NOT NULL UNIQUE,
                        Password    TEXT NOT NULL,
                        FullName    TEXT NOT NULL,
                        Email       TEXT UNIQUE,
                        PhoneNumber TEXT,
                        Role        TEXT NOT NULL DEFAULT 'Cashier',
                        IsActive    INTEGER NOT NULL DEFAULT 1,
                        LastLoginAt TEXT,
                        CreatedAt   TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        UpdatedAt   TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        CreatedBy   INTEGER,
                        UpdatedBy   INTEGER
                    );
                    CREATE INDEX IF NOT EXISTS idx_users_username ON Users(Username);
                    CREATE INDEX IF NOT EXISTS idx_users_email ON Users(Email);
                    CREATE INDEX IF NOT EXISTS idx_users_active ON Users(IsActive);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log("✅ Users table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error initializing users table: {ex.Message}");
                throw;
            }
        }

        // ══════════════════════════════════════
        // READ (Sync)
        // ══════════════════════════════════════
        public UserModel? GetUserById(int userId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT UserId, Username, Password, FullName, Email, PhoneNumber,
                           Role, IsActive, LastLoginAt, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy
                    FROM Users WHERE UserId = @UserId LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapUser(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetUserById({userId}): {ex.Message}");
                return null;
            }
        }

        public UserModel? GetUserByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT UserId, Username, Password, FullName, Email, PhoneNumber,
                           Role, IsActive, LastLoginAt, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy
                    FROM Users WHERE Username = @Username LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", username.Trim());
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapUser(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetUserByUsername({username}): {ex.Message}");
                return null;
            }
        }

        public DataTable GetAllUsers()
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT UserId, Username, FullName, Email, PhoneNumber, Role,
                           CASE IsActive WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status,
                           CreatedAt, UpdatedAt
                    FROM Users ORDER BY Username";
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllUsers: {ex.Message}");
                return new DataTable();
            }
        }

        // ══════════════════════════════════════
        // READ (Async) - ✅ مع try-catch + DbDataReader
        // ══════════════════════════════════════
        public async Task<UserModel?> GetUserByIdAsync(int userId)
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                    SELECT UserId, Username, Password, FullName, Email, PhoneNumber,
                           Role, IsActive, LastLoginAt, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy
                    FROM Users WHERE UserId = @UserId LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                using var reader = await cmd.ExecuteReaderAsync();
                return reader.Read() ? MapUser(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetUserByIdAsync({userId}): {ex.Message}");
                return null;
            }
        }

        public async Task<UserModel?> GetUserByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                    SELECT UserId, Username, Password, FullName, Email, PhoneNumber,
                           Role, IsActive, LastLoginAt, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy
                    FROM Users WHERE Username = @Username LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", username.Trim());
                using var reader = await cmd.ExecuteReaderAsync();
                return reader.Read() ? MapUser(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetUserByUsernameAsync({username}): {ex.Message}");
                return null;
            }
        }

        public async Task<DataTable> GetAllUsersAsync()
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                    SELECT UserId, Username, FullName, Email, PhoneNumber, Role,
                           CASE IsActive WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status,
                           CreatedAt, UpdatedAt
                    FROM Users ORDER BY Username";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync();
                dt.Load(reader); // ✅ Load مباشر بدون DataAdapter
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllUsersAsync: {ex.Message}");
                return new DataTable();
            }
        }

        // ══════════════════════════════════════
        // WRITE (Sync)
        // ══════════════════════════════════════
        public int AddNewUser(UserModel user)
        {
            if (!ValidateUser(user)) return -1;
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber,
                                       Role, IsActive, LastLoginAt, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy)
                    VALUES (@Username, @Password, @FullName, @Email, @PhoneNumber,
                            @Role, @IsActive, @LastLoginAt, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy);
                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindUser(cmd, user);
                cmd.Parameters.AddWithValue("@Password", HashPassword(user.Password));

                var result = cmd.ExecuteScalar();
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddUser: {ex.Message}");
                return -1;
            }
        }

        public bool UpdateUser(UserModel user)
        {
            if (!ValidateUser(user) || user.UserId <= 0) return false;
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    UPDATE Users
                    SET Username = @Username,
                        Password = @Password,
                        FullName = @FullName,
                        Email = @Email,
                        PhoneNumber = @PhoneNumber,
                        Role = @Role,
                        IsActive = @IsActive,
                        LastLoginAt = @LastLoginAt,
                        UpdatedAt = @UpdatedAt,
                        UpdatedBy = @UpdatedBy
                    WHERE UserId = @UserId";

                using var cmd = new SQLiteCommand(sql, conn);
                BindUser(cmd, user);
                cmd.Parameters.AddWithValue("@Password", HashPassword(user.Password));
                cmd.Parameters.AddWithValue("@UserId", user.UserId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateUser({user.UserId}): {ex.Message}");
                return false;
            }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM Users WHERE UserId = @UserId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteUser({userId}): {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // WRITE (Async)
        // ══════════════════════════════════════
        public async Task<int> AddNewUserAsync(UserModel user)
        {
            if (!ValidateUser(user)) return -1;
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                    INSERT INTO Users (Username, Password, FullName, Email, PhoneNumber,
                                       Role, IsActive, LastLoginAt, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy)
                    VALUES (@Username, @Password, @FullName, @Email, @PhoneNumber,
                            @Role, @IsActive, @LastLoginAt, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy);
                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindUser(cmd, user);
                cmd.Parameters.AddWithValue("@Password", HashPassword(user.Password));

                var result = await cmd.ExecuteScalarAsync();
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddUserAsync: {ex.Message}");
                return -1;
            }
        }

        public async Task<bool> UpdateUserAsync(UserModel user)
        {
            if (!ValidateUser(user) || user.UserId <= 0) return false;
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                    UPDATE Users
                    SET Username = @Username,
                        Password = @Password,
                        FullName = @FullName,
                        Email = @Email,
                        PhoneNumber = @PhoneNumber,
                        Role = @Role,
                        IsActive = @IsActive,
                        LastLoginAt = @LastLoginAt,
                        UpdatedAt = @UpdatedAt,
                        UpdatedBy = @UpdatedBy
                    WHERE UserId = @UserId";

                using var cmd = new SQLiteCommand(sql, conn);
                BindUser(cmd, user);
                cmd.Parameters.AddWithValue("@Password", HashPassword(user.Password));
                cmd.Parameters.AddWithValue("@UserId", user.UserId);
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateUserAsync({user.UserId}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = "DELETE FROM Users WHERE UserId = @UserId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteUserAsync({userId}): {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // EXISTS & HELPERS (Sync & Async)
        // ══════════════════════════════════════
        public bool HasAnyUser()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COUNT(*) FROM Users";
                using var cmd = new SQLiteCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ HasAnyUser: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> HasAnyUserAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = "SELECT COUNT(*) FROM Users";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ HasAnyUserAsync: {ex.Message}");
                return false;
            }
        }

        public bool IsUserExists(int userId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM Users WHERE UserId = @UserId LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                return cmd.ExecuteScalar() != null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsUserExists({userId}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> IsUserExistsAsync(int userId)
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = "SELECT 1 FROM Users WHERE UserId = @UserId LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsUserExistsAsync({userId}): {ex.Message}");
                return false;
            }
        }

        public bool IsUserExists(string username)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM Users WHERE Username = @Username LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", username.Trim());
                return cmd.ExecuteScalar() != null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsUserExists({username}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> IsUserExistsAsync(string username)
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = "SELECT 1 FROM Users WHERE Username = @Username LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", username.Trim());
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsUserExistsAsync({username}): {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// تغيير كلمة المرور لمستخدم - متزامن
        /// </summary>
        public bool ResetPassword(string username, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || newPassword.Length < 8)
                return false;

            var user = GetUserByUsername(username);
            if (user == null) return false;

            // تحديث كلمة المرور باستخدام دالة التجزئة الموجودة
            using var conn = OpenConnection();
            const string sql = "UPDATE Users SET Password = @pass, UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE Username = @user AND IsActive = 1";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pass", HashPassword(newPassword));
            cmd.Parameters.AddWithValue("@user", username.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// تغيير كلمة المرور لمستخدم - غير متزامن
        /// </summary>
        public async Task<bool> ResetPasswordAsync(string username, string newPassword, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username) || newPassword.Length < 8)
                return false;

            using var conn = await OpenConnectionAsync(ct);
            const string sql = "UPDATE Users SET Password = @pass, UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE Username = @user AND IsActive = 1";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pass", HashPassword(newPassword));
            cmd.Parameters.AddWithValue("@user", username.Trim());
            return await cmd.ExecuteNonQueryAsync(ct) > 0;
        }

        // ══════════════════════════════════════
        // LOGIN (Sync & Async)
        // ══════════════════════════════════════
        public UserModel? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            try
            {
                var user = GetUserByUsername(username);
                if (user == null) return null;

                string hashedInput = HashPassword(password);
                if (user.Password != hashedInput) return null;

                return user.IsActive ? user : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ Login({username}): {ex.Message}");
                return null;
            }
        }

        public async Task<UserModel?> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            try
            {
                var user = await GetUserByUsernameAsync(username);
                if (user == null) return null;

                string hashedInput = HashPassword(password);
                if (user.Password != hashedInput) return null;

                return user.IsActive ? user : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ LoginAsync({username}): {ex.Message}");
                return null;
            }
        }

        // ══════════════════════════════════════
        // PRIVATE HELPERS (Static - Internal)
        // ══════════════════════════════════════
        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password + "GamesClub_Salt_2026");
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }

        private static bool ValidateUser(UserModel user) => UserValidator.IsValid(user);


        // ★ التغيير الجوهري: DbDataReader بدلاً من SQLiteDataReader
        private static UserModel MapUser(DbDataReader reader) => new()
        {
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            Password = reader.GetString(reader.GetOrdinal("Password")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader.GetString(reader.GetOrdinal("Email")),
            PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? "" : reader.GetString(reader.GetOrdinal("PhoneNumber")),
            Role = reader.GetString(reader.GetOrdinal("Role")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            LastLoginAt = reader.IsDBNull(reader.GetOrdinal("LastLoginAt")) ? DateTime.Now : DateTime.Parse(reader.GetString(reader.GetOrdinal("LastLoginAt"))),
            CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
            UpdatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("UpdatedAt"))),
            CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? 0 : reader.GetInt32(reader.GetOrdinal("CreatedBy")),
            UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? 0 : reader.GetInt32(reader.GetOrdinal("UpdatedBy"))
        };

        private static void BindUser(SQLiteCommand cmd, UserModel user)
        {
            cmd.Parameters.AddWithValue("@Username", user.Username.Trim());
            cmd.Parameters.AddWithValue("@FullName", user.FullName.Trim());
            cmd.Parameters.AddWithValue("@Email", user.Email ?? "");
            cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber ?? "");
            cmd.Parameters.AddWithValue("@Role", user.Role ?? "Cashier");
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            cmd.Parameters.AddWithValue("@LastLoginAt", user.LastLoginAt.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@UpdatedAt", user.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@CreatedBy", user.CreatedBy);
            cmd.Parameters.AddWithValue("@UpdatedBy", user.UpdatedBy);
        }
    }
}