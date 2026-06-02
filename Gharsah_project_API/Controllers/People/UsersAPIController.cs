using Azure.Core;
using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.People
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersAPIController : ControllerBase
    {

        [HttpGet("Checkusername/{username}")]
        public ActionResult<bool> Checkusername(string username)
        {
            bool exists = clsUser.Is_Username_Exists(username);
            return Ok(exists);
        }

        [HttpGet("All")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<UserDTO>> GetAllUsers()
        {
            List<UserDTO> users = clsUser.GetAllUsers();
            if (users.Count == 0)
                return NotFound("No users found.");
            return Ok(users);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult AddUser(UserDTO dto)
        {
            if (dto == null || (string.IsNullOrEmpty(dto.UserName) && string.IsNullOrEmpty(dto.Password)))
            {
                return BadRequest("Invalid Person Data");
            }

            clsUser user = new clsUser(dto);

            if (user.Save())
                return Ok(user.UDTO);
            return BadRequest("Failed to add user.");


        }


        [HttpPost("Addusers")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult SignUp(UserDTO dto)
        {
            if (dto == null && (string.IsNullOrEmpty(dto.UserName) && string.IsNullOrEmpty(dto.Password)) || dto.Role == "admin") // you can make enum fo roles
            {
                return BadRequest("Invalid Person Data");
            }

            clsUser user = new clsUser(dto);

            if (user.Save())
                return Ok(user.UDTO);
            return BadRequest("Failed to add user.");


        }
        [HttpPut("Update")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult UpdateUser(UserDTO dto)
        {
            if ( dto == null ||  (string.IsNullOrEmpty(dto.UserName) && string.IsNullOrEmpty(dto.Password)))
            {
                return BadRequest("Invalid Person Data");
            }



            //var user = new clsUser(dto, clsUser.enMode.Update);
            clsUser user = clsUser.Find(dto.UserID);

            if(user == null)
            {
                return NotFound($"User with ID {dto.UserID} not found.");
            }

            user.UserName= dto.UserName;
            user.Password= dto.Password;    
            user.IsActive=dto.IsActive;


            if (user.Save())
                return Ok("User updated successfully.");
            return BadRequest("Failed to update user.");
        }
        [HttpDelete("Delete")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePerson(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }


            if (clsUser.DeleteUser(id))

                return Ok($"user with ID {id} has been deleted.");
            else
                return NotFound($"user with ID {id} not found. no rows deleted!");
        }


    }
}
