using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace billing.DAL
{
    public class connectionClass
    {
        public static String connectionString
        {
            get { return @"Data Source=FeroCS\SQLEXPRESS;Initial Catalog=billing;Integrated Security=True;TrustServerCertificate=True"; }
        }
    }
}
