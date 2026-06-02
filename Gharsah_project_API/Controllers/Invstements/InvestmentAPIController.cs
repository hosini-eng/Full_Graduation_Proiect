using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.Invstements
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvestmentAPIController : ControllerBase
    {

        [HttpPost("Add", Name = "AddInvestemnt")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<int> AddInvestemnt(InvestmentsDTO investDTO)
        {
            var business = new clsInvestemnt(investDTO);
            if (business.Save())
            {
                return Ok(business.IDTO.InvestmentID);
            }
            return BadRequest("Failed to add Investemnt.");
        }
    }
}
