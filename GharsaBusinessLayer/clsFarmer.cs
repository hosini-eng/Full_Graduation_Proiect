using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class FarmerBusiness
    {
        public static List<FarmerDTO> GetAllFarmers()
        {
            return FarmerData.GetAllFarmers();
        }
        public static FarmerDTO GetFarmerByID(int id)
        {
            return FarmerData.GetFarmerByID(id);
        }
        public static FarmerDTO GetFarmerBypersonID(int id)
        {
            return FarmerData.GetFarmerByPersonID(id);
        }
    }

}
