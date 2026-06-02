using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsSupervisor
    {
        public static List<SupervisorDTO> GetAllSuperVisor()
        {
            return SupervisorData.GetAllSupervisors();
        }

    }
}
