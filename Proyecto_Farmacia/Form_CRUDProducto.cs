using Proyecto_Farmacia.Capa_Datos;
using Proyecto_Farmacia.Capa_Entidad;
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
    public partial class Form_CRUDProducto : Form
    {
        public bool EsEdicion = false;

        public int IdProducto = 0;

        Producto_Dao dao = new Producto_Dao();

        public Form_CRUDProducto()
        {
            InitializeComponent();
        }

        private void Form_CRUDProducto_Load(object sender, EventArgs e)
        {
            

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Producto p = new Producto ();

            p.IdProducto = IdProducto;
            p.Nombre = txtNombre.Text.Trim();
            p.Categoria = txtCategoria.Text.Trim();
            p.PrecioCompra = Convert.ToDecimal(txtPrecioCompra.Text);
            p.PrecioVenta = Convert.ToDecimal(txtPrecioVenta.Text);
            p.Stock = Convert.ToInt32(txtStock.Text);
            p.FechaVencimiento = dtpVencimiento.Value;

            bool respuesta;

            if (EsEdicion)
            {
                respuesta = dao.EditarProducto(p);
            }
            else
            {
                respuesta = dao.InsertarProducto(p);
            }

            if (respuesta)
            {
                MessageBox.Show("Operación realizada correctamente");
                this.Close();
            }
            else
            {
                MessageBox.Show("Error en la operación");
            }
        }
    }
}
