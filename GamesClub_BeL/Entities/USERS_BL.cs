using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System.Data;

namespace GamesClub_BeL.Entities
{
    public class USERS_BL
    {
        public enMode mode { get; private set; } = enMode.AddNew;

        // ══════════════════════════════════════
        // خصائص المستخدم
        // ══════════════════════════════════════
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }

        // التبعية المحقونة تعرف الواجهة فقط، وليس الـ DataAL
        private readonly IUsersRepository _repository;

        // ══════════════════════════════════════
        // Constructor الأساسي (إضافة جديد)
        // ══════════════════════════════════════
        public USERS_BL(IUsersRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ResetToDefault();
            mode = enMode.AddNew;
        }

        // ══════════════════════════════════════
        // Constructor الخاص (للتحديث - يُستخدم بواسطة Find)
        // ══════════════════════════════════════
        private USERS_BL(IUsersRepository repository, UserModel user) : this(repository)
        {
            this.UserId = user.UserId;
            this.Username = user.Username;
            this.Password = user.Password;
            this.FullName = user.FullName;
            this.Email = user.Email;
            this.PhoneNumber = user.PhoneNumber;
            this.Role = user.Role;
            this.IsActive = user.IsActive;
            this.LastLoginAt = user.LastLoginAt;
            this.CreatedAt = user.CreatedAt;
            this.UpdatedAt = user.UpdatedAt;
            this.CreatedBy = user.CreatedBy;
            this.UpdatedBy = user.UpdatedBy;
            this.mode = enMode.Update;
        }

        // ══════════════════════════════════════
        // دوال البحث (Find)
        // ══════════════════════════════════════
        public USERS_BL? Find(int userId)
        {
            var user = _repository.GetUserById(userId);
            return user == null ? null : new USERS_BL(_repository, user);
        }

        public USERS_BL? Find(string username)
        {
            var user = _repository.GetUserByUsername(username);
            return user == null ? null : new USERS_BL(_repository, user);
        }

        // ══════════════════════════════════════
        // دوال CRUD (تعتمد على _repository)
        // ══════════════════════════════════════
        private bool _AddNewUser()
        {
            // 1. بناء كائن UserModel من الخصائص الحالية - مرة واحدة
            var user = BuildUserModel();

            // 2. تنفيذ INSERT والحصول على الـ ID مباشرةً - استعلام واحد، لا SELECT إضافي
            int newId = _repository.AddNewUser(user);

            if (newId > 0)
            {
                UserId = newId;          // تحديث المعرف محلياً
                mode = enMode.Update;    // تغيير الوضع لتحديث
                return true;
            }
            return false;
        }

        private bool _UpdateUser()
        {
            var user = BuildUserModel(this.UserId);
            return _repository.UpdateUser(user);
        }

        public void ResetForAdd()
        {
            UserId = 0;
            mode = enMode.AddNew;
        }

        // ★ دالة Save المصححة (باستخدام Switch)
        public bool Save()
        {
            switch (mode)
            {
                case enMode.AddNew:
                    return _AddNewUser();

                case enMode.Update:
                    return _UpdateUser();

                default:
                    return false;
            }
        }

        // ══════════════════════════════════════
        // دوال الاستعلام العامة تستخدم _repository
        // ══════════════════════════════════════
        public DataTable GetAllUsers() => _repository.GetAllUsers();

        public bool DeleteUser(int userId) => _repository.DeleteUser(userId);

        public bool IsUserExists(int userId) => _repository.IsUserExists(userId);

        public bool IsUserExists(string username) => _repository.IsUserExists(username);

        public bool ResetPassword(string username, string newPassword) => _repository.ResetPassword(username, newPassword);
        // ══════════════════════════════════════
        // دوال مساعدة خاصة
        // ══════════════════════════════════════
        private void ResetToDefault()
        {
            UserId = -1;
            Username = "";
            Password = "";
            FullName = "";
            Email = "";
            PhoneNumber = "";
            Role = "";
            IsActive = true;
            LastLoginAt = DateTime.Now;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            CreatedBy = -1;
            UpdatedBy = -1;
        }

        // ★ بناء كائن UserModel (مرة واحدة عند الحفظ فقط)
        // التحميل الزائد (Overload) لتقبل UserId اختيارياً
        private UserModel BuildUserModel(int? userId = null)
        {
            return new UserModel
            {
                UserId = userId ?? this.UserId, // إذا لم يُمرر، نأخذ القيمة الحالية
                Username = this.Username,
                Password = this.Password,
                FullName = this.FullName,
                Email = this.Email,
                PhoneNumber = this.PhoneNumber,
                Role = this.Role,
                IsActive = this.IsActive,
                LastLoginAt = this.LastLoginAt,
                CreatedAt = this.CreatedAt,
                UpdatedAt = this.UpdatedAt,
                CreatedBy = this.CreatedBy,
                UpdatedBy = this.UpdatedBy
            };
        }
    }
}