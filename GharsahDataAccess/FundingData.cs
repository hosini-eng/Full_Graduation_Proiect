using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GharsahDataAccess.FundingData;

namespace GharsahDataAccess
{

   
    public class FundingData
    {
        public class FundingRequestDto
        {
            public int FundingRequestID { get; set; } // يمكن تجاهله عند الإدخال لأنه تلقائي
            public int ProjectID { get; set; }
            public int InvestorID { get; set; }
            public decimal Amount { get; set; }
            public DateTime? RequestDate { get; set; } // يمكن تركه فارغًا ليأخذ القيمة الافتراضية
            public string Status { get; set; } = "pending"; // افتراضي
            public DateTime? DecisionDate { get; set; }
            public string Notes { get; set; }


        }
        private static readonly string Conn;

        static FundingData()
        {
            Conn = utili.Get_conn_string();

        }
        public static List<FundingRequestDto> GetFundingRequestsByfarmerid(int farmerid,string status)
        {
            var fundingRequestsList = new List<FundingRequestDto>();

            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("[dbo].[GetFundingRequestsByFarmerID]", conn)) // أو اسم SP الذي أنشأته
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FarmerID", farmerid);
                    cmd.Parameters.AddWithValue("@Status", status);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fundingRequestsList.Add(new FundingRequestDto
                            {
                                FundingRequestID= reader.GetInt32(reader.GetOrdinal("FundingRequestID")),
                                ProjectID = reader.GetInt32(reader.GetOrdinal("ProjectID")),
                                InvestorID = reader.GetInt32(reader.GetOrdinal("InvestorID")),
                                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                                RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate")),
                                Status = reader.GetString(reader.GetOrdinal("Status")),
                                DecisionDate = reader.IsDBNull(reader.GetOrdinal("DecisionDate"))
                                    ? (DateTime?)null
                                    : reader.GetDateTime(reader.GetOrdinal("DecisionDate")),
                                Notes = reader.IsDBNull(reader.GetOrdinal("Notes"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("Notes"))
                            });
                        }
                    }
                }
            }

            return fundingRequestsList;
        }


        public static List<FundingRequestDto> GetFundingRequests()
        {
            var fundingRequestsList = new List<FundingRequestDto>();

            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("[dbo].[GetAllFundingRequests]", conn)) // أو اسم SP الذي أنشأته
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fundingRequestsList.Add(new FundingRequestDto
                            {
                                FundingRequestID = reader.GetInt32(reader.GetOrdinal("FundingRequestID")),
                                ProjectID = reader.GetInt32(reader.GetOrdinal("ProjectID")),
                                InvestorID = reader.GetInt32(reader.GetOrdinal("InvestorID")),
                                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                                RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate")),
                                Status = reader.GetString(reader.GetOrdinal("Status")),
                                DecisionDate = reader.IsDBNull(reader.GetOrdinal("DecisionDate"))
                                    ? (DateTime?)null
                                    : reader.GetDateTime(reader.GetOrdinal("DecisionDate")),
                                Notes = reader.IsDBNull(reader.GetOrdinal("Notes"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("Notes"))
                            });
                        }
                    }
                }
            }

            return fundingRequestsList;
        }

        public static bool UpdateStatusFunding(int fundID,string statue)
        {

            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("[dbo].[SP_UpdatStatusFunding]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@funding", fundID);
                    cmd.Parameters.AddWithValue("@NewStatus", statue);
                    //cmd.Parameters.AddWithValue("@Description", project.Description ?? (object)DBNull.Value);
                    //cmd.Parameters.AddWithValue("@AmountNeeded", project.AmountNeeded);
                    //cmd.Parameters.AddWithValue("@Location", project.Location ?? (object)DBNull.Value);
                    //cmd.Parameters.AddWithValue("@Status", project.Status ?? "open");


                    conn.Open();
                    int exec = cmd.ExecuteNonQuery();

                    if (exec > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public static int CreateFundingRequest(FundingRequestDto request)
        {
            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("[FundingRequests].[SP_CreateFundingRequests]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProjectID", request.ProjectID);
                    cmd.Parameters.AddWithValue("@InvestorID", request.InvestorID);
                    cmd.Parameters.AddWithValue("@Amount", request.Amount);
                    cmd.Parameters.AddWithValue("@RequestDate", request.RequestDate);

                    // معالجات القيم الاختيارية
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(request.Status) ? DBNull.Value : request.Status);
                    cmd.Parameters.AddWithValue("@DecisionDate", request.DecisionDate.HasValue ? request.DecisionDate : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(request.Notes) ? DBNull.Value : (object)request.Notes);

                    var outputParam = new SqlParameter("@NewfundreqID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outputParam.Value);

                }
            }
        }


        public static List<FundingRequestDto> GetFundingRequestsByinvestorid(int farmerid)
        {
            var fundingRequestsList = new List<FundingRequestDto>();

            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("FundingRequests.SP_GetFundingRequestsByInvestorID", conn)) // أو اسم SP الذي أنشأته
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@investorID", farmerid);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fundingRequestsList.Add(new FundingRequestDto
                            {
                                FundingRequestID = reader.GetInt32(reader.GetOrdinal("FundingRequestID")),
                                ProjectID = reader.GetInt32(reader.GetOrdinal("ProjectID")),
                                InvestorID = reader.GetInt32(reader.GetOrdinal("InvestorID")),
                                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                                RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate")),
                                Status = reader.GetString(reader.GetOrdinal("Status")),
                                DecisionDate = reader.IsDBNull(reader.GetOrdinal("DecisionDate"))
                                    ? (DateTime?)null
                                    : reader.GetDateTime(reader.GetOrdinal("DecisionDate")),
                                Notes = reader.IsDBNull(reader.GetOrdinal("Notes"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("Notes"))
                            });
                        }
                    }
                }
            }

            return fundingRequestsList;
        }

    }

}
