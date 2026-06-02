using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class CitiesDTO
    {
       public int ID {  get; set; }
        public string CityName { get; set; }

        public CitiesDTO(int ID, string CityName)
        {
            this.ID = ID;
            this.CityName = CityName;
        }
    }
   
    public class CitiesData
    {
        private static readonly string Conn;

        static CitiesData()
        {
            Conn = utili.Get_conn_string();

        }
        public static List<CitiesDTO> GetAllCities()
        {
            var CitiesList = new List<CitiesDTO>();

            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("CitiesSchema.SP_GetAllCities", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            CitiesList.Add(new CitiesDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("ID")),
                                reader.IsDBNull(reader.GetOrdinal("CityName")) ? null : reader.GetString(reader.GetOrdinal("CityName"))
                               
                            ));

                        }
                    }
                }
            }

            return CitiesList;
        }

    }
}
