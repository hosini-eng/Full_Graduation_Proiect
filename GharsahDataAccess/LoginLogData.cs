using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class LoginLogDTO
    {
        public int LogID { get; set; }
        public string UserName { get; set; }
        public string IPAddress { get; set; }
        public DateTime? LoginTime { get; set; }
        public bool IsSuccessful { get; set; }
        public string FailureReason { get; set; }

        public LoginLogDTO(int logID, string userName, string ipAddress, DateTime? loginTime, bool isSuccessful, string failureReason)
        {
            LogID = logID;
            UserName = userName;
            IPAddress = ipAddress;
            LoginTime = loginTime;
            IsSuccessful = isSuccessful;
            FailureReason = failureReason;
        }
    }
    public class LoginLogData
    {
        private static readonly string Conn;
        
        static LoginLogData()
        {
            Conn = utili.Get_conn_string();
        }

        public static List<LoginLogDTO> GetAllLoginLogs()
        {
            var logsList = new List<LoginLogDTO>();

            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("[LogsSchema].[SP_GetAllLogLogin]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            logsList.Add(new LoginLogDTO(
                                reader.GetInt32(reader.GetOrdinal("LogID")),
                                reader.IsDBNull(reader.GetOrdinal("UserName")) ? null : reader.GetString(reader.GetOrdinal("UserName")),
                                reader.IsDBNull(reader.GetOrdinal("IPAddress")) ? null : reader.GetString(reader.GetOrdinal("IPAddress")),
                                reader.IsDBNull(reader.GetOrdinal("LoginTime")) ? null : reader.GetDateTime(reader.GetOrdinal("LoginTime")),
                                reader.GetBoolean(reader.GetOrdinal("IsSuccessful")),
                                reader.IsDBNull(reader.GetOrdinal("FailureReason")) ? null : reader.GetString(reader.GetOrdinal("FailureReason"))
                            ));
                        }
                    }
                }
            }

            return logsList;
        }
        public static List<LoginLogDTO> GetAllLoginLogs(int pageNumber, int pageSize)
        {
            var logsList = new List<LoginLogDTO>();

            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("[LogsSchema].[SP_GetAllLogLogin]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            logsList.Add(new LoginLogDTO(
                                reader.GetInt32(reader.GetOrdinal("LogID")),
                                reader.IsDBNull(reader.GetOrdinal("UserName")) ? null : reader.GetString(reader.GetOrdinal("UserName")),
                                reader.IsDBNull(reader.GetOrdinal("IPAddress")) ? null : reader.GetString(reader.GetOrdinal("IPAddress")),
                                reader.IsDBNull(reader.GetOrdinal("LoginTime")) ? null : reader.GetDateTime(reader.GetOrdinal("LoginTime")),
                                reader.GetBoolean(reader.GetOrdinal("IsSuccessful")),
                                reader.IsDBNull(reader.GetOrdinal("FailureReason")) ? null : reader.GetString(reader.GetOrdinal("FailureReason"))
                            ));
                        }
                    }
                }
            }

            return logsList;
        }

    }
}
