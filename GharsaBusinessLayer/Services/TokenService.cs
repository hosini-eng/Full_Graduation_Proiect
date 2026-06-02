using Gharsah_project_API.Interfaces;
using GharsahDataAccess;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer.Services
{
    public class Respnse_Login_DTO
    {
        public string Token {  get; set; }
        public string Role { get; set; }
        public int PersonID { get; set; }   

        public Respnse_Login_DTO(string token, string role, int personID)
        {
            this.Token = token;
            this.Role = role;
            PersonID = personID;
        }
    }
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public Respnse_Login_DTO GenerateToken(UserDTO user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.UserName),
            //new Claim(ClaimTypes.Email, user.EmailAddress),
            //new Claim(ClaimTypes.GivenName, user.GivenName),
            //new Claim(ClaimTypes., user.Surname),
            new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                _config["Jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials
            );

            //return new JwtSecurityTokenHandler().WriteToken(token);
            return new Respnse_Login_DTO(new JwtSecurityTokenHandler().WriteToken(token), user.Role,user.PersonID);
        }
    }

}
