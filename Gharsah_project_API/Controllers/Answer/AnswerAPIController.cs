using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.Answer
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswerAPIController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllAnswers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<AnswerDTO>> GetAllAnswers()
        {
            List<AnswerDTO> answersList = clsAnswers.GetAllAnswers();
            if (answersList.Count == 0)
            {
                return NotFound("No answers found.");
            }
            return Ok(answersList);
        }

        [HttpPost("Add", Name = "AddAnswer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddAnswer(AnswerDTO answer)
        {
            var clsAnswer = new clsAnswers(answer);
            if (clsAnswer.Save())
            {
                return CreatedAtAction(nameof(GetAllAnswers), new { answerId = clsAnswer.AnswerID }, clsAnswer.ADTO);
            }
            return BadRequest("Failed to add answer.");
        }

        [HttpPut("Update", Name = "UpdateAnswer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdateAnswer(AnswerDTO answer)
        {
            var clsAnswer = new clsAnswers(answer, clsAnswers.enMode.Update);
            if (clsAnswer.Save())
            {
                return Ok("Answer updated successfully.");
            }
            return BadRequest("Failed to update answer.");
        }
        // Answers API Controller
        [HttpDelete("Delete/{answerID}", Name = "DeleteAnswer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteAnswer(int answerID)
        {
            if (clsAnswers.Delete_Answer(answerID))
            {
                return Ok("Answer deleted successfully.");
            }
            return NotFound("Answer not found.");
        }
    }
}
