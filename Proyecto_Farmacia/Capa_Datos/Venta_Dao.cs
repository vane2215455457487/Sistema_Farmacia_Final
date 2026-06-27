using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Farmacia.Capa_Datos
{
    
    public class Venta_Dao
    {
        Conexion cn = new Conexion();

        public int InsertarVenta(int idCliente, decimal total)
        {
            SqlCommand cmd = new SqlCommand("SP_INSERTAR_VENTA", cn.AbrirConexion());

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdCliente", idCliente);
            cmd.Parameters.AddWithValue("@Total", total);

            int idVenta = Convert.ToInt32(cmd.ExecuteScalar());

            cn.CerrarConexion();
            return idVenta;
        }

        public bool InsertarDetalleVenta(
            int idVenta,
            int idProducto,
            int cantidad,
            decimal precio,
            decimal subTotal)
        {
            SqlCommand cmd = new SqlCommand("SP_INSERTAR_DETALLE_VENTA", cn.AbrirConexion());

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdVenta", idVenta);
            cmd.Parameters.AddWithValue("@IdProducto", idProducto);
            cmd.Parameters.AddWithValue("@Cantidad", cantidad);
            cmd.Parameters.AddWithValue("@Precio", precio);
            cmd.Parameters.AddWithValue("@SubTotal", subTotal);

            int filas = cmd.ExecuteNonQuery();

            cn.CerrarConexion();
            return filas > 0;
        }





    }

}

