using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class ProjectDTO
    {
        public int ProjectID { get; set; }
        public int FarmerID { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? AmountNeeded { get; set; }
        public string? Location { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? FarmSize { get; set; }
        public string? CropType { get; set; }
        //public bool Acceptable { get; set; }/;
        public bool? Acceptable { get; set; } 
        //      readonly  //public bool Acceptable => false;
        //صيغة مختصرة expression-bodied:              public bool Acceptable { get => false; set { } }
        public string FundingType { get; set; }
        public DateTime? EndDate {  get; set; }
        public string? ImagePath { get; set; }

        public ProjectDTO(
            int projectID, int farmerID, string? title, string? description,
            decimal? amountNeeded, string? location, string? status,
            DateTime? createdAt, string? farmSize, string? cropType, bool? acceptable, string fundingType, DateTime? endDate,string imagepeth)
        {
            ProjectID = projectID;
            FarmerID = farmerID;
            Title = title;
            Description = description;
            AmountNeeded = amountNeeded;
            Location = location;
            Status = status;
            CreatedAt = createdAt;
            FarmSize = farmSize;
            CropType = cropType;
            Acceptable = acceptable;
            FundingType = fundingType;
            EndDate = endDate;
            ImagePath= imagepeth;
        }

        public ProjectDTO() { }

        public ProjectDTO(int projectID,
          string? title, string? description,
         decimal? amountNeeded, string? location, string? status)
        {
            ProjectID = projectID;
            Title = title;
            Description = description;
            AmountNeeded = amountNeeded;
            Location = location;
            Status = status;
        }
          
        public ProjectDTO(int projectID,
           string? title, string? description,
          decimal? amountNeeded, string? location, string? status, bool? acceptable, string fundtype,DateTime? enddate, string? imagepeth)
        {
            ProjectID = projectID;
            Title = title;
            Description = description;
            AmountNeeded = amountNeeded;
            Location = location;
            Status = status;
            Acceptable = acceptable;
            FundingType = fundtype;
            EndDate = enddate;
            ImagePath = imagepeth;
        }
        public ProjectDTO(string title, string? description,
         decimal? amountNeeded, string? location, string? status)
        {
            Title = title;
            Description = description;
            AmountNeeded = amountNeeded;
            Location = location;
            Status = status;
           
        }
    }
    //public class FundingRequestDto
    //{
    //    public int FundingRequestID { get; set; } // يمكن تجاهله عند الإدخال لأنه تلقائي
    //    public int ProjectID { get; set; }
    //    public int InvestorID { get; set; }
    //    public decimal Amount { get; set; }
    //    public DateTime? RequestDate { get; set; } // يمكن تركه فارغًا ليأخذ القيمة الافتراضية
    //    public string Status { get; set; } = "pending"; // افتراضي
    //    pub   lic DateTime? DecisionDate { get; set; }
    //    public string Notes { get; set; }
    //}


    public static class ProjectData
        {
        //static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        private static readonly string _connectionString;

        static ProjectData()
        {
            _connectionString = utili.Get_conn_string();

        }



        public static List<ProjectDTO> GetAllProjects()
            {
                var projectsList = new List<ProjectDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_GetAllProjects]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                projectsList.Add(new ProjectDTO(
                                    reader.GetInt32(reader.GetOrdinal("ProjectID")),
                                    reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                    reader.GetString(reader.GetOrdinal("Title")),
                                    reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                    reader.IsDBNull(reader.GetOrdinal("AmountNeeded")) ? null : reader.GetDecimal(reader.GetOrdinal("AmountNeeded")),
                                    reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                    reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status")),
                                    reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                    reader.IsDBNull(reader.GetOrdinal("FarmSize")) ? null : reader.GetString(reader.GetOrdinal("FarmSize")),
                                    reader.IsDBNull(reader.GetOrdinal("CropType")) ? null : reader.GetString(reader.GetOrdinal("CropType")),
                                    reader.GetBoolean(reader.GetOrdinal("Acceptable")),
                                    reader.GetString(reader.GetOrdinal("FundingType")),
                                    reader.IsDBNull(reader.GetOrdinal("EndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                    reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString(reader.GetOrdinal("ImagePath"))

                                ));
                            }
                        }
                    }
                }

                return projectsList;
            }
        public static List<ProjectDTO> GetAllAcceptableProjects()
        {
            var projectsList = new List<ProjectDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_GetAllAcceptableProjects]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            projectsList.Add(new ProjectDTO(
                                reader.GetInt32(reader.GetOrdinal("ProjectID")),
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.GetString(reader.GetOrdinal("Title")),
                                reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                reader.IsDBNull(reader.GetOrdinal("AmountNeeded")) ? null : reader.GetDecimal(reader.GetOrdinal("AmountNeeded")),
                                reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("FarmSize")) ? null : reader.GetString(reader.GetOrdinal("FarmSize")),
                                reader.IsDBNull(reader.GetOrdinal("CropType")) ? null : reader.GetString(reader.GetOrdinal("CropType")),
                                reader.GetBoolean(reader.GetOrdinal("Acceptable")),
                                reader.GetString(reader.GetOrdinal("FundingType")),
                                reader.IsDBNull(reader.GetOrdinal("EndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString(reader.GetOrdinal("ImagePath"))

                            ));
                        }
                    }
                }
            }

            return projectsList;
        }
        public static List<ProjectDTO> GetAllNotAcceptableProjects()
        {
            var projectsList = new List<ProjectDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_GetAllNotAcceptableProjects]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            projectsList.Add(new ProjectDTO(
                                reader.GetInt32(reader.GetOrdinal("ProjectID")),
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.GetString(reader.GetOrdinal("Title")),
                                reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                reader.IsDBNull(reader.GetOrdinal("AmountNeeded")) ? null : reader.GetDecimal(reader.GetOrdinal("AmountNeeded")),
                                reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("FarmSize")) ? null : reader.GetString(reader.GetOrdinal("FarmSize")),
                                reader.IsDBNull(reader.GetOrdinal("CropType")) ? null : reader.GetString(reader.GetOrdinal("CropType")),
                                 //reader.GetBoolean(reader.GetOrdinal("Acceptable")),
                                 reader.IsDBNull(reader.GetOrdinal("Acceptable")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("Acceptable")),
                                reader.GetString(reader.GetOrdinal("FundingType")),
                                reader.IsDBNull(reader.GetOrdinal("EndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString(reader.GetOrdinal("ImagePath"))

                            ));
                        }
                    }
                }
            }

            return projectsList;
        }
        public static List<ProjectDTO> GetProjectsByFarmerID(int farmerid)
            {
                var projectsList = new List<ProjectDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_GetProjectByFarmerID]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FarmerID", farmerid);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                projectsList.Add(new ProjectDTO(
                                    reader.GetInt32(reader.GetOrdinal("ProjectID")),
                                    reader.GetString(reader.GetOrdinal("Title")),
                                    reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                    reader.IsDBNull(reader.GetOrdinal("AmountNeeded")) ? null : reader.GetDecimal(reader.GetOrdinal("AmountNeeded")),
                                    reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                    reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status"))

                                ));
                            }
                        }
                    }
                }

                return projectsList;
            }

            public static int CreateProject(ProjectDTO project)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_CreateProject]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@FarmerID", project.FarmerID);
                        cmd.Parameters.AddWithValue("@Title", project.Title ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Description", project.Description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AmountNeeded", project.AmountNeeded);
                        cmd.Parameters.AddWithValue("@Location", project.Location ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", project.Status ?? "open");
                        cmd.Parameters.AddWithValue("@Acceptable", project.Acceptable ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FundingType", project.FundingType);
                        cmd.Parameters.AddWithValue("@EndDate", project.EndDate);


                    var outputParam = new SqlParameter("@NewProjectID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(outputParam);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        return Convert.ToInt32(outputParam.Value);
                    }
                }
            }
            public static bool UpdateProject(ProjectDTO project)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_UpdateProject]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProjectID", project.ProjectID);
                        cmd.Parameters.AddWithValue("@Title", project.Title ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Description", project.Description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AmountNeeded", project.AmountNeeded);
                        cmd.Parameters.AddWithValue("@Location", project.Location ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", project.Status ?? "open");


                        conn.Open();
                        int exec = cmd.ExecuteNonQuery();

                        if (exec > 0)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
        public static bool UpdateProjectStatus(int projectid,string status)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_UpdateProjectStatus]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProjectID", projectid);
                    cmd.Parameters.AddWithValue("@Status", status ?? "open");


                    conn.Open();
                    int exec = cmd.ExecuteNonQuery();

                    if (exec > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public static bool DeleteProject(int projectID)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_DeleteProject]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProjectID", projectID);


                        conn.Open();
                        int rowsAffected = (int)cmd.ExecuteScalar();
                        return (rowsAffected == 1);

                    }
                }
            }
            //public static List<FundingRequestDto> GetFundingRequests()
            //{
            //    var fundingRequestsList = new List<FundingRequestDto>();

            //    using (SqlConnection conn = new SqlConnection(_connectionString))
            //    {
            //        using (SqlCommand cmd = new SqlCommand("[dbo].[GetAllFundingRequests]", conn)) // أو اسم SP الذي أنشأته
            //        {
            //            cmd.CommandType = CommandType.StoredProcedure;
            //            conn.Open();

            //            using (SqlDataReader reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    fundingRequestsList.Add(new FundingRequestDto
            //                    {
            //                        FundingRequestID = reader.GetInt32(reader.GetOrdinal("FundingRequestID")),
            //                        ProjectID = reader.GetInt32(reader.GetOrdinal("ProjectID")),
            //                        InvestorID = reader.GetInt32(reader.GetOrdinal("InvestorID")),
            //                        Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
            //                        RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate")),
            //                        Status = reader.GetString(reader.GetOrdinal("Status")),
            //                        DecisionDate = reader.IsDBNull(reader.GetOrdinal("DecisionDate"))
            //                            ? (DateTime?)null
            //                            : reader.GetDateTime(reader.GetOrdinal("DecisionDate")),
            //                        Notes = reader.IsDBNull(reader.GetOrdinal("Notes"))
            //                            ? null
            //                            : reader.GetString(reader.GetOrdinal("Notes"))
            //                    });
            //                }
            //            }
            //        }
            //    }

            //    return fundingRequestsList;
            //}

            //public static List<FundingRequestDto> GetFundingRequestsByfarmerid(int farmerid)
            //{
            //    var fundingRequestsList = new List<FundingRequestDto>();

            //    using (SqlConnection conn = new SqlConnection(_connectionString))
            //    {
            //        using (SqlCommand cmd = new SqlCommand("[dbo].[GetFundingRequestsByFarmerID]", conn)) // أو اسم SP الذي أنشأته
            //        {
            //            cmd.CommandType = CommandType.StoredProcedure;
            //            cmd.Parameters.AddWithValue("@FarmerID", farmerid);
            //            conn.Open();

            //            using (SqlDataReader reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    fundingRequestsList.Add(new FundingRequestDto
            //                    {
            //                        FundingRequestID = reader.GetInt32(reader.GetOrdinal("FundingRequestID")),
            //                        ProjectID = reader.GetInt32(reader.GetOrdinal("ProjectID")),
            //                        InvestorID = reader.GetInt32(reader.GetOrdinal("InvestorID")),
            //                        Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
            //                        RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate")),
            //                        Status = reader.GetString(reader.GetOrdinal("Status")),
            //                        DecisionDate = reader.IsDBNull(reader.GetOrdinal("DecisionDate"))
            //                            ? (DateTime?)null
            //                            : reader.GetDateTime(reader.GetOrdinal("DecisionDate")),
            //                        Notes = reader.IsDBNull(reader.GetOrdinal("Notes"))
            //                            ? null
            //                            : reader.GetString(reader.GetOrdinal("Notes"))
            //                    });
            //                }
            //            }
            //        }
            //    }

            //    return fundingRequestsList;
            //}
            public static ProjectDTO GetProjectByID(int projectID)
            {
                //var projectsList = new List<ProjectDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("ProjectsSchema.SP_GetProjectByProID", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProjectID", projectID);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return (new ProjectDTO(
                                    reader.GetString(reader.GetOrdinal("Title")),
                                    reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                    reader.IsDBNull(reader.GetOrdinal("AmountNeeded")) ? null : reader.GetDecimal(reader.GetOrdinal("AmountNeeded")),
                                    reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                    reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status"))
                                ));
                            }
                        }
                    }
                }

                return null;
            }
        public static ProjectDTO GetFirstProjectByfarmerID(int farmerid)
        {
            //var projectsList = new List<ProjectDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_GetfirstProjectByfarmerID]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FarmerID", farmerid);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            //int ordAcceptable = reader.GetOrdinal("Acceptable");
                            //bool? acceptable = reader.IsDBNull(ordAcceptable) ? (bool?)null : reader.GetBoolean(ordAcceptable);
                            //acceptable, //
                            return (new ProjectDTO(
                                reader.GetInt32(reader.GetOrdinal("ProjectID")),
                                reader.GetString(reader.GetOrdinal("Title")),
                                reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                reader.IsDBNull(reader.GetOrdinal("AmountNeeded")) ? null : reader.GetDecimal(reader.GetOrdinal("AmountNeeded")),
                                reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status")),
                                reader.IsDBNull(reader.GetOrdinal("Acceptable")) ? (bool?)null :reader.GetBoolean(reader.GetOrdinal("Acceptable")),
                                reader.GetString(reader.GetOrdinal("FundingType")),
                                reader.IsDBNull(reader.GetOrdinal("EndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString(reader.GetOrdinal("ImagePath"))

                            ));
                        }
                    }
                }
            }

            return null;
        }
        public static decimal GetCoveragePercentage(int projectID)
            {

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("ProjectsSchema.SP_GetCoveragePercentage", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProjectID", projectID);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return reader.GetDecimal(reader.GetOrdinal("CoveragePercentage"));
                            }
                        }
                    }
                }

                return 0;
            }
            
        public static bool UpdateImagePathProject(int projectID, string imagePath)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[UpdateImagePathProject]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProjectID", projectID);
                        cmd.Parameters.AddWithValue("@ImagePath", imagePath);

                        conn.Open();
                        int exec = cmd.ExecuteNonQuery();

                        if (exec > 0)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }

        public static bool UpdateAcceptProject(int projectID, bool Is_Accept)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[UpdateacceptabeltyProject]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProjectID", projectID);
                    cmd.Parameters.AddWithValue("@Is_Acceot", Is_Accept);

                    conn.Open();
                    int exec = cmd.ExecuteNonQuery();

                    if (exec > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool AssignSupervisorToProject(int projectID, int supervisorID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProjectsSchema].[SP_AssignSupervisor]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // إضافة الباراميترات
                    cmd.Parameters.AddWithValue("@ProjectID", projectID);
                    cmd.Parameters.AddWithValue("@SupervisorID", supervisorID);

                    conn.Open();
                    try
                    {
                        int exec = cmd.ExecuteNonQuery();

                        if (exec > 0)
                        {
                            return true; // تم التحديث بنجاح
                        }
                    }
                    catch (SqlException ex)
                    {
                        // هنا ممكن تعمل logging للخطأ أو ترجع false
                        Console.WriteLine("Error: " + ex.Message);
                        return false;
                    }
                }
            }
            return false;
        }

        public static int AddDocumentPathProject(int projectID, string Documenttype, string filepath)
            {
            int newProDocID = 0;
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("ProjectsSchema.SP_AddProjectDocument", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProjectID", projectID);
                        cmd.Parameters.AddWithValue("@DocumentType", Documenttype);
                        cmd.Parameters.AddWithValue("@FilePath", filepath);


                    // إضافة متغير الإخراج
                    var outputParam = new SqlParameter("@NewProjectDocument", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output

                    };
                    cmd.Parameters.Add(outputParam);
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // قراءة متغير الإخراج
                    newProDocID = Convert.ToInt32(outputParam.Value);
                }
                }
                return newProDocID;
            }

        public static bool? CheckAcceptablePro(int projectID)
        {
            bool? isThere = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("ProjectsSchema.CheckAcceptableProc", conn))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProjectID", projectID);

                conn.Open();

                // ExecuteScalar سيعيد أول قيمة من SELECT في الإجراء
                var result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    isThere = Convert.ToBoolean(result);
                }
              
            }

            return isThere;
        }

        public static List<string> GetDocumentProjectByID(int projectid)
        {

            var DocumentprojectsList = new List<string>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetDocumentByProjectID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectID", projectid);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DocumentprojectsList.Add(new string(reader.GetString(reader.GetOrdinal("FilePath"))));
                        }
                    }
                }
            }

            return DocumentprojectsList;
        }


    }
}


