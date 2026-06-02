using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsFunding
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public FundingData.FundingRequestDto ODTO { get; }

        public clsFunding(FundingData.FundingRequestDto oDTO, enMode mode = enMode.AddNew)
        {
            ODTO = oDTO;
            Mode = mode;
        }



        public static bool CreateFundingRequeste(FundingData.FundingRequestDto fundingRequest)
        {
            return FundingData.CreateFundingRequest(fundingRequest) != 0;
        }


        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (CreateFundingRequeste(ODTO))
                {
                    Mode = enMode.Update;
                    return true;
                }

            }
            else if (Mode == enMode.Update)
            {
                return true;
            }

            return false;
        }
        public static List<FundingData.FundingRequestDto> GetFundingsByfarmerid(int farmerid,string status)
        {
            return FundingData.GetFundingRequestsByfarmerid(farmerid,status);
        }
        public static List<FundingData.FundingRequestDto> GetFundingsByinvestorid(int investorid)
        {
            return FundingData.GetFundingRequestsByinvestorid(investorid);
        }
        public static List<FundingData.FundingRequestDto> GetFundings()
        {
            return FundingData.GetFundingRequests();
        }
       
        public static bool UpdateStatueFunding(int funid,string statue)
        {
            return FundingData.UpdateStatusFunding(funid, statue);
        }
    }
}
