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

    

    public partial class Form_Vencimiento : Form
    {

        Producto_Dao dao = new Producto_Dao();

        public Form_Vencimiento()
        {
            InitializeComponent();
        }


        private void CargarInformacion()
        {
            dgvVencimiento.DataSource =
                dao.ProductosPorVencer();

            dgvBajoStock.DataSource =
                dao.ProductosStockBajo();
        }

        private void Form_Vencimiento_Load(object sender, EventArgs e)
        {
            CargarInformacion();
        }
    }
}
