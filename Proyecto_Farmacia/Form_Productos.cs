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
    public partial class Form_Productos : Form
    {
        public bool SoloLectura = false;

        Producto_Dao dao = new Producto_Dao();

        

        public Form_Productos()
        {
            InitializeComponent();
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = dao.ListarProductos();
        }

        private void Form_Productos_Load(object sender, EventArgs e)
        {
            //esto nos ayuda a ocultar los botones cuando sea caja el usuario
            if (SoloLectura)
            {
                btnNuevo.Visible = false;
                btnModificar.Visible = false;
                btnEliminar.Visible = false;
            }
            CargarProductos();
        }

        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvProductos.DataSource = dao.BuscarProducto(
            txtBuscar.Text.Trim()
        );
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Form_CRUDProducto frm = new Form_CRUDProducto();

            frm.ShowDialog();

            CargarProductos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto");
                return;
            }

            Form_CRUDProducto frm = new Form_CRUDProducto();

            frm.EsEdicion = true;

            frm.IdProducto =
                Convert.ToInt32(
                    dgvProductos.CurrentRow.Cells["IdProducto"].Value
                );

            frm.txtNombre.Text =
                dgvProductos.CurrentRow.Cells["Nombre"].Value.ToString();

            frm.txtCategoria.Text =
                dgvProductos.CurrentRow.Cells["Categoria"].Value.ToString();

            frm.txtPrecioCompra.Text =
                dgvProductos.CurrentRow.Cells["PrecioCompra"].Value.ToString();

            frm.txtPrecioVenta.Text =
                dgvProductos.CurrentRow.Cells["PrecioVenta"].Value.ToString();

            frm.txtStock.Text =
                dgvProductos.CurrentRow.Cells["Stock"].Value.ToString();

            frm.dtpVencimiento.Value =
                Convert.ToDateTime(
                    dgvProductos.CurrentRow.Cells["FechaVencimiento"].Value
                );

            frm.ShowDialog();

            CargarProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show(
                    "Seleccione un producto"
                );

                return;
            }

            DialogResult respuesta =
                MessageBox.Show(
                    "¿Desea eliminar el producto seleccionado?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (respuesta == DialogResult.No)
            {
                return;
            }

            int idProducto =
                Convert.ToInt32(
                    dgvProductos.CurrentRow.Cells["IdProducto"].Value
                );

            bool eliminado =
                dao.EliminarProducto(idProducto);

            if (eliminado)
            {
                MessageBox.Show(
                    "Producto eliminado correctamente"
                );

                CargarProductos();
            }
            else
            {
                MessageBox.Show(
                    "No se pudo eliminar"
                );
            }
        }

        
    }
}
