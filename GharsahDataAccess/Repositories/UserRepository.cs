using GharsahDataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GharsahDataAccess.Repositories
{
  

    public class UserRepository : IUserRepository
    {
        //private readonly DbContext _context; // أو اسم الكونتكست الخاص بك
        private readonly string _Conn;
        public UserRepository()
        {
            _Conn = utili.Get_conn_string();
        }
       
        public int LogLoginAttempt(string username, string ip, bool success, string? reason = null)
        {
            int attempt = 0;
            using (SqlConnection conn = new SqlConnection(_Conn))
            {
                SqlCommand cmd = new SqlCommand(@"LogsSchema.SP_LogLoginAttempt", conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserName", username);
                cmd.Parameters.AddWithValue("@IPAddress", ip ?? "Unknown");
                cmd.Parameters.AddWithValue("@IsSuccessful", success);
                cmd.Parameters.AddWithValue("@FailureReason", (object?)reason ?? DBNull.Value);


                var outputParam = new SqlParameter("@NewLoginLogID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outputParam);

                conn.Open();
                cmd.ExecuteNonQuery();
                attempt = Convert.ToInt32(outputParam.Value);
            }
            return attempt;
        }
        public async Task<UserDTO> GetUserByUsernameAndPasswordAsync(string username, string password)
        {
            //return await _context.Users
            //    .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            using (SqlConnection conn = new SqlConnection(_Conn))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetUserByUserNameAndPassWrod", conn))
                {
                    cmd.Parameters.AddWithValue("@UserName",username);
                    cmd.Parameters.AddWithValue ("@Password",password);
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserDTO(reader.GetInt32(reader.GetOrdinal("UserID")),
                            reader.GetInt32(reader.GetOrdinal("PersonID")),
                            reader.GetString(reader.GetOrdinal("UserName")),
                            reader.GetString(reader.GetOrdinal("Password")),
                            reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            reader.GetString(reader.GetOrdinal("Role")));

                        }
                    }
                }
            }

            return null;
        }
    }

}