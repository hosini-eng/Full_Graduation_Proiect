using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsLginLogs
    {
        public static List<LoginLogDTO> GetAllLoginLogs(int pageNumber, int pageSize)
        {
            return LoginLogData.GetAllLoginLogs(pageNumber,pageSize);
        }
    }
}
