using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using GamesClubShared;

namespace GamesClub_DataAL
{
    public sealed class USERS_DA : DbUtilities
    {
        /// <summary>
        /// إنشاء جدول المستخدمين
        /// </summary>
        public void InitUsersDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS Users (                                     
                                        UserId      INTEGER PRIMARY KEY AUTOINCREMENT,
                                        Username    TEXT    NOT NULL UNIQUE,
                                        Password    TEXT    NOT NULL,  -- SHA256 Hashed
                                        FullName    TEXT    NOT NULL,
                                        Email       TEXT    UNIQUE,
                                        PhoneNumber TEXT,
                                        Role        TEXT    NOT NULL DEFAULT 'Cashier',  -- 'Admin' | 'Cashier' | 'Manager'
                                        IsActive    INTEGER NOT NULL DEFAULT 1,  -- 0 = Inactive, 1 = Active
                                        LastLoginAt TEXT,
                                        CreatedAt   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        UpdatedAt   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        CreatedBy   INTEGER,  -- FK to Users.Id
                                        UpdatedBy   INTEGER   -- FK to Users.Id
                                    );                    
                             
                                    CREATE INDEX IF NOT EXISTS idx_users_username ON Users(Username);
                                    CREATE INDEX IF NOT EXISTS idx_users_email ON Users(Email);
                                    CREATE INDEX IF NOT EXISTS idx_users_active ON Users(IsActive);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ Users table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing users table: {ex.Message}");
                throw;
            }
        }

        // ══════════════════════════════════════════
        // READ
        // ══════════════════════════════════════════
        /// <summary>
        /// جلب مستخدم بالـ ID — يرجع null إن لم يوجد
        /// ✅ بديل دالة الـ 15 ref
        /// </summary>

        public UserModel? GetUserById(int userId)
        {
            try
            {
                using var conn = OpenConnection();
                // ✅ أعمدة صريحة بدل SELECT *
                const string sql = @" SELECT  
                                        UserId,
                                        Username,
                                        Password,
                                        FullName,
                                        Email,
                                        PhoneNumber,
                                        Role,
                                        IsActive,
                                        LastLoginAt,
                                        CreatedAt,
                                        UpdatedAt,
                                        CreatedBy,
                                        UpdatedBy  
                                    FROM    USERS
                                    WHERE   UserId = @UserId
                                    LIMIT   1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                using var reader = cmd.ExecuteReader();

                return reader.Read() ? MapUser(reader) : null;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ GetUserById({userId}): {ex.Message}");
                return null;
            }
        }

        public static bool GetUserByID(int UserId, ref string Username, ref string Password, ref string FullName, ref string Email, ref string PhoneNumber, ref string Role, ref bool IsActive, ref DateTime LastLoginAt, ref DateTime CreatedAt, ref DateTime UpdatedAt, ref int CreatedBy, ref int UpdatedBy)
        {
            bool IsFound = false;
            try
            {
                using var conn = DbUtilities.OpenConnection();
                const string sql = @" SELECT * FROM USERS WHERE UserId = @UserId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Username = (string)reader["Username"];
                    Password = (string)reader["Password"];
                    FullName = (string)reader["FullName"];
                    Email = (string)reader["Email"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    Role = (string)reader["Role"];
                    IsActive = (bool)reader["IsActive"];
                    LastLoginAt = (DateTime)reader["LastLoginAt"];
                    CreatedAt = (DateTime)reader["CreatedAt"];
                    UpdatedAt = (DateTime)reader["UpdatedAt"];
                    CreatedBy = (int)reader["CreatedBy"];
                    UpdatedBy = (int)reader["UpdatedBy"];

                    IsFound = true;
                }
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting User by ID: {ex.Message}");
                IsFound = false;
            }
            return IsFound;
        }

        /// <summary>
        /// جلب لاعب بالاسم
        /// </summary>
        public UserModel? GetUserByUsername(string Username)
        {
            if (string.IsNullOrWhiteSpace(Username)) return null;
            try
            {
                using var conn = OpenConnection();
                const string sql = @" SELECT
                                        UserId, Username, Password, FullName, Email,
                                        PhoneNumber, Role, IsActive, LastLoginAt, CreatedAt,
                                        UpdatedAt, CreatedBy, UpdatedBy
                                    FROM    Users
                                    WHERE   Username = @Username
                                    LIMIT   1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", Username.Trim());
                using var reader = cmd.ExecuteReader();

                return reader.Read() ? MapUser(reader) : null;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting User by username: {ex.Message}");
                return null;
            }
        }

        public static bool GetUserByUsername(string Username, ref int UserId, ref string Password, ref string FullName, ref string Email, ref string PhoneNumber, ref string Role, ref bool IsActive, ref DateTime LastLoginAt, ref DateTime CreatedAt, ref DateTime UpdatedAt, ref int CreatedBy, ref int UpdatedBy)
        {
            bool IsFound = false;
            try
            {
                using var conn = DbUtilities.OpenConnection();
                const string sql = @" SELECT * FROM Users WHERE Username = @Username";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", Username);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    UserId = (int)reader["UserId"];
                    Username = (string)reader["Username"];
                    Password = (string)reader["Password"];
                    FullName = (string)reader["FullName"];
                    Email = (string)reader["Email"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    Role = (string)reader["Role"];
                    IsActive = (bool)reader["IsActive"];
                    LastLoginAt = (DateTime)reader["LastLoginAt"];
                    CreatedAt = (DateTime)reader["CreatedAt"];
                    UpdatedAt = (DateTime)reader["UpdatedAt"];
                    CreatedBy = (int)reader["CreatedBy"];
                    UpdatedBy = (int)reader["UpdatedBy"];
                    IsFound = true;                
                }
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting User by username: {ex.Message}");
                IsFound = false;
            }
            return IsFound;
        }

        /// <summary>
        /// إضافة مستخدم جديد - متزامن — محمي من SQL Injection
        /// </summary>
        public static int AddNewUser(string Username, string Password, string FullName, string Email, string PhoneNumber, string Role, bool IsActive, DateTime LastLoginAt, DateTime CreatedAt, DateTime UpdatedAt, int CreatedBy, int UpdatedBy)
        {
            //if (!ValidateUserInput(username, password))
            //    return -1;
            int UserID = -1;
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    INSERT INTO Users (Username, Password, FullName, Email,
                                        PhoneNumber, Role, IsActive, LastLoginAt, CreatedAt,
                                        UpdatedAt, CreatedBy, UpdatedBy)
                                    VALUES (@Username, @Password, @FullName, @Email,
                                        @PhoneNumber, @Role, @IsActive, @LastLoginAt, @CreatedAt,
                                        @UpdatedAt, @CreatedBy, @UpdatedBy)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", Username.Trim());
                cmd.Parameters.AddWithValue("@Password", HashPassword(Password));
                cmd.Parameters.AddWithValue("@FullName", FullName);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@Role", Role);
                cmd.Parameters.AddWithValue("@IsActive", IsActive);
                cmd.Parameters.AddWithValue("@LastLoginAt", LastLoginAt);
                cmd.Parameters.AddWithValue("@CreatedAt", CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy);

                object Result = cmd.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    UserID = insertedID;
                }

                return UserID;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting User by username: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// إضافة مستخدم جديد (غير متزامن) ⭐
        /// </summary>
        public async Task<bool> AddNewUserAsync(string Username, string Password, string FullName, string Email, string PhoneNumber, string Role, bool IsActive, DateTime LastLoginAt, DateTime CreatedAt, DateTime UpdatedAt, int CreatedBy, int UpdatedBy)
        {
            //if (!ValidateUserInput(username, password))
            //    return false;

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    INSERT INTO Users (Username, Password, FullName, Email,
                                        PhoneNumber, Role, IsActive, LastLoginAt, CreatedAt,
                                        UpdatedAt, CreatedBy, UpdatedBy)
                                    VALUES (@Username, @Password, @FullName, @Email,
                                        @PhoneNumber, @Role, @IsActive, @LastLoginAt, @CreatedAt,
                                        @UpdatedAt, @CreatedBy, @UpdatedBy)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", Username.Trim());
                cmd.Parameters.AddWithValue("@Password", HashPassword(Password));
                cmd.Parameters.AddWithValue("@FullName", FullName);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@Role", Role ?? "Cashier");
                cmd.Parameters.AddWithValue("@IsActive", IsActive);
                cmd.Parameters.AddWithValue("@LastLoginAt", LastLoginAt);
                cmd.Parameters.AddWithValue("@CreatedAt", CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting User by username: {ex.Message}");
                return false;
            }
        }

        public static bool UpdateUser(int UserID, string Username, string Password, string FullName, string Email, string PhoneNumber, string Role, bool IsActive, DateTime LastLoginAt, DateTime CreatedAt, DateTime UpdatedAt, int CreatedBy, int UpdatedBy)
        {          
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
                                        CreatedAt = @CreatedAt,
                                        UpdatedAt = @UpdatedAt,
                                        CreatedBy = @CreatedBy,
                                        UpdatedBy = @UpdatedBy
                                    WHERE UserID = @UserID";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@Username", Username.Trim());
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@FullName", FullName);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@Role", Role);
                cmd.Parameters.AddWithValue("@IsActive", IsActive);
                cmd.Parameters.AddWithValue("@LastLoginAt", LastLoginAt);
                cmd.Parameters.AddWithValue("@CreatedAt", CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error updating player: {ex.Message}");
                return false;
            }
        }

        public static bool DeleteUser(int UserID)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM Users WHERE UserId = @UserId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", UserID);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ DeleteUser({UserID}): {ex.Message}");
                return false;
            }
        }

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = OpenConnection();
                const string sql = @" SELECT 
                                        UserId,
                                        Username,
                                        Password,
                                        FullName,
                                        Email,
                                        PhoneNumber,
                                        Role,
                                        IsActive,
                                        LastLoginAt,
                                        CreatedAt,
                                        UpdatedAt,
                                        CreatedBy,
                                        UpdatedBy,
                                        CASE IsActive WHEN 1 THEN 'Active'  
                                        ELSE 'Inactive'
                                        END AS Status
                                    FROM Users
                                    ORDER BY UserId";
                using SQLiteCommand Command = new SQLiteCommand(sql, conn);
                using SQLiteDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows) // إذا كان فيه بيانات
                {
                    dt.Load(Reader); // DataTable حملهم في الـ 
                }
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting all Users: {ex.Message}");
                return new DataTable();
            }
        }

        // ══════════════════════════════════════════
        // EXISTS
        // ══════════════════════════════════════════

        public static bool IsUserExists(int UserId)
        {
            bool Isfound = false;
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT found = 1 FROM Users WHERE UserId = @UserId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                using var Reader = cmd.ExecuteReader();
                Isfound = Reader.HasRows;
                return Isfound;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error checking if user exists: {ex.Message}");
                return false;
            }
        }

        public static bool IsUserExists(string Username)
        {
            bool Isfound = false;
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT found = 1 FROM Users WHERE Username = @Username";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", Username.Trim());
                using var Reader = cmd.ExecuteReader();
                Isfound = Reader.HasRows;
                return Isfound;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error checking if user exists: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// فحص وجود مستخدمين
        /// </summary>
        public bool HasAnyUser()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COUNT(*) FROM Users";
                using var cmd = new SQLiteCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// تجزئة كلمة المرور — SHA256 مع Salt
        /// ✅ آمنة من Brute Force
        /// </summary>
        private static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty");

            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password + "GamesClub_Salt_2026");
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }

        // ✅ دالة مساعدة للتحقق من بيانات المستخدم
        private static bool ValidateUserInput(string username, string password)
        {
            return !string.IsNullOrWhiteSpace(username) && username.Length >= 3 &&
                   !string.IsNullOrWhiteSpace(password) && password.Length >= 8;
        }      

       
        /// <summary>
        /// جلب جميع المستخدمين (متزامن)
        /// </summary>
        public DataTable GetAllUsers1()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT Username AS 'User', Role,
                                           CASE IsActive WHEN 1 THEN 'Active'
                                                         ELSE 'Disabled' END AS 'Status',
                                           CreatedAt AS 'Created'
                                    FROM   Users
                                    ORDER BY Id";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting all users: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// جلب جميع المستخدمين (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetAllUsersAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT Username AS 'User', Role,
                                           CASE IsActive WHEN 1 THEN 'Active'
                                                         ELSE 'Disabled' END AS 'Status',
                                           CreatedAt AS 'Created'
                                    FROM   Users
                                    ORDER BY Id";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting all users: {ex.Message}");
                return new DataTable();
            }
        }

        // ══════════════════════════════════════════
        // Private Helpers
        // ══════════════════════════════════════════

        // ✅ SQL في مكان واحد
        private static string UsersSql() => @"
                                                SELECT  UserId, Username, Role, IsActive,
                                                        CreatedAt, UpdatedAt, Notes,
                                                        CASE IsActive
                                                            WHEN 1 THEN 'Active'
                                                            ELSE        'Disabled'
                                                        END AS Status
                                                FROM    Users
                                                ORDER BY Username";   // ✅ بالاسم أفضل من الـ ID للعرض
        // ✅ Mapping في مكان واحد — لو تغيّر عمود تعدّل هنا فقط
        private static UserModel MapUser(SQLiteDataReader r) => new()
        {          
            UserId = r.GetInt32(r.GetOrdinal("UserId")),
            Username = r.GetString(r.GetOrdinal("Username")),
            Password = r.GetString(r.GetOrdinal("Password")),
            FullName = r.GetString(r.GetOrdinal("FullName")),
            Email = r.GetString(r.GetOrdinal("Email")),
            PhoneNumber = r.GetString(r.GetOrdinal("PhoneNumber")),
            Role = r.GetString(r.GetOrdinal("Role")),
            IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
            LastLoginAt = DateTime.Parse(r.GetString(r.GetOrdinal("LastLoginAt"))),
            CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))),
            UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt"))),
            CreatedBy = r.GetInt32(r.GetOrdinal("CreatedBy")),
            UpdatedBy = r.GetInt32(r.GetOrdinal("UpdatedBy")),
        };

        // ✅ Parameters في مكان واحد — مشترك بين Add و Update
        private static void BindUser(SQLiteCommand cmd, UserModel u)
        {
            cmd.Parameters.AddWithValue("@username", u.Username.Trim());
            cmd.Parameters.AddWithValue("@role", u.Role.Trim());
            cmd.Parameters.AddWithValue("@active", u.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@createdAt", u.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@updatedAt", u.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
        }
          

        // ✅ Helper مشترك لكل EXISTS check
        private static bool ExecScalarBool(string sql, Action<SQLiteCommand> bind)
        {
            try
            {
                using var conn = OpenConnection();
                using var cmd = new SQLiteCommand(sql, conn);
                bind(cmd);
                return cmd.ExecuteScalar() is not null;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ ExecScalarBool: {ex.Message}");
                return false;
            }
        }

        // ✅ Validation مركزي
        private static bool ValidateUser(UserModel u)
        {
            if (u is null) return false;
            if (string.IsNullOrWhiteSpace(u.Username)) return false;
            if (u.Username.Length > 100) return false;            
            return true;
        }
    }
}
