using GharsahDataAccess.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public static class utili
    {
        //public static string Get_conn_string()
        //{
        //    //var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "GharsahDataAccess");

        //    //var config = new ConfigurationBuilder()
        //    //    .SetBasePath(basePath)
        //    //    .AddJsonFile("datasetting.json", optional: false, reloadOnChange: true)
        //    //    .Build();

        //    //return config.GetConnectionString("DefaultConnection");
        //    return configuration.GetConnectionString("DefaultConnection");
        //}
        public static string Get_conn_string()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            return config.GetConnectionString("DefaultConnection");
        }

    }


}
