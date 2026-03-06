using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocios
{
    public class ConexionSQLN
    {
        ConexionSQL cn = new ConexionSQL();

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int conSQLAdministrador(string user, string pass)
        {
            return cn.ConsultaLoginAdministrador(user, pass);
        }

        public int conSQLEmpleado(string user, string pass)
        {
            return cn.ConsultaLoginEmpleado(user, pass);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int conSQLStockAgregar(int cantidad, decimal precio, string color, string tipo, string estilo, string tela, string tamaño)
        {
            return cn.AgregarProductoStockAdministrador(cantidad, precio, color, tipo, estilo, tela, tamaño);
        }

        public int conSQLStockActualizar(int id, int cantidad, decimal precio, string color, string tipo, string estilo, string tela, string tamaño)
        {
            return cn.ActualizarProductoStockAdministrador(id, cantidad, precio, color, tipo, estilo, tela, tamaño);
        }

        public int conSQLStockEliminar(int id)
        {
            return cn.EliminarProductoStockAdministrador(id);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int conSQLEmpleadoAgregar(string nombre, string apellido, string usuario, string contraseña)
        {
            return cn.AgregarEmpleadoAdministrador(nombre, apellido, usuario, contraseña);
        }

        public int conSQLEmpleadoActualizar(int id, string nombre, string apellido, string usuario, string contraseña)
        {
            return cn.ActualizarEmpleadoAdministrador(id, nombre, apellido, usuario, contraseña);
        }

        public int conSQLEmpleadoEliminar(int id)
        {
            return cn.EliminarEmpleadoAdministrador(id);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        public int conSQLProveedorAgregar(string razonsocial,int cantidaddeproductos,  string descripcion, decimal precio, string telefono, string direccion, DateTime fechaentrega)
        {
            return cn.AgregarProveedorAdministrador(razonsocial, cantidaddeproductos, descripcion, precio, telefono, direccion, fechaentrega);
        }

        public int conSQLProveedorActualizar(int id, string razonsocial,int cantidaddeproductos, string descripcion, decimal precio, string telefono, string direccion, DateTime fechaentrega)
        {
            return cn.ActualizarProveedorAdministrador(id, razonsocial, cantidaddeproductos, descripcion, precio, telefono, direccion, fechaentrega);
        }

        public int conSQLProveedorEliminar(int id)
        {
            return cn.EliminarProveedorAdministrador(id);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int conSQLComprarEmpleado(string producto, string tamaño, string estilo, string tela, DateTime fechaventa, decimal totaldeventa, int cantidad, string color, string usuario, string pago)
        {
            return cn.AgregarCompraEmpleado(producto, tamaño, estilo, tela, fechaventa,totaldeventa, cantidad, color, usuario, pago);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public int conSQLStockBuscar(int cantidad, string producto, string estilo, string tela, string tamaño)
        {
            return cn.BuscarStockEmpleado(cantidad, producto, estilo, tela, tamaño);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
       
        public int conSQLStockRestar(string producto, string tamaño, string estilo, string tela, int cantidadvendida, string color)
        {
            return cn.DisminuirCantidadStock(producto, tamaño, estilo, tela, cantidadvendida, color);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public decimal conSQLPrecio(string producto, string tamaño, string estilo, string tela, string color)
        {
            return cn.ObtenerPrecioUnitario(producto, tamaño, estilo, tela, color);
        }
    }
}
