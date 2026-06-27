using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Proyecto_Farmacia.Capa_Datos
{
    public class Conexion
    {

        private SqlConnection cn;

        public Conexion()
        {
            cn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cn"].ConnectionString
            );
        }

        public SqlConnection AbrirConexion()
        {
            if (cn.State == System.Data.ConnectionState.Closed)
            {
                cn.Open();
            }

            return cn;
        }

        public SqlConnection CerrarConexion()
        {
            if (cn.State == System.Data.ConnectionState.Open)
            {
                cn.Close();
            }

            return cn;
        }

    }
}


