using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Net;

namespace Datos
{
    public class ConexionSQL
    {
        static string conexionstring = "server= localhost; database= Indumentaria_Textil;" + "integrated security= true";
        SqlConnection con = new SqlConnection(conexionstring);

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int ConsultaLoginAdministrador(string Usuario, string Contraseña)
        {
            int count;
            con.Open();

            // Observa que usamos COLLATE para forzar comparación case-sensitive
            // 'SQL_Latin1_General_CP1_CS_AS' es una collation sensible a mayúsculas.
            // Ajusta "MenuAdministradorEmpleado" a tu tabla real.
            string Query = @"
            SELECT COUNT (*) FROM LoginAdministrador WHERE Usuario COLLATE SQL_Latin1_General_CP1_CS_AS = @Usuario AND Contraseña COLLATE SQL_Latin1_General_CP1_CS_AS = @Contraseña";

            // Usamos parámetros para evitar inyección y problemas de comillas
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@Usuario", Usuario);
            cmd.Parameters.AddWithValue("@Contraseña", Contraseña);

            count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();
            return count;
        }

        public int ConsultaLoginEmpleado(string Usuario, string Contraseña)
        {
            int count;
            con.Open();

            // Observa que usamos COLLATE para forzar comparación case-sensitive
            // 'SQL_Latin1_General_CP1_CS_AS' es una collation sensible a mayúsculas.
            // Ajusta "MenuAdministradorEmpleado" a tu tabla real.
            string Query = @"
            SELECT COUNT (*) FROM MenuAdministradorEmpleado WHERE Usuario COLLATE SQL_Latin1_General_CP1_CS_AS = @Usuario AND Contraseña COLLATE SQL_Latin1_General_CP1_CS_AS = @Contraseña";

            // Usamos parámetros para evitar inyección y problemas de comillas
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@Usuario", Usuario);
            cmd.Parameters.AddWithValue("@Contraseña", Contraseña);

            count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();
            return count;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        public int AgregarProductoStockAdministrador(int Cantidad, decimal Precio, string Color, string Tipo, string Estilo, string Tela, string Tamaño)
        {
            int resultado = 0;

            try
            {
                // Verificar si la conexión está cerrada antes de abrirla
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                // Usar parámetros para evitar la inyección SQL
                string query = "INSERT INTO MenuAdministradorStock (Cantidad, Precio, Color , Producto, Estilo, Tela, Tamaño) VALUES (@Cantidad, @Precio, @Color, @Producto, @Estilo, @Tela, @Tamaño)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Cantidad", Cantidad);
                cmd.Parameters.AddWithValue("@Precio", Precio);
                cmd.Parameters.AddWithValue("@Color", Color);
                cmd.Parameters.AddWithValue("@Producto", Tipo);
                cmd.Parameters.AddWithValue("@Estilo", Estilo);
                cmd.Parameters.AddWithValue("@Tela", Tela);
                cmd.Parameters.AddWithValue("@Tamaño", Tamaño);

                resultado = cmd.ExecuteNonQuery();
            }
            finally
            {
                // Verificar si la conexión está abierta antes de cerrarla
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return resultado;
        }

        public int ActualizarProductoStockAdministrador(int Id, int Cantidad, decimal Precio, string Color, string Tipo, string Estilo, string Tela, string Tamaño)
        {
            int resultado = 0;

            try
            {
                // Verificar si la conexión está cerrada antes de abrirla
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                // Usar parámetros para evitar la inyección SQL
                string query = "UPDATE MenuAdministradorStock SET Cantidad = @Cantidad, Precio= @Precio, Color = @Color, Producto = @Producto, Estilo = @Estilo, Tela = @Tela, Tamaño = @Tamaño WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);

                // Agregar parámetros con los valores proporcionados
                cmd.Parameters.AddWithValue("@Id", Id);
                cmd.Parameters.AddWithValue("@Cantidad", Cantidad);
                cmd.Parameters.AddWithValue("@Precio", Precio);
                cmd.Parameters.AddWithValue("@Color", Color);
                cmd.Parameters.AddWithValue("@Producto", Tipo);
                cmd.Parameters.AddWithValue("@Estilo", Estilo);
                cmd.Parameters.AddWithValue("@Tela", Tela);
                cmd.Parameters.AddWithValue("@Tamaño", Tamaño);

                // Ejecutar la consulta
                resultado = cmd.ExecuteNonQuery();
            }
            finally
            {
                // Verificar si la conexión está abierta antes de cerrarla
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return resultado;
        }

        public int EliminarProductoStockAdministrador(int id)
        {
            int resultado = 0;

            try
            {
                // Verificar si la conexión está cerrada antes de abrirla
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                // Usar un parámetro en lugar de concatenar el valor directamente en la consulta
                string query = "DELETE FROM MenuAdministradorStock WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                resultado = cmd.ExecuteNonQuery();
            }
            finally
            {
                // Verificar si la conexión está abierta antes de cerrarla
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return resultado;
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int AgregarEmpleadoAdministrador(string Nombre, string Apellido, string Usuario, string Contraseña)
        {
            int flag = 0;
            con.Open();
            string query = "INSERT INTO MenuAdministradorEmpleado (Nombre, Apellido, Usuario, Contraseña, FechaDeRegistro) " + "VALUES (@Nombre, @Apellido, @Usuario, @Contraseña, GETDATE())"; // Fecha de registro con GETDATE()
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Nombre", Nombre);
            cmd.Parameters.AddWithValue("@Apellido", Apellido);
            cmd.Parameters.AddWithValue("@Usuario", Usuario);
            cmd.Parameters.AddWithValue("@Contraseña", Contraseña);

            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }

        public int ActualizarEmpleadoAdministrador(int Id, string Nombre, string Apellido, string Usuario, string Contraseña)
        {
            int flag = 0;
            con.Open();
            string query = "UPDATE MenuAdministradorEmpleado " + "SET Nombre = @Nombre, Apellido = @Apellido, Usuario = @Usuario, Contraseña = @Contraseña, FechaDeModificacion = GETDATE() " + "WHERE Id = @Id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", Id);
            cmd.Parameters.AddWithValue("@Nombre", Nombre);
            cmd.Parameters.AddWithValue("@Apellido", Apellido);
            cmd.Parameters.AddWithValue("@Usuario", Usuario);
            cmd.Parameters.AddWithValue("@Contraseña", Contraseña);

            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }

        public int EliminarEmpleadoAdministrador(int Id)
        {
            int resultado;
            using (SqlConnection con = new SqlConnection("server= localhost; database= Indumentaria_Textil; integrated security= true"))
            {
                con.Open();
                string query = "DELETE FROM MenuAdministradorEmpleado WHERE Id= @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", Id);
                resultado = cmd.ExecuteNonQuery();
            }
            return resultado;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int AgregarProveedorAdministrador(string RazonSocial, int CantidadDeProductos, string Descripcion, decimal Precio, string Telefono, string Direccion, DateTime FechaEntrega)
        {
            int flag = 0;
            con.Open();
            string query = "INSERT INTO MenuAdministradorProveedores (Fecha ,RazonSocial, Direccion, Telefono, Descripcion, Cantidad, Precio) " + "VALUES (@Fecha ,@RazonSocial, @Direccion, @Telefono, @Descripcion, @Cantidad, @Precio)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Cantidad", CantidadDeProductos);
            cmd.Parameters.AddWithValue("@Precio", Precio);
            cmd.Parameters.AddWithValue("@Telefono", Telefono);
            cmd.Parameters.AddWithValue("@Direccion", Direccion);
            cmd.Parameters.AddWithValue("@RazonSocial", RazonSocial);
            cmd.Parameters.AddWithValue("@Fecha", FechaEntrega);
            cmd.Parameters.AddWithValue("@Descripcion", Descripcion);

            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }

        public int ActualizarProveedorAdministrador(int Id, string RazonSocial, int CantidadDeProductos, string Descripcion, decimal Precio, string Telefono, string Direccion, DateTime FechaEntrega)
        {
            int flag = 0;
            con.Open();
            string query = "UPDATE MenuAdministradorProveedores " + "SET Cantidad = @Cantidad, Precio = @Precio, Telefono = @Telefono, Direccion = @Direccion, RazonSocial = @RazonSocial, Fecha = @Fecha, Descripcion = @Descripcion " + " WHERE Id = @Id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", Id);
            cmd.Parameters.AddWithValue("@Stock", CantidadDeProductos);
            cmd.Parameters.AddWithValue("@Precio", Precio);
            cmd.Parameters.AddWithValue("@Telefono", Telefono);
            cmd.Parameters.AddWithValue("@Direccion", Direccion);
            cmd.Parameters.AddWithValue("@RazonSocial", RazonSocial);
            cmd.Parameters.AddWithValue("@Fecha", FechaEntrega);
            cmd.Parameters.AddWithValue("@Descripcion", Descripcion);
            cmd.Parameters.AddWithValue("@Cantidad", CantidadDeProductos);

            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }

        public int EliminarProveedorAdministrador(int Id)
        {
            int resultado;
            using (SqlConnection con = new SqlConnection("server= localhost; database= Indumentaria_Textil; integrated security= true"))
            {
                con.Open();
                string query = "DELETE FROM MenuAdministradorProveedores WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", Id);
                resultado = cmd.ExecuteNonQuery();
            }
            return resultado;
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int AgregarCompraEmpleado(string Producto, string Tamaño, string Estilo, string Tela, DateTime FechaVenta, decimal TotalDeVenta, int Cantidad, string Color, string Usuario, string Pago)
        {
            int flag = 0;
            con.Open();
            string query = "INSERT INTO MenuEmpleadoRegistroDeVenta (Usuario, Producto, Tamaño, Estilo, Tela, Color, Cantidad, Pago, Fecha, Total) " +
                           "VALUES (@Usuario, @Producto, @Tamaño, @Estilo, @Tela, @Color, @Cantidad, @Pago, GETDATE(), @Total)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Producto", Producto);
            cmd.Parameters.AddWithValue("@Tamaño", Tamaño);
            cmd.Parameters.AddWithValue("@Estilo", Estilo);
            cmd.Parameters.AddWithValue("@Tela", Tela);
            cmd.Parameters.AddWithValue("@Fecha", FechaVenta);
            cmd.Parameters.AddWithValue("@Total", TotalDeVenta);
            cmd.Parameters.AddWithValue("@Cantidad", Cantidad);
            cmd.Parameters.AddWithValue("@Color", Color);
            cmd.Parameters.AddWithValue("@Usuario", Usuario);
            cmd.Parameters.AddWithValue("@Pago", Pago);

            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int BuscarStockEmpleado(int Cantidad, string Producto, string Estilo, string Tela, string Tamaño)
        {
            int resultado = 0;

            try
            {
                // Verificar si la conexión está cerrada antes de abrirla
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                // Usar parámetros para evitar la inyección SQL
                string query = "INSERT INTO MenuAdministradorStock (Cantidad,Producto,Estilo,Tela,Tamaño) VALUES (@Cantidad, @Producto, @Estilo, @Tela, @Tamaño)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Cantidad", Cantidad);
                cmd.Parameters.AddWithValue("@Producto", Producto);
                cmd.Parameters.AddWithValue("@Estilo", Estilo);
                cmd.Parameters.AddWithValue("@Tela", Tela);
                cmd.Parameters.AddWithValue("@Tamaño", Tamaño);

                resultado = cmd.ExecuteNonQuery();
            }
            finally
            {
                // Verificar si la conexión está abierta antes de cerrarla
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return resultado;
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int DisminuirCantidadStock(string Producto, string Tamaño, string Estilo, string Tela, int CantidadVendida, string Color)
        {
            int flag = 0;

            // Abre la conexión solo si no está abierta
            if (con.State == System.Data.ConnectionState.Closed)
            {
                con.Open();
            }
            string query = "UPDATE MenuAdministradorStock " + "SET Cantidad = Cantidad - @CantidadVendida WHERE Producto = @Producto AND Tamaño = @Tamaño AND Estilo = @Estilo AND Tela = @Tela AND Color = @Color AND Cantidad >= @CantidadVendida";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Producto", Producto);
            cmd.Parameters.AddWithValue("@Tamaño", Tamaño);
            cmd.Parameters.AddWithValue("@Estilo", Estilo);
            cmd.Parameters.AddWithValue("@Tela", Tela);
            cmd.Parameters.AddWithValue("@CantidadVendida", CantidadVendida);
            cmd.Parameters.AddWithValue("@Color", Color);


            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////// 

        public decimal ObtenerPrecioUnitario(string Producto, string Tamaño, string Estilo, string Tela, string Color)
        {
            decimal precio = 0;

            // Abre la conexión si no está abierta
            if (con.State == System.Data.ConnectionState.Closed)
            {
                con.Open();
            }

            // Prepara la consulta para obtener el precio del producto según todos los filtros
            string query = "SELECT Precio FROM MenuAdministradorStock WHERE Producto = @Producto AND Tamaño = @Tamaño AND Estilo = @Estilo AND Tela = @Tela AND Color = @Color";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Producto", Producto);
            cmd.Parameters.AddWithValue("@Tamaño", Tamaño);
            cmd.Parameters.AddWithValue("@Estilo", Estilo);
            cmd.Parameters.AddWithValue("@Tela", Tela);
            cmd.Parameters.AddWithValue("@Color", Color);

            // Ejecuta la consulta y obtiene el resultado
            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                precio = Convert.ToDecimal(result); // Convierte el resultado al tipo decimal
            }

            // Asegura que la conexión se cierre
            if (con.State == System.Data.ConnectionState.Open)
            {
                con.Close();
            }

            return precio;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////// 
    }
}
