using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Configuration.FileExtensions;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class BuyerDTO
    {

        public BuyerDTO(int buyerID, int personID, string? businessName, string firstName, string? lastName, string phoneNumber, string? email)
        {
            this.BuyerID = buyerID;
            this.PersonID = personID;
            this.BusinessName = businessName;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
        }
        public int BuyerID { get; set; }
        public int PersonID { get; set; }
        public string? BusinessName { get; set; }
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string ?Email { get; set; }

     
    }

    public class BuyerData
    {

        private static readonly string Conn;

        // تحميل الإعدادات مرة واحدة
        static BuyerData()
        {

        //    var config = new ConfigurationBuilder()
        //        .SetBasePath(Directory.GetCurrentDirectory()) // المسار الأساسي لمشروع التنفيذ
        //        .AddJsonFile("datasetting.json", optional: false, reloadOnChange: true)
        //        .Build();
        //  

            Conn = utili.Get_conn_string();
        }


        //private static string Conn;
        //public BuyerData(IConfiguration configuration)
        //{
        //    Conn = configuration.GetConnectionString("DefaultConnection");
        //}
        // static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";
        //private string ConnectionString => Conn;

        public static List<BuyerDTO> GetAllBuyers()
        {
            var BuyersList = new List<BuyerDTO>();

            using (SqlConnection conn = new SqlConnection(Conn)) 
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllBuyers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                          
                            BuyersList.Add(new BuyerDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.IsDBNull(reader.GetOrdinal("BusinessName")) ? null : reader.GetString(reader.GetOrdinal("BusinessName")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"))
                            ));

                        }
                    }
                }
            }

            return BuyersList;
        }
    }
}
