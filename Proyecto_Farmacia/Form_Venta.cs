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
    public partial class Form_Venta : Form
    {

        Cliente_Dao daoCliente = new Cliente_Dao();
        Venta_Dao daoVenta = new Venta_Dao();
        int idClienteActual = 0;

        public Form_Venta()
        {
            InitializeComponent();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            Cliente cliente = daoCliente.BuscarClienteDNI(txtDNI.Text.Trim());

            if (cliente != null)
            {
                idClienteActual = cliente.IdCliente;
                txtNombre.Text = cliente.Nombre;
                txtApellido.Text = cliente.Apellido;
            }
            else
            {
                idClienteActual = 0;

                MessageBox.Show("Cliente no registrado. Ingrese sus datos.");

                txtNombre.Clear();
                txtApellido.Clear();

                txtNombre.Focus();
            }

            
        }

        private void Form_Venta_Load(object sender, EventArgs e)
        {
            dgvDetalleVenta.AllowUserToAddRows = false;

            dgvDetalleVenta.Columns.Add("IdProducto", "IdProducto");
            dgvDetalleVenta.Columns.Add("Producto", "Producto");
            dgvDetalleVenta.Columns.Add("Precio", "Precio");
            dgvDetalleVenta.Columns.Add("Cantidad", "Cantidad");
            dgvDetalleVenta.Columns.Add("SubTotal", "SubTotal");

            dgvDetalleVenta.Columns["IdProducto"].Visible = false;
        }


        private void CalcularTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow fila in dgvDetalleVenta.Rows)
            {
                if (fila.Cells["SubTotal"].Value != null)
                {
                    total += Convert.ToDecimal(
                        fila.Cells["SubTotal"].Value);
                }
            }

            lblTotal.Text = "S/. " + total.ToString("N2");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Form_AgregarProductoVenta frm = new Form_AgregarProductoVenta();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                decimal subtotal = frm.Precio * frm.Cantidad;

                dgvDetalleVenta.Rows.Add(
                    frm.IdProducto,
                    frm.NombreProducto,
                    frm.Precio,
                    frm.Cantidad,
                    subtotal
                );

                CalcularTotal();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDetalleVenta.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto");
                return;
            }

            dgvDetalleVenta.Rows.Remove(dgvDetalleVenta.CurrentRow);

            CalcularTotal();
        }

        private void btnGuardarVenta_Click(object sender, EventArgs e)
        {
            if (txtDNI.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtApellido.Text.Trim() == "")
            {
                MessageBox.Show("Complete los datos del cliente");
                return;
            }

            if (dgvDetalleVenta.Rows.Count == 0)
            {
                MessageBox.Show("Agregue productos a la venta");
                return;
            }

            int idCliente;

            if (idClienteActual == 0)
            {
                Cliente cliente = new Cliente();

                cliente.DNI = txtDNI.Text.Trim();
                cliente.Nombre = txtNombre.Text.Trim();
                cliente.Apellido = txtApellido.Text.Trim();

                idCliente = daoCliente.InsertarClienteRetornarID(cliente);
            }
            else
            {
                idCliente = idClienteActual;
            }

            decimal total = 0;

            foreach (DataGridViewRow fila in dgvDetalleVenta.Rows)
            {
                if (fila.IsNewRow) continue;

                total += Convert.ToDecimal(fila.Cells["SubTotal"].Value);
            }

            int idVenta = daoVenta.InsertarVenta(idCliente, total);

            foreach (DataGridViewRow fila in dgvDetalleVenta.Rows)
            {
                if (fila.IsNewRow) continue;

                daoVenta.InsertarDetalleVenta(
                    idVenta,
                    Convert.ToInt32(fila.Cells["IdProducto"].Value),
                    Convert.ToInt32(fila.Cells["Cantidad"].Value),
                    Convert.ToDecimal(fila.Cells["Precio"].Value),
                    Convert.ToDecimal(fila.Cells["SubTotal"].Value)
                );
            }

            MessageBox.Show("Venta registrada correctamente");

            this.Close();
        }

        private void dgvDetalleVenta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    
}
