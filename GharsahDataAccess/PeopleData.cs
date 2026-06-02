using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Data;



namespace GharsahDataAccess
{

    public class PeopleDTO
    {
        public PeopleDTO(int personId, string firstName, string secondName, string? thirdName, string? lastName,
                         DateTime dateOfBirth, byte gender, string phoneNumber, string? email, string? address,
                         string? imagePath, DateTime createdAt, DateTime editAt,int cityID)
        {
            this.PersonID = personId;
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.ThirdName = thirdName;
            this.LastName = lastName;
            this.DateOfBirth = dateOfBirth;
            this.Gender = gender;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
            this.Address = address;
            this.ImagePath = imagePath;
            this.CreatedAt = createdAt;
            this.EditAt = editAt;
            this.CityID = cityID;
        }

        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string? ThirdName { get; set; }
        public string? LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; }
        //public string? Role { get; set; }
        public string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime EditAt { get; set; }

        public int CityID { get; set; }
    }

    public class AddPersonRequest 
    {
        public AddPersonRequest( string firstName, string secondName, string? thirdName, string? lastName,
            DateTime dateOfBirth, byte gender, string phoneNumber, string? email, string? address, string? imagePath,
             int cityID ,string role , string? farmsize,string? croptype,string? businessname,decimal? investmentamount)
        {
            
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.ThirdName = thirdName;
            this.LastName = lastName;
            this.DateOfBirth = dateOfBirth;
            this.Gender = gender;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
            this.Address = address;
            this.ImagePath = imagePath;
            this.CityID= cityID;
            this.Role = role;
            this.FarmSize = farmsize;
            this.CropType = croptype;
            this.BusinessName = businessname;
            this.InvestmentAmount = investmentamount;

        }

        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string? ThirdName { get; set; }
        public string? LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; }
        //public string? Role { get; set; }
        public string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? ImagePath { get; set; }
        public int CityID { get; set; }
        public string Role { get; set; }
        public string? FarmSize { get; set; }
        public string? CropType { get; set; }
        public string? BusinessName { get; set; }
        public decimal? InvestmentAmount { get; set; }
       // public int CityID { get; set; }x
    }


    public class PeopleData
    {
        //static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        private static readonly string _connectionString;

        static PeopleData()
        {
            _connectionString = utili.Get_conn_string();

        }


        public static PeopleDTO GetPersonByID(int PersonID)
        {
            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_PersonByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PersonID",PersonID);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new PeopleDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.GetString(reader.GetOrdinal("SecondName")),
                                reader.IsDBNull(reader.GetOrdinal("ThirdName")) ? null : reader.GetString(reader.GetOrdinal("ThirdName")),
                                reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                                reader.GetByte(reader.GetOrdinal("Gender")),
                                reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                                reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                                reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString(reader.GetOrdinal("ImagePath")),
                                reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.GetDateTime(reader.GetOrdinal("EditAt")),
                                reader.GetInt32(reader.GetOrdinal("CityID"))
                            );
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }
        public static List<PeopleDTO> GetAllPeople()
        {
            var peopleList = new List<PeopleDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllPeople", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            peopleList.Add(new PeopleDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.GetString(reader.GetOrdinal("SecondName")),
                                reader.IsDBNull(reader.GetOrdinal("ThirdName")) ? null : reader.GetString(reader.GetOrdinal("ThirdName")),
                                reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                                reader.GetByte(reader.GetOrdinal("Gender")),
                                reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                                reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                                reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString(reader.GetOrdinal("ImagePath")),
                                reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.GetDateTime(reader.GetOrdinal("EditAt")),
                                reader.GetInt32(reader.GetOrdinal("CityID"))
                            ));
                        }
                    }
                }
            }

            return peopleList;
        }
        public static int AddPersonAndDetails(AddPersonRequest personRequest)
        {
            int newPersonID = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_AddPersonAndDetails", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // إضافة المعاملات
                    cmd.Parameters.AddWithValue("@FirstName", personRequest.FirstName);
                    cmd.Parameters.AddWithValue("@SecondName", personRequest.SecondName);
                    cmd.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(personRequest.ThirdName) ? DBNull.Value : personRequest.ThirdName);
                    cmd.Parameters.AddWithValue("@LastName", string.IsNullOrEmpty(personRequest.LastName) ? DBNull.Value : personRequest.LastName);
                    cmd.Parameters.AddWithValue("@DateOfBirth", personRequest.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Gender", personRequest.Gender);
                    cmd.Parameters.AddWithValue("@PhoneNumber", personRequest.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(personRequest.Email) ? DBNull.Value : personRequest.Email);
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(personRequest.Address) ? DBNull.Value : personRequest.Address);
                    cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(personRequest.ImagePath) ? DBNull.Value : personRequest.ImagePath);
                    cmd.Parameters.AddWithValue("@Role", personRequest.Role);
                    cmd.Parameters.AddWithValue("@FarmSize", string.IsNullOrEmpty(personRequest.FarmSize) ? DBNull.Value : personRequest.FarmSize);
                    cmd.Parameters.AddWithValue("@CropType", string.IsNullOrEmpty(personRequest.CropType) ? DBNull.Value : personRequest.CropType);
                    cmd.Parameters.AddWithValue("@BusinessName", string.IsNullOrEmpty(personRequest.BusinessName) ? DBNull.Value : personRequest.BusinessName);
                    cmd.Parameters.AddWithValue("@InvestorLevel", personRequest.InvestmentAmount.HasValue ? personRequest.InvestmentAmount : DBNull.Value);
                    cmd.Parameters.AddWithValue("@CityID", personRequest.CityID);

                    // إضافة متغير الإخراج
                    var outputParam =new  SqlParameter("@NewPersonID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output

                    };
                    cmd.Parameters.Add(outputParam);
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // قراءة متغير الإخراج
                    newPersonID = Convert.ToInt32(outputParam.Value);
                }
            }

            return newPersonID;
        }
        public static bool UpdatePerson(AddPersonRequest personRequest , int PersonID)
        {

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_UpdatePersonAndDetails", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // إضافة المعاملات
                    cmd.Parameters.AddWithValue("@PersonID", PersonID);
                    cmd.Parameters.AddWithValue("@FirstName", personRequest.FirstName);
                    cmd.Parameters.AddWithValue("@SecondName", personRequest.SecondName);
                    cmd.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(personRequest.ThirdName) ? DBNull.Value : personRequest.ThirdName);
                    cmd.Parameters.AddWithValue("@LastName", string.IsNullOrEmpty(personRequest.LastName) ? DBNull.Value : personRequest.LastName);
                    cmd.Parameters.AddWithValue("@DateOfBirth", personRequest.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Gender", personRequest.Gender);
                    cmd.Parameters.AddWithValue("@PhoneNumber", personRequest.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(personRequest.Email) ? DBNull.Value : personRequest.Email);
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(personRequest.Address) ? DBNull.Value : personRequest.Address);
                    cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(personRequest.ImagePath) ? DBNull.Value : personRequest.ImagePath);
                    cmd.Parameters.AddWithValue("@Role", personRequest.Role);
                    cmd.Parameters.AddWithValue("@FarmSize", string.IsNullOrEmpty(personRequest.FarmSize) ? DBNull.Value : personRequest.FarmSize);
                    cmd.Parameters.AddWithValue("@CropType", string.IsNullOrEmpty(personRequest.CropType) ? DBNull.Value : personRequest.CropType);
                    cmd.Parameters.AddWithValue("@BusinessName", string.IsNullOrEmpty(personRequest.BusinessName) ? DBNull.Value : personRequest.BusinessName);
                    cmd.Parameters.AddWithValue("@InvestmentAmount", personRequest.InvestmentAmount.HasValue ? personRequest.InvestmentAmount : DBNull.Value);
                    cmd.Parameters.AddWithValue("@CityID", personRequest.CityID);

                    // إضافة متغير الإخراج

                   
                    conn.Open();
                    int exec = cmd.ExecuteNonQuery();

                    if(exec > 0)
                    {
                        return true;
                    }
                   
                }
            }

            return false;
        }

        //public static bool UpdateImagePathByPersonID(int personid)
        //{

        //}
        public static bool DeletePerson(int PersonID, string Role)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_DeletePersonAndDetails", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PersonID", PersonID);
                command.Parameters.AddWithValue("@Role", Role);


                connection.Open();

                int rowsAffected = (int)command.ExecuteScalar();
                return (rowsAffected == 1);


            }
        }
        public static bool Is_phoneNo_Unoque(string phoneNo)
        {
            bool Is_ther=false;
            using(SqlConnection conn= new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("SP_Is_phoneNo_Unoque",conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PhoneNumber", phoneNo);

                    var outputParam = new SqlParameter("@unique", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output

                    };
                    command.Parameters.Add(outputParam);
                    conn.Open();
                    command.ExecuteNonQuery();

                    // قراءة متغير الإخراج
                    Is_ther = Convert.ToBoolean(outputParam.Value);
                }
            }
            return Is_ther;
        }
    }


}
