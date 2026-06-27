using Proyecto_Farmacia;
using Proyecto_Farmacia.Capa_Datos;
using Proyecto_Farmacia.Capa_Entidad;
using SistemaFarmacia;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Final_FP
{
    public partial class Form_inicio_sesion : Form
    {



        public Form_inicio_sesion()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Usuario_DAO dao = new Usuario_DAO();

            Usuario usuario = dao.Login(
                txtUsuario.Text.Trim(),
                txtClave.Text.Trim()
            );

            if (usuario == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
                return;
            }

            Form frm = null;

            switch (usuario.Rol)
            {
                case "ADMIN":
                    frm = new Form_Admin();
                    break;

                case "CAJA":
                    frm = new Form_Caja();
                    break;

                case "ALMACEN":
                    frm = new Form_Almacen();
                    break;
            }

            frm.Show();
            this.Hide();



        }

        private void Form_inicio_sesion_Load(object sender, EventArgs e)
        {

        }
    }
}

