using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.OleDb;

namespace pryBazanCconexionDBB
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            
            InitializeComponent();

        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            ClassConexionDB objConectarBD = new ClassConexionDB();

            try
            {
                OleDbConnection cnn = objConectarBD.ConectarDB();

                lblEstadoConexion.Text = "Base conectada correctamente";
                lblEstadoConexion.BackColor = Color.Green;

                

                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = cnn;
                cmd.CommandType = CommandType.TableDirect;
                cmd.CommandText = "Personaje"; 

                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                DataSet ds = new DataSet();

                da.Fill(ds, "MiTablaTemporal");

                dataGridView1.DataSource = ds.Tables["MiTablaTemporal"];
            }
            catch (Exception ex)
            {
                lblEstadoConexion.Text = "Error al conectar la base de datos";
                lblEstadoConexion.BackColor = Color.Red;

                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
    }
}
