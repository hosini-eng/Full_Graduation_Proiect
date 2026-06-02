using Gharsah_project_API.Interfaces;
using GharsahDataAccess;
using GharsahDataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;


namespace GharsaBusinessLayer.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public AuthService(IUserRepository userRepository, ITokenService tokenService,IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _httpContextAccessor = httpContextAccessor;
        }
        
//✅ عرض آخر 10 محاولات دخول لكل مستخدم.

//🚫 حظر المستخدم مؤقتًا بعد عدد من المحاولات الفاشلة.

//🔔 إرسال تنبيه عند تسجيل دخول من IP جديد أو من دولة مختلفة.

//📦 تسجيل الدخول إلى ملف نصي باستخدام مكتبات مثل Serilog أو NLog (مفيد جدًا للمراقبة والـ debugging).

        //public List<LoginLogDTO>
        public async Task<Respnse_Login_DTO> LoginAsync(string username, string password)
        {
            var user = await _userRepository.GetUserByUsernameAndPasswordAsync(username, password);

            // الحصول على IP (من HttpContext) ستتم في Controller وترسل إلى LoginAsync
            var ip = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            //string ip = "11";

            if (user == null)
            {
                _userRepository.LogLoginAttempt(username, ip, false, "Invalid username or password");
                return null;
            }

            _userRepository.LogLoginAttempt(user.UserName, ip, true);
            return _tokenService.GenerateToken(user);
        }

        //public UserDTO GetUser(string username, string password)
        //{
        //    var user = _userRepository.GetUserByUsernameAndPasswordAsync(username,password);
        //    if (user == null)
        //        return null;

        //    return user;
        //}
    }

}
