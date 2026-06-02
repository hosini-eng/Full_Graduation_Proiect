using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.People
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupervisroAPIController : ControllerBase
    {

        [HttpGet("AllSupervisor", Name = "GetAllSupervisor")] // Marks request method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<SupervisorDTO>> GetAllCities()
        {
            List<SupervisorDTO> CitiesList = clsSupervisor.GetAllSuperVisor();

            // التحقق من وجود بيانات
            if (CitiesList.Count == 0)
            {
                return NotFound("No Supervisor Found!");
            }

            // إرجاع البيانات مع حالة 200 OK
            return Ok(CitiesList);
        }
    }
}
