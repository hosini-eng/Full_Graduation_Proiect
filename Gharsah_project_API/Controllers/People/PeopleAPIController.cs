using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Pkcs;

namespace Gharsah_project_API.Controllers.People
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleAPIController : ControllerBase
    {
        [HttpGet("test")]
        public string GetName()
        {

            return "mohmmed";
        }



        [HttpGet("CheckPhone/{phone}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<bool> CheckPhone(string phone)
        {
            bool is_exists = clsPeople.Is_PhoneNo_Unique(phone);
            if (is_exists)
            {
                return Ok(is_exists);

            }
            else
            {
                return Ok(is_exists);
            }
                return BadRequest();
        }



        [HttpGet("AllCities", Name = "GetAllCities")] // Marks request method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<CitiesDTO>> GetAllCities()
        {
            List<CitiesDTO> CitiesList = clsPeople.GetAllCities();

            // التحقق من وجود بيانات
            if (CitiesList.Count == 0)
            {
                return NotFound("No Cities Found!");
            }

            // إرجاع البيانات مع حالة 200 OK
            return Ok(CitiesList);
        }



        [HttpGet("Allroles", Name = "GetAllroles")] // Marks request method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<RoleDTO>> GetAllroles()
        {
            List<RoleDTO> rolesList = clsPeople.GetAllRoles();

            // التحقق من وجود بيانات
            if (rolesList.Count == 0)
            {
                return NotFound("No Cities Found!");
            }

            // إرجاع البيانات مع حالة 200 OK
            return Ok(rolesList);
        }


 

        [HttpGet("All", Name = "GetAllPeople")] // Marks request method to respond to HTTP GET requests.
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<PeopleDTO>> GetAllPeople()
        {
            // استدعاء بيانات الأشخاص باستخدام PeopleData
            List<PeopleDTO> peopleList = clsPeople.GetAllPeople();

            // التحقق من وجود بيانات
            if (peopleList.Count == 0)
            {
                return NotFound("No People Found!");
            }

            // إرجاع البيانات مع حالة 200 OK
            return Ok(peopleList);
        }

        [HttpGet("GetPersonByID{PersonID}", Name = "GetPersonByID")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PeopleDTO> GetPersonByID(int PersonID)
        {
            if(PersonID < 0)
            {
                return BadRequest($"Not Accepted ID {PersonID}");
            }


            clsPeople Person =clsPeople.Find(PersonID);

            return Ok(Person.PDTO);
        }

        [HttpPost("Add")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult AddPerson( AddPersonRequest request)
        {

            if(request== null || string.IsNullOrEmpty(request.FirstName))
            {
                return BadRequest("Invalid Person Data");
            }

            clsPeople person = new clsPeople(new AddPersonRequest(request.FirstName,
                    request.SecondName,
                    request.ThirdName,
                    request.LastName,
                    request.DateOfBirth,
                    request.Gender,
                    request.PhoneNumber,
                    request.Email,
                    request.Address,
                    request.ImagePath,
                    request.CityID,
                    request.Role,
                    request.FarmSize,
                    request.CropType,
                    request.BusinessName,
                    request.InvestmentAmount));

            person.Save();

            int PersonID = person.PersonID;

            //we return the DTO only not the full person object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.
            //return CreatedAtRoute("GetPersonByID", new { PersonID = PersonID }, request);

            return Ok(new { PersonID });
        }

        [HttpPut("{PersonID}", Name = "UpdatePerson")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<AddPersonRequest> UpdatePerson(int PersonID, AddPersonRequest updatedPerson)
        {
            if (PersonID < 1 || updatedPerson == null || string.IsNullOrEmpty(updatedPerson.FirstName))
            {
                return BadRequest("Invalid Person data.");
            }



            clsPeople person = clsPeople.Find(PersonID);



            if (person == null)
            {
                return NotFound($"Person with ID {PersonID} not found.");
            }


            person.FirstName = updatedPerson.FirstName;
            person.SecondName = updatedPerson.SecondName;
            person.ThirdName = updatedPerson.ThirdName;
            person.LastName= updatedPerson.LastName;
            person.DateOfBirth = updatedPerson.DateOfBirth;
            person.Gender = updatedPerson.Gender;
            person.PhoneNumber = updatedPerson.PhoneNumber;
            person.Email = updatedPerson.Email;
            person.Address = updatedPerson.Address;
            person.CityID = updatedPerson.CityID;
            person.Role= updatedPerson.Role;
            person.ImagePath = updatedPerson.ImagePath; 
            person.FarmSize = updatedPerson.FarmSize;
            person.CropType = updatedPerson.CropType;
            person.BusinessName = updatedPerson.BusinessName;
            person.InvestmentAmount = updatedPerson.InvestmentAmount;

           if( person.Save(PersonID))
            {
                //we return the DTO not the full Person object.
                return Ok(person.PDTO);
            }

            return BadRequest("not save Person data.");

        }

        [HttpDelete("{id}/{Role}", Name = "DeletePerson")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]   
        public ActionResult DeletePerson(int id,string Role)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

           
            if (clsPeople.DeletePerson(id, Role))

                return Ok($"Person with ID {id} has been deleted.");
            else
                return NotFound($"Person with ID {id} not found. no rows deleted!");
        }


        [HttpPost("PsotImage")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UploadImage(IFormFile imagefile , int personID)
        {
            if(imagefile == null || imagefile.Length ==0)
            {
                return BadRequest("no file upload");
            }

            var upload_directory = @"C:\MyUploads";

            var filename = Guid.NewGuid().ToString() + Path.GetExtension(imagefile.FileName);
            var filepath = Path.Combine(upload_directory, filename);

            if(! Directory.Exists(upload_directory))
            {
                Directory.CreateDirectory(upload_directory);
            }

            using(var stream = new FileStream(filepath,FileMode.Create))
            {
                await imagefile.CopyToAsync(stream);
            }

            return Ok(new { filepath });
        

        }


    }
}
