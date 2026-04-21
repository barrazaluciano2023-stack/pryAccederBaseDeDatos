using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.OleDb;

namespace pryAccederBaseDeDatos
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            CConexionBD objetoConeccionBaseDatos = new CConexionBD();
            objetoConeccionBaseDatos.ConectarBaseDatos();
            sslEstadoConexion.Text = objetoConeccionBaseDatos.estadoConexion;
            lblError.Text = objetoConeccionBaseDatos.estadoConexion;
        }
    }
}
