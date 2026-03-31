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
        private readonly string cadenaConexion = "Provider=Microsoft.ACE.OLEDB.12.0; Data Source="
            + Application.StartupPath + "\\..\\..\\Base\\baseJuegoRPG.accdb";

        public OleDbConnection ConectarDB()
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = cadenaConexion;

            conn.Open();
            return conn;
        }

        public bool ValidarUsuario(string usuarioOMail, string contrasena)
        {
            using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                conn.Open();

                using (OleDbCommand cmd = new OleDbCommand("SELECT COUNT(*) FROM jugador WHERE (mail = ?) AND contraseña = ?", conn))
                {
                    cmd.Parameters.AddWithValue("@mail", usuarioOMail);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);

                    int cantidad = (int)cmd.ExecuteScalar();
                    return cantidad > 0;
                }
            }
        }
    }
}
