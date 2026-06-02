using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.Question
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionAPIController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllQuestions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<QuestionDTO>> GetAllQuestions()
        {
            var questionsList = clsQuestions.GetAllQuestions();
            if (questionsList.Count == 0)
            {
                return NotFound("No Questions Found!");
            }
            return Ok(questionsList);
        }


        [HttpPost("Add", Name = "AddQuestion")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<int> AddQuestion(QuestionDTO question)
        {
            var business = new clsQuestions(question);
            if (business.Save())
            {
                return Ok(business.QDTO.QuestionID);
            }
            return BadRequest("Failed to add question.");
        }


        [HttpPut("Update", Name = "UpdateQuestion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdateQuestion(QuestionDTO question)
        {
            var business = new clsQuestions(question, clsQuestions.enMode.Update);
            if (business.Save())
            {
                return Ok("Question updated successfully.");
            }
            return BadRequest("Failed to update question.");
        }


        [HttpDelete("Delete/{QuestionID}", Name = "DeleteQuestion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteQuestion(int QuestionID)
        {
            if (clsQuestions.DeleteQuestion(QuestionID))
            {
                return Ok("Question deleted successfully.");
            }
            return NotFound("Question not found.");
        }
    }
}
