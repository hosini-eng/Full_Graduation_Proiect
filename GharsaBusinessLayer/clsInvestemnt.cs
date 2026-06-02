using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsInvestemnt
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public InvestmentsDTO IDTO { get; }

        public clsInvestemnt(InvestmentsDTO oDTO, enMode mode = enMode.AddNew)
        {
            IDTO = oDTO;
            Mode = mode;
        }

        private bool addinvest(InvestmentsDTO invDTO)
        {
            return InvestmentsData.CreateInvestement(invDTO) > 0;
        }


        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (addinvest(IDTO))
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

    }
}
