using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.People
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuyerAPIController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllBuyers")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<BuyerDTO>> GetAllBuyers()
        {
            List<BuyerDTO> BuyersList = BuyerBusiness.GetAllBuyers();
            if (BuyersList.Count == 0)
            {
                return NotFound("No Buyers Found!");
            }
            return Ok(BuyersList);
        }
    }
}
