using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class Login_Request
    {
        public string Username { get; set; } = string.Empty; // أو Email لو أردت
        public string Password { get; set; } = string.Empty;
    }
    public class UserDTO
    {
        private int v1;
        private int v2;
        private string v3;
        private string v4;
        private bool v5;

        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public string Role {  get; set; }

        [JsonConstructor]
        public UserDTO(int userID, int personID, string userName, string password, bool isActive , string role)
        {
            this.UserID = userID;
            this.PersonID = personID;
             this.UserName = userName;
            this.Password = password;
            this.IsActive = isActive;
            this.Role = role;
        }

        public UserDTO(int v1, int v2, string v3, string v4, bool v5)
        {
            this.v1 = v1;
            this.v2 = v2;
            this.v3 = v3;
            this.v4 = v4;
            this.v5 = v5;
        }
    }

    public class UserData
    {
        //static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";


        private static readonly string _connectionString;

        static UserData()
        {
            _connectionString = utili.Get_conn_string();

        }

        public static UserDTO GetUserByID(int Userid)
        {
            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                using(SqlCommand cmd = new SqlCommand("[UsersSchema].[SP_GetUserByID]",conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", Userid);
                    conn.Open();

                    using(SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserDTO(
                                reader.GetInt32(reader.GetOrdinal("UserID")),
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.GetString(reader.GetOrdinal("UserName")),
                                reader.GetString(reader.GetOrdinal("Password")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                reader.GetString(reader.GetOrdinal("Role"))
                            );
                        }
                    }
                }
            }
            return null;
        }
        public static List<UserDTO> GetAllUsers()
        {
            var users = new List<UserDTO>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("UsersSchema.SP_GetAllUsers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new UserDTO(
                                reader.GetInt32(reader.GetOrdinal("UserID")),
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.GetString(reader.GetOrdinal("UserName")),
                                reader.GetString(reader.GetOrdinal("Password")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                reader.GetString(reader.GetOrdinal("Role"))
                            ));
                        }
                    }
                }
            }
         
            return users;
        }

        public static int AddUser(UserDTO user)
        {
            int newUserID = -1;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("UsersSchema.SP_CreateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersonID", user.PersonID);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                cmd.Parameters.AddWithValue("@Role",user.Role);

                var outputParam = new SqlParameter("@NewUserID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outputParam);

                conn.Open();
                cmd.ExecuteNonQuery();

                newUserID = Convert.ToInt32(outputParam.Value);
            }
            return newUserID;
        }

        public static bool UpdateUser(UserDTO user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("UsersSchema.SP_UpdateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", user.UserID);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool DeleteUser(int userID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("UsersSchema.SP_DeleteUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                int rowsAffected = (int)cmd.ExecuteScalar();
                return (rowsAffected == 1);

            }
        }

        public static bool Is_username_Unoque(string username)
        {
            bool Is_ther = false;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("UsersSchema.SP_Is_User_Name_Unique", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@username", username);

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
