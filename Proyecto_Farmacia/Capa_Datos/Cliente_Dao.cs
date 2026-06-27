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
    public class Cliente_Dao
    {
        Conexion cn = new Conexion();


        public DataTable ListarClientes()
        {
            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand("SP_LISTAR_CLIENTES", cn.AbrirConexion());

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);

            cn.CerrarConexion();

            return dt;
        }


        public Cliente BuscarClienteDNI(string dni)
        {
            Cliente cliente = null;

            SqlCommand cmd = new SqlCommand("SP_BUSCAR_CLIENTE_DNI", cn.AbrirConexion());

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DNI", dni);


            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                cliente = new Cliente();

                cliente.IdCliente = Convert.ToInt32(dr["IdCliente"]);

                cliente.DNI = dr["DNI"].ToString();

                cliente.Nombre = dr["Nombre"].ToString();

                cliente.Apellido = dr["Apellido"].ToString();
            }

            dr.Close();

            cn.CerrarConexion();

            return cliente;
        }



        public int InsertarClienteRetornarID(Cliente cliente)
        {
            SqlCommand cmd = new SqlCommand("SP_INSERTAR_CLIENTE_RETORNAR_ID",cn.AbrirConexion());

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DNI", cliente.DNI);
            cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", cliente.Apellido);

            int idCliente = Convert.ToInt32(cmd.ExecuteScalar());

            cn.CerrarConexion();
            return idCliente;
        }






    }

   

 }
