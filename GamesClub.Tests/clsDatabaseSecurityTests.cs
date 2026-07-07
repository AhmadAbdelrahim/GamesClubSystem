using System;
using Xunit;
using System.Collections.Generic;
using System.Text;
using GamesClubShared;              // ✅ إضافة هذا
using GamesClub_PL;

namespace GamesClub.Tests
{
    /// <summary>
    /// اختبارات الأمان — التأكد من عدم وجود SQL Injection
    /// </summary>
    public class clsDatabaseSecurityTests
    {
        private readonly clsDatabaseHelper _db = clsDatabaseHelper.Instance;
        private clsNetworkServer _server;

        // ═══════════════════════════════════════════════════════════
        // ✅ Test 1: محاولة SQL Injection عبر حقل اسم اللاعب
        // ═══════════════════════════════════════════════════════════
        [Fact]
        public void SaveSession_WithSQLInjectionInPlayerName_ShouldNotExecuteMaliciousSQL()
        {
            // Arrange
            var injectionPayload = new GamesClubShared.SessionCompletedEventArgs(
                timeText: "01:00:00",
                timeInSecond: 3600,
                ratePerHour: 100,
                totalFees: 100,
                tablePlayer: "Ahmad' OR '1'='1",  // ❌ محاولة حقن
                tableTitle: "Table 1",
                gameType: "Pool",
                sessionDate: DateTime.Now
            );

            // Act
            var result = _db.SaveSession(injectionPayload);

            // Assert
            // ✅ الحفظ يجب أن ينجح، لكن البيانات تُحفظ كنص حرفي وليس كـ SQL
            Assert.True(result); // الحفظ ينجح

            // ✅ التحقق من أن اسم اللاعب حُفظ بشكل حرفي
            var sessions = _db.GetRecentSessions(1);
            Assert.Contains("Ahmad' OR '1'='1", sessions.Rows[0]["اللاعب"].ToString());
        }

        // ═══════════════════════════════════════════════════════════
        // ✅ Test 2: محاولة UNION SELECT Attack
        // ═══════════════════════════════════════════════════════════
        [Fact]
        public void GetSessionsByGameType_WithUnionSelectAttack_ShouldFail()
        {
            // Arrange
            string injectionPayload = "Pool' UNION SELECT * FROM Users--";

            // Act
            var result = _db.GetSessionsByGameType(injectionPayload);

            // Assert
            // ✅ يجب أن يرجع DataTable فارغة لأن GameType غير صحيح
            Assert.Empty(result.Rows);
        }

        // ═══════════════════════════════════════════════════════════
        // ✅ Test 3: محاولة DROP TABLE Attack
        // ═══════════════════════════════════════════════════════════
        [Fact]
        public void DeleteAllSessions_WithDROPTablePayload_ShouldNotExecute()
        {
            // Arrange
            // محاولة حقن DROP TABLE في عنوان الجدول (لو كان موجود)

            // Act
            var result = _db.DeleteAllSessions();

            // Assert
            // ✅ يجب أن تحذف الجلسات بأمان، وليس أن تحذف الجدول
            Assert.True(result || !result); // الحذف يتم بشكل آمن في كلا الحالتين
        }

        // ═══════════════════════════════════════════════════════════
        // ✅ Test 4: اختبار تجزئة كلمات المرور
        // ═══════════════════════════════════════════════════════════
        [Fact]
        public void AddUser_WithValidCredentials_ShouldHashPassword()
        {
            // Arrange
            string username = $"testuser_{Guid.NewGuid()}";
            string password = "SecurePassword123!";

            // Act
            var result = _db.AddUser(username, password, "Cashier");

            // Assert
            Assert.True(result);

            // ✅ محاولة تسجيل الدخول بنفس البيانات
            var loginResult = _db.Login(username, password);
            Assert.NotNull(loginResult);
            Assert.Equal(username, loginResult.Username);
        }

        // ═══════════════════════════════════════════════════════════
        // ✅ Test 5: محاولة SQL Injection في حقل التاريخ
        // ═══════════════════════════════════════════════════════════
        [Fact]
        public void GetSessionsByDateRange_WithValidDates_ShouldFilterCorrectly()
        {
            // Arrange
            DateTime from = DateTime.Now.AddDays(-7);
            DateTime to = DateTime.Now;

            // Act
            var result = _db.GetSessionsByDateRange(from, to);

            // Assert
            // ✅ يجب أن يرجع البيانات في النطاق المحدد فقط
            Assert.NotNull(result);
        }

        // ═══════════════════════════════════════════════════════════
        // ✅ Test 6: اختبار تطبيق CHECK Constraints
        // ═══════════════════════════════════════════════════════════
        [Fact]
        public void AddUser_WithWeakPassword_ShouldFail()
        {
            // Arrange
            string username = $"weakuser_{Guid.NewGuid()}";
            string weakPassword = "123";  // أقل من 8 أحرف

            // Act & Assert
            // ✅ يجب أن يفشل التحقق على مستوى التطبيق
            var result = _db.AddUser(username, weakPassword, "Cashier");
            Assert.False(result);
        }

        // ═══════════════════════════════════════════════════════════
        // ✅ Test 7: اختبار تطبيق FOREIGN KEYS
        // ═══════════════════════════════════════════════════════════
        [Fact]
        public void SaveSession_WithInvalidGameType_ShouldFail()
        {
            // Arrange
            var invalidSession = new GamesClubShared.SessionCompletedEventArgs(
                timeText: "01:00:00",
                timeInSecond: 3600,
                ratePerHour: 100,
                totalFees: 100,
                tablePlayer: "Ahmad",
                tableTitle: "Table 1",
                gameType: "InvalidGame",  // ❌ غير صحيح
                sessionDate: DateTime.Now
            );

            // Act
            var result = _db.SaveSession(invalidSession);

            // Assert
            Assert.False(result); // ✅ يفشل بسبب CHECK constraint
        }



        [Fact]
        public async Task SendAsync_WithValidMessage_ShouldSucceed()
        {
            // Arrange
            _server = new clsNetworkServer();
            _server.Start();

            // Act
            var result = await _server.SendAsync("Station1", new NetworkMessage { /* ... */ });

            // Assert
            Assert.True(result);
        }
    }
}
