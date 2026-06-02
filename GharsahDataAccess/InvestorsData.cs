using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class InvestorDTO
    {
        public int InvestorID { get; set; }
        public int PersonID { get; set; }
        public string? InvestmentAmount { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string? LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string? Email { get; set; }

        public InvestorDTO(int investorID, int personID, string? investmentAmount, string firstName, string lastName, string phoneNumber, string email)
        {
            this.InvestorID = investorID;
            this.PersonID = personID;
            this.InvestmentAmount = investmentAmount;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
        }

        public InvestorDTO(string? investmentAmount, string firstName, string? lastName, string? email)
        {
            this.InvestmentAmount= investmentAmount;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
        }
        public InvestorDTO(string firstName, string secondName, int investorID, string? investmentAmount)
        {
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.InvestorID= investorID;
            this.InvestmentAmount = investmentAmount;
        }
    }
    public class InvestorBankDTO
    {
        public int InvestorID { get; set; }
        public int PersonID { get; set; }
        public string FullName { get; set; }
        public decimal? InvestmentAmount { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string IBAN { get; set; }
        public decimal? Balance { get; set; }

        public InvestorBankDTO(int investorId, int personId, string fullName,
                           decimal? investmentAmount, string bankName,
                           string accountNumber, string iban, decimal? balance)
        {
            InvestorID = investorId;
            PersonID = personId;
            FullName = fullName;
            InvestmentAmount = investmentAmount;
            BankName = bankName;
            AccountNumber = accountNumber;
            IBAN = iban;
            Balance = balance;
        }
    }


    public class InvestorsData
    {
        //static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        private static readonly string _connectionString;

        static InvestorsData()
        {
            _connectionString = utili.Get_conn_string();

        }
        public static List<InvestorDTO> GetAllInvestors()
        {
            var InvestorsList = new List<InvestorDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllInvestors", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            InvestorsList.Add(new InvestorDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("InvestorID")),
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.IsDBNull(reader.GetOrdinal("InvestmentAmount")) ? null : reader.GetString(reader.GetOrdinal("InvestmentAmount")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"))
                            ));
                        }
                    }
                }
            }

            return InvestorsList;
        }
        public static InvestorDTO GetInvestorByID(int investorID)
        {
            //var InvestorsList = new List<InvestorDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetInvestorInfoByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvestorID", investorID);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (new InvestorDTO
                            (
                                reader.IsDBNull(reader.GetOrdinal("InvestorLevel")) ? null : reader.GetString(reader.GetOrdinal("InvestorLevel")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"))
                            ));
                        }
                    }
                }
            }

            return null;
        }
        public static InvestorBankDTO GetInvestorByPersonID(int personId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[dbo].[GetInvestorByPersonID]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PersonID", personId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new InvestorBankDTO(
                                reader.GetInt32(reader.GetOrdinal("InvestorID")),
                                reader.GetInt32(reader.GetOrdinal("PersonID")),
                                reader.GetString(reader.GetOrdinal("FirstName")) + " " +
                                    (reader.IsDBNull(reader.GetOrdinal("SecondName")) ? "" : reader.GetString(reader.GetOrdinal("SecondName"))) + " " +
                                    (reader.IsDBNull(reader.GetOrdinal("LastName")) ? "" : reader.GetString(reader.GetOrdinal("LastName"))),
                                reader.IsDBNull(reader.GetOrdinal("InvestorLevel")) ? null : reader.GetDecimal(reader.GetOrdinal("InvestorLevel")),
                                reader.IsDBNull(reader.GetOrdinal("BankName")) ? null : reader.GetString(reader.GetOrdinal("BankName")),
                                reader.IsDBNull(reader.GetOrdinal("AccountNumber")) ? null : reader.GetString(reader.GetOrdinal("AccountNumber")),
                                reader.IsDBNull(reader.GetOrdinal("IBAN")) ? null : reader.GetString(reader.GetOrdinal("IBAN")),
                                reader.IsDBNull(reader.GetOrdinal("Balance")) ? null : reader.GetDecimal(reader.GetOrdinal("Balance"))
                            );
                        }
                    }
                }
            }

            return null;
        }

    }
}
