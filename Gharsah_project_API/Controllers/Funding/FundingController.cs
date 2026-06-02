using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.Funding
{
    [Route("api/[controller]")]
    [ApiController]
    public class FundingController : ControllerBase
    {

        [HttpGet("AllFundings", Name = "GetFundings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<FundingData.FundingRequestDto>> GetFundings()
        {
            var projectsList = clsFunding.GetFundings();
            if (projectsList.Count == 0)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(projectsList);
        }

        [HttpGet("AllFundingBy/{farmerid}/{status}", Name = "GetFundingByfarmerID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<FundingData.FundingRequestDto>> GetFundingByfarmerID(int farmerid,string status)
        {
            var projectsList = clsFunding.GetFundingsByfarmerid(farmerid, status);
            if (projectsList.Count == 0)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(projectsList);
        }
        [HttpGet("AllFundingByinvestorid/{investorid}", Name = "GetFundingByinvestorID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<FundingData.FundingRequestDto>> GetFundingByinvestorID(int investorid)
        {
            var projectsList = clsFunding.GetFundingsByinvestorid(investorid);
            if (projectsList.Count == 0)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(projectsList);
        }

        [HttpGet("UpdateFundingBy/{farmerid}/{Statue}", Name = "UpdateFunding")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<bool> UpdateFunding(int farmerid, string Statue)
        {
            bool is_updateed= clsFunding.UpdateStatueFunding(farmerid, Statue);
            if(is_updateed)
            {
                return Ok(true);
            }
            return BadRequest();
        }


        [HttpPost("Add", Name = "AddFunding")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<int> AddFunding(FundingData.FundingRequestDto funding )
        {
            var business = new clsFunding(funding);
            if (business.Save())
            {
                return Ok(business.ODTO.FundingRequestID);
            }
            return BadRequest("Failed to add funding.");
        }

    }
}
