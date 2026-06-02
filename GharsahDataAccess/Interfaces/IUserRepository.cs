using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess.Interfaces
{
    public interface IUserRepository
    {
        Task<UserDTO> GetUserByUsernameAndPasswordAsync(string username, string password);

        int LogLoginAttempt(string username, string ip, bool success, string? reason = null);
    }

}
