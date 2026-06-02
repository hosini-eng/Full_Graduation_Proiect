using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{

    public class InvestorBusiness
    {
        public static List<InvestorDTO> GetAllInvestors()
        {
            return InvestorsData.GetAllInvestors();
        }
        public static InvestorDTO GetInvestorByID(int id)
        {
            return InvestorsData.GetInvestorByID(id);
        }
        public static InvestorBankDTO GetInvestorByPersonID(int id)
        {
            return InvestorsData.GetInvestorByPersonID(id);
        }
    }
    

    
}
