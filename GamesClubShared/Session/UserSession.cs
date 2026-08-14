using GamesClubShared.Models;
using System;
using System.Windows.Forms; // لاستخدام MessageBox

namespace GamesClubShared.Session
{
    /// <summary>
    /// يدير جلسة المستخدم الحالية (Current User)
    /// مسؤول فقط عن تخزين واسترجاع المستخدم المسجل دخوله
    /// </summary>
    public static class UserSession
    {
        private static UserModel? _currentUser;

        public static UserModel? CurrentUser => _currentUser;

        public static bool IsLoggedIn() => _currentUser != null;

        public static void Login(UserModel user)
        {
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
        }

        public static void Logout()
        {
            _currentUser = null;
        }

        // دوال التحقق من الصلاحيات (خالية من أي UI)
        public static bool IsCurrentUserAdmin()
        {
            return _currentUser?.IsAdmin == true;
        }

        public static bool IsCurrentUserCashier()
        {
            return _currentUser?.IsCashier == true;
        }

        public static bool HasRole(string role)
        {
            return _currentUser?.Role == role;
        }

        // دوال الصلاحيات
        public static string? GetUserRole()
        {
            return CurrentUser?.Role;
        }

        public static bool HasPermission(string requiredRole)
        {
            if (string.IsNullOrWhiteSpace(requiredRole)) return false;
            var currentRole = GetUserRole();
            if (string.IsNullOrEmpty(currentRole)) return false;

            // إذا كان المستخدم Admin، له كل الصلاحيات
            if (currentRole == "Admin") return true;

            // وإلا تحقق من المطابقة التامة
            return currentRole.Equals(requiredRole, StringComparison.OrdinalIgnoreCase);
        }

        // دوال التحقق من الصلاحيات (مع رسائل خطأ)
        public static bool RequireAdmin()
        {
            if (IsCurrentUserAdmin()) return true;
            MessageBox.Show("تم رفض الوصول! للمسؤولين فقط.", "غير مصرح به",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        public static bool RequireLogin()
        {
            if (IsLoggedIn()) return true;
            MessageBox.Show("يرجى تسجيل الدخول أولاً.", "غير مسجل الدخول",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}