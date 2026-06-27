using Proyecto_Farmacia.Capa_Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Farmacia
{

    public partial class Form_Cliente : Form
    {
        Cliente_Dao dao = new Cliente_Dao();

        private void CargarClientes()
        {
            dgvClientes.DataSource =
                dao.ListarClientes();
        }

        public Form_Cliente()
        {
            InitializeComponent();
        }

        private void Cliente_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }
    }
}
