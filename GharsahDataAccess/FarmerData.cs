using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class FarmerDTO
    {
        public int FarmerID { get; set; }
        public int PersonID { get; set; }
        public string FarmSize { get; set; }
        public string CropType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public FarmerDTO(int farmerID, int personID, string farmSize, string cropType, string firstName, string lastName, string phoneNumber, string email)
        {
            FarmerID = farmerID;
            PersonID = personID;
            FarmSize = farmSize;
            CropType = cropType;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Email = email;
        }
        //public FarmerDTO( int personID, string farmSize, string cropType, string firstName, string lastName, string phoneNumber, string email)
        //{
        //    //FarmerID = farmerID;
        //    PersonID = personID;
        //    FarmSize = farmSize;
        //    CropType = cropType;
        //    FirstName = firstName;
        //    LastName = lastName;
        //    PhoneNumber = phoneNumber;
        //    Email = email;
        //}
        public FarmerDTO(int farmerID, string farmSize, string cropType, string firstName, string lastName, string phoneNumber, string email)
        {
            FarmerID = farmerID;
            //PersonID = personID;
            FarmSize = farmSize;
            CropType = cropType;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Email = email;
        }
    }

    public class FarmerData
    {
        //static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        private static readonly string _connectionString;

        static FarmerData()
        {
            _connectionString = utili.Get_conn_string();

        }
        public static List<FarmerDTO> GetAllFarmers()
        {
            var FarmersList = new List<FarmerDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllFarmers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            FarmersList.Add(new FarmerDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.IsDBNull(reader.GetOrdinal("FarmSize")) ? null : reader.GetString(reader.GetOrdinal("FarmSize")),
                                reader.IsDBNull(reader.GetOrdinal("CropType")) ? null : reader.GetString(reader.GetOrdinal("CropType")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"))
                            ));
                        }
                    }
                }
            }

            return FarmersList;
        }

        public static FarmerDTO GetFarmerByID(int farmerid)
        {
            //var FarmersList = new List<FarmerDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetFarmerByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FarmerID", farmerid);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return(new FarmerDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.IsDBNull(reader.GetOrdinal("FarmSize")) ? null : reader.GetString(reader.GetOrdinal("FarmSize")),
                                reader.IsDBNull(reader.GetOrdinal("CropType")) ? null : reader.GetString(reader.GetOrdinal("CropType")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"))
                            ));
                        }
                    }
                }
            }

            return null;
        }
        public static FarmerDTO GetFarmerByPersonID(int personid)
        {
            //var FarmersList = new List<FarmerDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetFarmerByPersonID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Person", personid);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (new FarmerDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.IsDBNull(reader.GetOrdinal("FarmSize")) ? null : reader.GetString(reader.GetOrdinal("FarmSize")),
                                reader.IsDBNull(reader.GetOrdinal("CropType")) ? null : reader.GetString(reader.GetOrdinal("CropType")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"))
                            ));
                        }
                    }
                }
            }

            return null;
        }
    }
}
