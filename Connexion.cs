using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ooo
{
    internal class Connexion
    {
        public static SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\MAKA FRANÇOIS\Documents\HospitalBD.mdf;
              Integrated Security=True;
              Connect Timeout=30");
    }
}
