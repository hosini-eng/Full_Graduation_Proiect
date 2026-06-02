using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class SupervisorDTO
    {
        public int SupervisorID { get; set; }
        public int PersonID { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime? AssignedAt { get; set; }

        public SupervisorDTO(int supervisorID, int personID, string fullName, string phone, string email, string address, DateTime? assignedAt)
        {
            SupervisorID = supervisorID;
            PersonID = personID;
            FullName = fullName;
            PhoneNumber = phone;
            Email = email;
            Address = address;
            AssignedAt = assignedAt;
        }
    }

    public class SupervisorData
    {
        //private static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        private static readonly string _connectionString;

        static SupervisorData()
        {
            _connectionString = utili.Get_conn_string();

        }

        public static List<SupervisorDTO> GetAllSupervisors()
        {
            var supervisors = new List<SupervisorDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[SupervisorsSchema].[SP_GetAllSupervisors]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            supervisors.Add(new SupervisorDTO(
                                reader.GetInt32(reader.GetOrdinal("SupervisorID")),
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.IsDBNull(reader.GetOrdinal("FullName")) ? null : reader.GetString(reader.GetOrdinal("FullName")),
                                reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                                reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                                reader.IsDBNull(reader.GetOrdinal("AssignedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("AssignedAt"))
                            ));
                        }
                    }
                }
            }

            return supervisors;
        }

    }
}
