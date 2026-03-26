using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace pryBazanCconexionDBB
{
    internal class ClassConexionDB
    {
        OleDbConnection conn;

        public OleDbConnection ConectarDB()
        {
            conn = new OleDbConnection();
            conn.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0; Data Source="
                + Application.StartupPath + "\\..\\..\\Base\\baseJuegoRPG.accdb";

            conn.Open();
            return conn;
        }
    }
}
