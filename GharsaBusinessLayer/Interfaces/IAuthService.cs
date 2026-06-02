using GharsaBusinessLayer.Services;

namespace Gharsah_project_API.Interfaces
{
    public interface IAuthService
    {
        Task<Respnse_Login_DTO> LoginAsync(string username, string password);
    }
}
