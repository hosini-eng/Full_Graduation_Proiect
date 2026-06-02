using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class BuyerBusiness
    {
        public static List<BuyerDTO> GetAllBuyers()
        {
            return BuyerData.GetAllBuyers();
        }
    }
}
