using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    
    public class RoleDTO
    {
        private string? v;

        public int ID { get; set; }
        public string RoleName { get; set; }

        public RoleDTO(int ID, string CityName)
        {
            this.ID = ID;
            this.RoleName = CityName;
        }

        public RoleDTO(string? v)
        {
            this.v = v;
        }
    }
    public class RoleData
    {
        private static readonly string Conn;

        static RoleData()
        {
            Conn = utili.Get_conn_string();

        }
        public static List<RoleDTO> GetAllRoles()
        {
            var CitiesList = new List<RoleDTO>();

            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("RolesSchema.SP_GetAllRoles", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            CitiesList.Add(new RoleDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("RoleID")),
                                reader.IsDBNull(reader.GetOrdinal("RoleName")) ? null : reader.GetString(reader.GetOrdinal("RoleName"))

                            ));

                        }
                    }
                }
            }

            return CitiesList;
        }

    }
}
