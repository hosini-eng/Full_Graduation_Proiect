using GharsaBusinessLayer;
using Gharsah_project_API.Interfaces;
using GharsahDataAccess;
using GharsahDataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace Gharsah_project_API.Controllers.Login
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginAPIController : ControllerBase
    {

        private readonly IAuthService _authService;

        public LoginAPIController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        //[HttpPost("login")]
        //[Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] Login_Request request)
        {
            var token = await _authService.LoginAsync(request.Username, request.Password);

            if (token == null)
                return Unauthorized("Invalid username or password.");

            return Ok( token );
        }
        [Authorize(Roles = "admin")]
        [HttpGet("GetAllLoginLogs", Name = "GetAllLoginLogs")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<LoginLogDTO>> GetAllLoginLogs([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var logs = clsLginLogs.GetAllLoginLogs(pageNumber,pageSize); // الدالة اللي كتبناها قبل شوية

            if (logs == null || logs.Count == 0)
            {
                return NotFound("No login logs found.");
            }

            return Ok(logs);
        }

        [HttpPost("Public")]
        public IActionResult Public()
        {
            //UserDTO user =
            return Ok("tryyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyy");
        }
    }
}
