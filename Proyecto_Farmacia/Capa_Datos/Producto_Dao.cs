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
    public class Producto_Dao
    {

        Conexion cn = new Conexion();


        public DataTable ListarProductos()
        {
            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand(
                "SP_LISTAR_PRODUCTOS",
                cn.AbrirConexion()
            );

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);

            cn.CerrarConexion();

            return dt;
        }


        public DataTable BuscarProducto(string nombre)
        {
            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand(
                "SP_BUSCAR_PRODUCTO",
                cn.AbrirConexion()
            );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Nombre",
                nombre
            );

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);

            cn.CerrarConexion();

            return dt;
        }



        public bool InsertarProducto(Producto p)
        {
            SqlCommand cmd = new SqlCommand(
                "SP_INSERTAR_PRODUCTO",
                cn.AbrirConexion()
            );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@Categoria", p.Categoria);
            cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
            cmd.Parameters.AddWithValue("@PrecioVenta", p.PrecioVenta);
            cmd.Parameters.AddWithValue("@Stock", p.Stock);
            cmd.Parameters.AddWithValue("@FechaVencimiento", p.FechaVencimiento);

            int filas = cmd.ExecuteNonQuery();

            cn.CerrarConexion();

            return filas > 0;
        }



        public bool EditarProducto(Producto p)
        {
            SqlCommand cmd = new SqlCommand(
                "SP_EDITAR_PRODUCTO",
                cn.AbrirConexion()
            );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdProducto", p.IdProducto);
            cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@Categoria", p.Categoria);
            cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
            cmd.Parameters.AddWithValue("@PrecioVenta", p.PrecioVenta);
            cmd.Parameters.AddWithValue("@Stock", p.Stock);
            cmd.Parameters.AddWithValue("@FechaVencimiento", p.FechaVencimiento);

            int filas = cmd.ExecuteNonQuery();

            cn.CerrarConexion();

            return filas > 0;
        }




        public bool EliminarProducto(int idProducto)
        {
            SqlCommand cmd = new SqlCommand(
                "SP_ELIMINAR_PRODUCTO",
                cn.AbrirConexion()
            );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@IdProducto",
                idProducto
            );

            int filas = cmd.ExecuteNonQuery();

            cn.CerrarConexion();

            return filas > 0;
        }







        public DataTable ProductosPorVencer()
        {
            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand(
                "SP_PRODUCTOS_POR_VENCER",
                cn.AbrirConexion()
            );

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);

            cn.CerrarConexion();

            return dt;
        }



        public DataTable ProductosStockBajo()
        {
            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand(
                "SP_PRODUCTOS_STOCK_BAJO",
                cn.AbrirConexion()
            );

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);

            cn.CerrarConexion();

            return dt;
        }


    }

    
 }
