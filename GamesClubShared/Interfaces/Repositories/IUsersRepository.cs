using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using GamesClubShared.Models;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IUsersRepository
    {
        UserModel? GetUserById(int userId);

        Task<UserModel?> GetUserByIdAsync(int userId);

        UserModel? GetUserByUsername(string username);

        Task<UserModel?> GetUserByUsernameAsync(string username);

        int AddNewUser(UserModel user);

        Task<int> AddNewUserAsync(UserModel user);

        bool UpdateUser(UserModel user);

        Task<bool> UpdateUserAsync(UserModel user);

        bool DeleteUser(int userId);

        Task<bool> DeleteUserAsync(int userId);

        bool HasAnyUser();

        Task<bool> HasAnyUserAsync();
            
        bool IsUserExists(int userId);

        bool IsUserExists(string username);

        bool ResetPassword(string username, string newPassword);

        DataTable GetAllUsers();

        Task<UserModel?> LoginAsync(string username, string password);
    }
}
