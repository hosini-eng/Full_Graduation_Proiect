using GharsaBusinessLayer.Services;
using GharsahDataAccess;

namespace Gharsah_project_API.Interfaces
{
    public interface ITokenService
    {
        Respnse_Login_DTO GenerateToken(UserDTO user);
    }

}
