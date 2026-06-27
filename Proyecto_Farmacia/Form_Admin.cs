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
    public partial class Form_Admin : Form
    {
        public Form_Admin()
        {
            InitializeComponent();
        }

        private void AbrirFormulario(Form formulario)
        {
            panelContenedor.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelContenedor.Controls.Add(formulario);
            formulario.Show();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Form_Productos());
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Form_Cliente());
        }

        private void btnVenta_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Form_Venta());
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Form_Vencimiento());
        }

        private void panelContenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
