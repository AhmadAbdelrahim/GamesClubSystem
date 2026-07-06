using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClubShared
{
    // ══════════════════════════════════════
    // Model للمستخدم — ملف منفصل UserModel.cs
    // ══════════════════════════════════════
    public class clsUserModel
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }

        // صلاحيات واضحة
        public bool IsAdmin => Role == "Admin";
        
        // public bool IsCashier => Role == "Cashier" || IsAdmin;
        public bool IsCashier => Role is "Cashier" or "Admin";


        // private set — لا أحد يغيره من الخارج إلا Login
        private static clsUserModel _current;
        public static clsUserModel Current
        {
            get => _current;
            private set => _current = value;
        }

        // Login يستدعي هذه الدالة فقط
        //internal static void SetCurrentUser(clsUserModel user) => _current = user
        //       ?? throw new ArgumentNullException(nameof(user));

        public static void SetCurrentUser(clsUserModel user) => _current = user
               ?? throw new ArgumentNullException(nameof(user));

        // Logout
        //internal static void Logout() => _current = null;
        public static void Logout() => _current = null;

        // Guard — نستخدمه في كل فورم يحتاج صلاحية
        public static bool RequireAdmin()
        {
            if (Current?.IsAdmin == true) return true;
            MessageBox.Show("تم رفض الوصول! للمسؤولين فقط.", "غير مصرح به",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }

        public static bool RequireLogin()
        {
            if (Current != null) return true;
            MessageBox.Show("يرجى تسجيل الدخول أولاً.", "غير مسجل الدخول",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }
    }
}
