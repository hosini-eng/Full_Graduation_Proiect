using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class QuestionDTO
    {
        public int QuestionID { get; set; }
        public int FarmerID { get; set; }
        public string? Content { get; set; }
        public string? Category { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? FarmSize { get; set; }
        public string? CropType { get; set; }

        public QuestionDTO(
            int questionID, int farmerID, string? content, string? category,
            string? status, DateTime createdAt, string? farmSize, string? cropType)
        {
            QuestionID = questionID;
            FarmerID = farmerID;
            Content = content;
            Category = category;
            Status = status;
            CreatedAt = createdAt;
            FarmSize = farmSize;
            CropType = cropType;
        }
    }

    public static class QuestionData
    {
        static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public static List<QuestionDTO> GetAllQuestions()
        {
            var questionsList = new List<QuestionDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[QuestionsSchema].[SP_GetAllQuestions]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            questionsList.Add(new QuestionDTO(
                                reader.GetInt32(reader.GetOrdinal("QuestionID")),
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.IsDBNull(reader.GetOrdinal("Content")) ? null : reader.GetString(reader.GetOrdinal("Content")),
                                reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                                reader.GetString(reader.GetOrdinal("Status")),
                                reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("FarmSize")) ? null : reader.GetString(reader.GetOrdinal("FarmSize")),
                                reader.IsDBNull(reader.GetOrdinal("CropType")) ? null : reader.GetString(reader.GetOrdinal("CropType"))
                            ));
                        }
                    }
                }
            }

            return questionsList;
        }

        public static int CreateQuestion(QuestionDTO question)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[QuestionsSchema].[SP_CreateQuestion]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FarmerID", question.FarmerID);
                    cmd.Parameters.AddWithValue("@Content", question.Content ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Category", question.Category ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", question.Status ?? "open");

                    var outputParam = new SqlParameter("@NewQuestionID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outputParam.Value);
                }
            }
        }

        public static bool UpdateQuestion(QuestionDTO question)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[QuestionsSchema].[SP_UpdateQuestion]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@QuestionID", question.QuestionID);
                    cmd.Parameters.AddWithValue("@Content", question.Content);
                    cmd.Parameters.AddWithValue("@Category", question.Category);
                    cmd.Parameters.AddWithValue("@Status", question.Status);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public static bool DeleteQuestion(int QuestionID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("[QuestionsSchema].[SP_DeleteQuestion]", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@QuestionID", QuestionID);


                connection.Open();

                int rowsAffected = (int)command.ExecuteScalar();
                return (rowsAffected == 1);


            }
        }
    }
}
