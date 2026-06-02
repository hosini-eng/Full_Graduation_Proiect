using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.People
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvestorsAPIController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllInvestors")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<InvestorDTO>> GetAllInvestors()
        {
            List<InvestorDTO> InvestorsList = InvestorBusiness.GetAllInvestors();
            if (InvestorsList.Count == 0)
            {
                return NotFound("No Investors Found!");
            }
            return Ok(InvestorsList);
        }
        [HttpGet("GetInvestorBy/{investorID}", Name = "GetInvestorByID")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<InvestorDTO> GetInvestorByID(int investorID)
        {
            InvestorDTO Investors = InvestorBusiness.GetInvestorByID(investorID);
            if (Investors == null)
            {
                return NotFound("No Investors Found!");
            }
            return Ok(Investors);
        }
        [HttpGet("GetInvestorByPersonID/{personid}", Name = "GetInvestorByPersonID")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<InvestorBankDTO> GetInvestorByPersonID(int personid)
        {
            InvestorBankDTO Investors = InvestorBusiness.GetInvestorByPersonID(personid);
            if (Investors == null)
            {
                return NotFound("No Investors Found!");
            }
            return Ok(Investors);
        }
    }
}
