using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjADONET
{
    public class DBConnection
    {
        public string ConnectionString { get; private set; } = string.Empty;

    public static string GetConnectionString()
        {
            return "Data Source=localhost;User Id = sa; Password = SqlServer@2022; Initial Catalog=AulaADO; Connect Timeout=30;Encrypt=False; TrustServerCertificate=False";
        }
    }
}
