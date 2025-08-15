using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GalerijaSlika
{
    class Konekcija
    {
        public SqlConnection KreirajKonekciju()
        {
            SqlConnectionStringBuilder conSb = new SqlConnectionStringBuilder()
            {
                DataSource = @"BOZANA\SQLEXPRESS",
                InitialCatalog = "GalerijaSlika",
                IntegratedSecurity = true
            };

            String kon = conSb.ToString();
            SqlConnection konekcija = new SqlConnection(kon);
            return konekcija;
        }
    }
}
