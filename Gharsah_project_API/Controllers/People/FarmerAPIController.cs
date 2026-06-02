using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.People
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerAPIController : ControllerBase
    {


        [HttpGet("All", Name = "GetAllFarmers")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<FarmerDTO>> GetAllFarmers()
        {
            List<FarmerDTO> FarmersList = FarmerBusiness.GetAllFarmers();
            if (FarmersList.Count == 0)
            {
                return NotFound("No Farmers Found!");
            }
            return Ok(FarmersList);
        }
        [HttpGet("GetFarmer/{farmerid}", Name = "GetFarmerByID")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<FarmerDTO> GetFarmerByID(int farmerid)
        {
            FarmerDTO Farmer = FarmerBusiness.GetFarmerByID(farmerid);
            if (Farmer == null)
            {
                return NotFound("No Farmers Found!");
            }
            return Ok(Farmer);
        }
        [HttpGet("GetFarmerBypersonid/{personid}", Name = "GetFarmerByPersonID")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<FarmerDTO> GetFarmerByPersonID(int personid)
        {
            FarmerDTO person = FarmerBusiness.GetFarmerBypersonID(personid);
            if (person == null)
            {
                return NotFound("No Farmers Found!");
            }
            return Ok(person);
        }
    }
}
