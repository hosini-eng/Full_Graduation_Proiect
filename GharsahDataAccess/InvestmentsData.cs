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
    public class InvestmentsDTO
    {
      
        public int InvestmentID { get; set; }         // رقم الاستثمار
        public int ProjectId { get; set; }            // معرف المشروع
        public int InvestorId { get; set; }           // معرف المستثمر
        public decimal Amount { get; set; }           // المبلغ المستثمر
        public DateTime Date { get; set; }            // تاريخ الاستثمار


        //[JsonConstructor]
        public InvestmentsDTO(int proid, int investid, decimal amunt)
        {
            ProjectId = proid;
            InvestorId = investid;
            Amount = amunt;

        }

        public InvestmentsDTO() { }
        public  InvestmentsDTO(int invest,int proid,int investid,decimal amunt,DateTime date)
        {
            InvestmentID = invest;
            ProjectId = proid;
            InvestorId = investid;
            Amount = amunt;
            Date = date;

        }

    }
    public class InvestmentsData
    {
        private static readonly string Conn;
        static InvestmentsData()
        {
            Conn = utili.Get_conn_string();

        }

        public static int CreateInvestement(InvestmentsDTO inv)
        {
            using (SqlConnection conn = new SqlConnection(Conn))
            {
                using (SqlCommand cmd = new SqlCommand("[InvestmentsSchema].[SP_CreateInvestment]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProjectId", inv.ProjectId);
                    cmd.Parameters.AddWithValue("@InvestorId",inv.InvestorId);
                    cmd.Parameters.AddWithValue("@Amount",inv.Amount);
                    

                    var outputParam = new SqlParameter("@NewInvestmentID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outputParam.Value);
                }
            }
        }

    }
}
