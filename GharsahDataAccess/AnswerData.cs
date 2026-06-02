using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GharsahDataAccess
{
    public class AnswerDTO
    {
        public int AnswerID { get; set; }
        public int QuestionID { get; set; }
        public int FarmerID { get; set; }
        public string? Content { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? QuestionContent { get; set; }
        public string? FarmSize { get; set; }
        public string? CropType { get; set; }

        public AnswerDTO(int answerID, int questionID, int farmerID, string? content, DateTime? createdAt, string? questionContent, string? farmSize, string? cropType)
        {
            AnswerID = answerID;
            QuestionID = questionID;
            FarmerID = farmerID;
            Content = content;
            CreatedAt = createdAt;
            QuestionContent = questionContent;
            FarmSize = farmSize;
            CropType = cropType;
        }
    }
    public class AnswerData
    {
        private static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public static List<AnswerDTO> GetAllAnswers()
        {
            var answersList = new List<AnswerDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[AnswersSchema].[SP_GetAllAnswers]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            answersList.Add(new AnswerDTO(
                                reader.GetInt32(reader.GetOrdinal("AnswerID")),
                                reader.GetInt32(reader.GetOrdinal("QuestionID")),
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.IsDBNull(reader.GetOrdinal("Content")) ? null : reader.GetString(reader.GetOrdinal("Content")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("QuestionContent")) ? null : reader.GetString(reader.GetOrdinal("QuestionContent")),
                                reader.IsDBNull(reader.GetOrdinal("FarmSize")) ? null : reader.GetString(reader.GetOrdinal("FarmSize")),
                                reader.IsDBNull(reader.GetOrdinal("CropType")) ? null : reader.GetString(reader.GetOrdinal("CropType"))
                            ));
                        }
                    }
                }
            }
            return answersList;
        }

        public static int CreateAnswer(AnswerDTO answer)
        {
            int newAnswerID = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[AnswersSchema].[SP_CreateAnswer]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@QuestionID", answer.QuestionID);
                    cmd.Parameters.AddWithValue("@FarmerID", answer.FarmerID);
                    cmd.Parameters.AddWithValue("@Content", answer.Content);

                    var outputParam = new SqlParameter("@NewAnswerID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    newAnswerID = Convert.ToInt32(outputParam.Value);
                }
            }

            return newAnswerID;
        }

        public static bool UpdateAnswer(int answerID, string content)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[AnswersSchema].[SP_UpdateAnswer]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AnswerID", answerID);
                    cmd.Parameters.AddWithValue("@Content", content);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        public static bool DeleteAnswer(int answerID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[AnswersSchema].[SP_DeleteAnswer]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AnswerID", answerID);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}
