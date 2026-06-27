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

    public partial class Form_AgregarProductoVenta : Form
    {
        Producto_Dao dao = new Producto_Dao();
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

        public Form_AgregarProductoVenta()
        {
            InitializeComponent();
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = dao.ListarProductos();
        }


        private void Form_AgregarProductoVenta_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvProductos.DataSource = dao.BuscarProducto(txtBuscar.Text.Trim());
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto");
                return;
            }

            IdProducto = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value);
            NombreProducto = dgvProductos.CurrentRow.Cells["Nombre"].Value.ToString();
            Precio = Convert.ToDecimal( dgvProductos.CurrentRow.Cells["PrecioVenta"].Value);
            Cantidad = Convert.ToInt32(txtCantidad.Text);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }   
}
