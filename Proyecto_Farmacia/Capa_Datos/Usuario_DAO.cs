using Proyecto_Farmacia.Capa_Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Farmacia.Capa_Datos
{
    public class Usuario_DAO
    {

        Conexion conexion = new Conexion();

        public Usuario Login(string usuario, string clave)
        {
            Usuario u = null;

            SqlCommand cmd = new SqlCommand("SP_LOGIN", conexion.AbrirConexion());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Usuario", usuario);
            cmd.Parameters.AddWithValue("@Clave", clave);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                u = new Usuario();

                u.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                u.NombreUsuario = dr["Usuario"].ToString();
                u.Rol = dr["Rol"].ToString();
            }

            dr.Close();
            conexion.CerrarConexion();

            return u;
        }

    }
}
