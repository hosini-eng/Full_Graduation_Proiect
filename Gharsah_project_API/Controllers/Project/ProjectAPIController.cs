using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.Project
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectAPIController : ControllerBase
    {


        [HttpGet("All", Name = "GetAllProjects")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProjectDTO>> GetAllProjects()
        {
            var projectsList = clsProjects.GetAllProjects();
            if (projectsList.Count == 0)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(projectsList);
        }


        [HttpGet("AllAcceptable", Name = "GetAllAcceptableProjects")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProjectDTO>> GetAllAcceptableProjects()
        {
            var projectsList = clsProjects.GetAllAcceptableProjects();
            if (projectsList.Count == 0)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(projectsList);
        }

        [HttpGet("AllNotAcceptable", Name = "GetAllNotAcceptableProjects")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProjectDTO>> GetAllNotAcceptableProjects()
        {
            var projectsList = clsProjects.GetAllNotAcceptableProjects();
            if (projectsList.Count == 0)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(projectsList);
        }




        //[HttpGet("AllFundingsByFarmerID/{farmerid}", Name = "GetFundingsByFarmerID")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public ActionResult<IEnumerable<FundingData.FundingRequestDto>> GetFundingsByFarmerID(int farmerid)
        //{
        //    var projectsList = clsFunding.GetFundingsByfarmerid(farmerid);
        //    if (projectsList.Count == 0)
        //    {
        //        return NotFound("No Projects Found!");
        //    }
        //    return Ok(projectsList);
        //}




        [HttpGet("AllByFarmerID/{farmerid}", Name = "GetProjectsByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProjectDTO>> GetProjectsByID(int farmerid)
        {
            var project = clsProjects.GetProjectsByID(farmerid);
            if (project == null)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(project);
        }


        [HttpGet("ByProjetID/{projectid}", Name = "GetProjectsByProID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProjectDTO> GetProjectsByProID(int projectid)
        {
            var project = clsProjects.GetProjectsByProID(projectid);
            if (project == null)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(project);
        }

        [HttpGet("GetfirstProjectByfarmerID/{farmerid}", Name = "GetfirstProjectsByfarID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProjectDTO> GetfirstProjectsByfarID(int farmerid)
        {
            var project = clsProjects.GetFirstProjectsByfarmerID(farmerid);
            if (project == null)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(project);
        }

        [HttpGet("GetCoveragePercentage/{projectid}", Name = "CoveragePercentageByProject")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<decimal> CoveragePercentageByProject(int projectid)
        {
            var Percentage = clsProjects.CoveragePercentageByProject(projectid);
            if (Percentage == null)
            {
                return NotFound("No Projects Found!");
            }
            return Ok(Percentage);
        }
        [HttpGet("CheckAcceptable/{projectid}", Name = "CheckAcceptableByProject")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<object> CheckAcceptableByProject(int projectid)
        {
            bool? isAcceptable = clsProjects.CheckAcceptablePro(projectid);

            if (isAcceptable == null)
            {
                return Ok(new { status = "Pending", message = "المشروع قيد المراجعة" });
            }
            else if (isAcceptable == true)
            {
                return Ok(new { status = "Accepted", message = "تم قبول المشروع" });
            }
            else // false
            {
                return Ok(new { status = "Rejected", message = "تم رفض المشروع" });
            }
        }

        [HttpPut("UpdateAcceptable/{projectid}/{is_accept}", Name = "UpdateAcceptProject")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<bool>UpdateAcceptProject(int projectid,bool is_accept)
        {
            // استدعاء الدالة C# التي تحدثنا عنها سابقًا
            bool isAcceptable = clsProjects.UpdateAccept(projectid, is_accept);

            if (!isAcceptable)
            {
                //return NotFound($"Project {projectid} is not acceptable or not found.");
                return Ok(new { exists = false });
            }

            return Ok(isAcceptable); // ترجع true إذا Acceptable = 1
        }

        [HttpPut("UpdateAssignSupervisor/{projectid}/{supid}", Name = "UpdateAssignSupervisorToProject")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<bool> UpdateAssignSupervisorToProject(int projectid, int supid)
        {
            // استدعاء الدالة C# التي تحدثنا عنها سابقًا
            bool isAcceptable = clsProjects.UpdateAssignSupervisorToProject(projectid, supid);

            if (!isAcceptable)
            {
                //return NotFound($"Project {projectid} is not acceptable or not found.");
                return Ok(new { exists = false });
            }

            return Ok(isAcceptable); // ترجع true إذا Acceptable = 1
        }

        [HttpPut("UpdateProjectStatus/{projectid}/{status}", Name = "UpdateProjectStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<bool> UpdateProjectStatus(int projectid, string status)
        {
            // استدعاء الدالة C# التي تحدثنا عنها سابقًا
            bool isAcceptable = clsProjects.UpdateProjectStatus(projectid, status);

            if (!isAcceptable)
            {
                return NotFound($"Project {projectid} is not updated or not found.");
                //return Ok(new { exists = false });
            }

            return Ok(isAcceptable); // ترجع true إذا Acceptable = 1
        }

        [HttpPost("Add", Name = "AddProject")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<int> AddProject(ProjectDTO project)
        {
            var business = new clsProjects(project);
            if (business.Save())
            {
                return Ok(business.PDTO.ProjectID);
            }
            return BadRequest("Failed to add project.");
        }


        [HttpPut("Update", Name = "UpdateProject")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdateProject(ProjectDTO project)
        {

            if (project.ProjectID < 1 || project == null || string.IsNullOrEmpty(project.Description))
            {
                return BadRequest("Invalid Person data.");
            }

            var business = new clsProjects(project, clsProjects.enMode.Update);

            if(business == null)
            {
                return NotFound($"Person with ID {project.ProjectID} not found.");
            }

            if (business.Save())
            {
                return Ok("Project updated successfully.");
            }
            return BadRequest("Failed to update project.");
        }

        [HttpDelete("Delete/{projectID}", Name = "DeleteProject")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteProject(int projectID)
        {
            if (clsProjects.DeleteProject(projectID))
            {
                return Ok("Project deleted successfully.");
            }
            return NotFound("Project not found.");
        }


        [HttpPost("PsotImage")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UploadImage(IFormFile imagefile ,int projectID)
        {
            if (imagefile == null || imagefile.Length == 0)
            {
                return BadRequest("no file upload");
            }

            var upload_directory = @"C:\MyUploads\ProjectsImage";

            var filename = Guid.NewGuid().ToString() + Path.GetExtension(imagefile.FileName);
            var filepath = Path.Combine(upload_directory, filename);

            if (!Directory.Exists(upload_directory))
            {
                Directory.CreateDirectory(upload_directory);
            }

            using (var stream = new FileStream(filepath, FileMode.Create))
            {
                await imagefile.CopyToAsync(stream);
            }
            if (clsProjects.UpdateImagePath(projectID, filename))
            {
                return Ok(new { filename });

            }

            return BadRequest("Failed to add project Image");

        }

        // Endpoint to retrieve image from the server
        [HttpGet("GetImage/{fileName}")]
        public IActionResult GetImage(string fileName)
        {
            // Directory where files are stored
            var uploadDirectory = @"C:\MyUploads\ProjectsImage";
            var filePath = Path.Combine(uploadDirectory, fileName);

            // Check if the file exists
            if (!System.IO.File.Exists(filePath))
                return NotFound("Image not found.");

            // Open the image file for reading
            var image = System.IO.File.OpenRead(filePath);
            var mimeType = GetMimeType(filePath);

            // Return the file with the correct MIME type
            return File(image, mimeType);
        }

        // Helper method to get the MIME type based on file extension
        /*
         This code defines a  method called GetMimeType that takes a file path as a parameter 
         and returns the corresponding MIME type as a string. 
         MIME types are used to indicate the nature and format of a file, 
         especially in web contexts where you need to specify the type of content you're sending, 
         like images, text, etc.

        MIME type stands for Multipurpose Internet Mail Extensions type. 
        It's a standard way to indicate the nature and format of a file or content. 
        MIME types are used to tell browsers, email clients, and 
        other software about the type of data they're handling, so they can process it correctly.
         */
        private string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream",
            };
        }

        [HttpPost("PsotDocument")]
        //[Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddProjectDocument(IFormFile file, [FromForm] int projectID, [FromForm] string documentType)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("no file upload");
            }

            var upload_directory = @"C:\MyUploads\ProjectDocument";

            var filename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filepath = Path.Combine(upload_directory, filename);

            if (!Directory.Exists(upload_directory))
            {
                Directory.CreateDirectory(upload_directory);
            }

            using (var stream = new FileStream(filepath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            
            if(clsProjects.AddProjectDocument(projectID, documentType, filename))
            {
                return Ok(new { filename });

            }

            return BadRequest("Failed to add ProjectDocument");

        }
        [HttpGet("GetProjectDocuments/{projectId}")]
        public IActionResult GetProjectDocuments(int projectId)
        {
            // 1- جلب قائمة الملفات من قاعدة البيانات
            var fileNames = clsProjects.get_document_projectbybId(projectId);

            if (fileNames == null || fileNames.Count == 0)
                return NotFound("No files found for this project.");

            // 2- مكان التخزين
            var uploadDirectory = @"C:\MyUploads\ProjectDocument";

            // 3- إنشاء ZIP داخل الذاكرة
            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new System.IO.Compression.ZipArchive(memoryStream, System.IO.Compression.ZipArchiveMode.Create, true))
                {
                    foreach (var fileName in fileNames)
                    {
                        var filePath = Path.Combine(uploadDirectory, fileName);
                        if (System.IO.File.Exists(filePath))
                        {
                            var entry = archive.CreateEntry(fileName, System.IO.Compression.CompressionLevel.Fastest);
                            using (var entryStream = entry.Open())
                            using (var fileStream = System.IO.File.OpenRead(filePath))
                            {
                                fileStream.CopyTo(entryStream);
                            }
                        }
                    }
                }

                return File(memoryStream.ToArray(), "application/zip", $"Project_{projectId}_Documents.zip");
            }
        }
        [HttpGet("GetProjectDocumentsBase64/{projectId}")]
        public IActionResult GetProjectDocumentsBase64(int projectId)
        {
            try
            {
                // استدعاء الدالة اللي تجيب أسماء الملفات من DB
                var files = clsProjects.get_document_projectbybId(projectId);

                var uploadDirectory = @"C:\MyUploads\ProjectDocument";
                var result = new List<object>();

                foreach (var fileName in files)
                {
                    var filePath = Path.Combine(uploadDirectory, fileName);

                    if (System.IO.File.Exists(filePath))
                    {
                        // قراءة الملف كـ bytes
                        var fileBytes = System.IO.File.ReadAllBytes(filePath);
                        var base64 = Convert.ToBase64String(fileBytes);

                        // إضافة النتيجة
                        result.Add(new
                        {
                            FileName = fileName,
                            Content = base64
                        });
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Error: {ex.Message}");
            }
        }
        [HttpGet("GetProjectDocumentsURL/{projectId}")]
        public async Task <IActionResult> GetProjectDocumentsURL(int projectId)
        {
            try
            {
                // استدعاء الدالة اللي تجيب أسماء الملفات من DB
                var files = clsProjects.get_document_projectbybId(projectId);

                var uploadDirectory = @"C:\MyUploads\ProjectDocument";
                var result = new List<object>();

                foreach (var fileName in files)
                {
                    var filePath = Path.Combine(uploadDirectory, fileName);

                    if (System.IO.File.Exists(filePath))
                    {
                        // قراءة الملف كـ bytes
                        //var fileBytes = System.IO.File.ReadAllBytes(filePath);
                        //var base64 = Convert.ToBase64String(fileBytes);

                        // إضافة النتيجة
                        result.Add(new
                        {
                            FileName = filePath
                            //Content = base64
                        });
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Error: {ex.Message}");
            }
        }

        [HttpGet("GetDocumectProject/{fileName}")]
        public IActionResult GetDocumentProject(string fileName)
        {
            // Directory where files are stored
            var uploadDirectory = @"C:\MyUploads\ProjectsImage";
            var filePath = Path.Combine(uploadDirectory, fileName);

            // Check if the file exists
            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found.");

            // Open the image file for reading
            var image = System.IO.File.OpenRead(filePath);
            var mimeType = GetMimeType(filePath);

            // Return the file with the correct MIME type
            return File(image, mimeType);
        }

    }
}
