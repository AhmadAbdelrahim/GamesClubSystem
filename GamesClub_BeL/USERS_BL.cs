
using GamesClub_DataAL;
using System.Data;

namespace GamesClub_BeL
{
    public class USERS_BL
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode mode = enMode.AddNew;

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

        public USERS_BL()
        {
            this.UserId = -1;
            this.Username = "";
            this.Password = "";
            this.FullName = "";
            this.Email = "";
            this.PhoneNumber = "";
            this.Role = "";
            this.IsActive = true;
            this.LastLoginAt = DateTime.Now;
            this.CreatedAt = DateTime.Now;
            this.UpdatedAt = DateTime.Now;
            this.CreatedBy = -1;
            this.UpdatedBy = -1;

            mode = enMode.AddNew;
        }

        private USERS_BL(int userId, string username, string password, string fullName, string email, string phoneNumber, string role, bool isActive, DateTime lastLoginAt, DateTime createdAt, DateTime updatedAt, int createdBy, int updatedBy)
        {
            this.UserId = userId;
            this.Username = username;
            this.Password = password;
            this.FullName = fullName;
            this.Email = email;
            this.PhoneNumber = phoneNumber;
            this.Role = role;
            this.IsActive = isActive;
            this.LastLoginAt = lastLoginAt;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.CreatedBy = createdBy;
            this.UpdatedBy = updatedBy;

            mode = enMode.Update;
        }

        public static USERS_BL Find(int userId)
        {
            string username = ""; string password = ""; string fullName = ""; string email = ""; string phoneNumber = ""; string role = ""; bool isActive = true; DateTime lastLoginAt = DateTime.Now; DateTime createdAt = DateTime.Now; DateTime updatedAt = DateTime.Now; int createdBy = -1; int updatedBy = -1;

            bool found = USERS_DA.GetUserByID(userId, ref username, ref password, ref fullName, ref email, ref phoneNumber, ref role, ref isActive, ref lastLoginAt, ref createdAt, ref updatedAt, ref createdBy, ref updatedBy);
            if (found)
            {
                return new USERS_BL(userId, username, password, fullName, email, phoneNumber, role, isActive, lastLoginAt, createdAt, updatedAt, createdBy, updatedBy);
            }
            else
            {
                return null;
            }
        }

        public static USERS_BL Find(string username)
        {
            int userId = -1; string password = ""; string fullName = ""; string email = ""; string phoneNumber = ""; string role = ""; bool isActive = true; DateTime lastLoginAt = DateTime.Now; DateTime createdAt = DateTime.Now; DateTime updatedAt = DateTime.Now; int createdBy = -1; int updatedBy = -1;

            bool found = USERS_DA.GetUserByUsername(username, ref userId, ref password, ref fullName, ref email, ref phoneNumber, ref role, ref isActive, ref lastLoginAt, ref createdAt, ref updatedAt, ref createdBy, ref updatedBy);
            if (found)
            {
                return new USERS_BL(userId, username, password, fullName, email, phoneNumber, role, isActive, lastLoginAt, createdAt, updatedAt, createdBy, updatedBy);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewUser()
        {
            this.UserId = USERS_DA.AddNewUser(this.Username, this.Password, this.FullName, this.Email, this.PhoneNumber, this.Role, this.IsActive, this.LastLoginAt, this.CreatedAt, this.UpdatedAt, this.CreatedBy, this.UpdatedBy);

            return this.UserId != -1;
        }

        private bool _UpdateUser()
        {
            return USERS_DA.UpdateUser(this.UserId, this.Username, this.Password, this.FullName, this.Email, this.PhoneNumber, this.Role, this.IsActive, this.LastLoginAt, this.CreatedAt, this.UpdatedAt, this.CreatedBy, this.UpdatedBy);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewUser())
                        {
                            mode = enMode.Update; // Change mode to Update after successful addition
                            return true;
                        }
                        else
                        {
                            return false; // Addition failed
                        }
                    }
                case enMode.Update:
                    return _UpdateUser();
            }
            return false; // Default return if mode is not recognized
        }

        public static bool DeleteUser(int userId)
        {
            return USERS_DA.DeleteUser(userId);
        }

        public static DataTable GetAllUsers()
        {
            return USERS_DA.GetAllUsers();
        }

        public static bool IsUserExists(int userId)
        {
            return USERS_DA.IsUserExists(userId);
        }

        public static bool IsUserExists(string username)
        {
            return USERS_DA.IsUserExists(username);
        }

    }
}
