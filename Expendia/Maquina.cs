using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Expendia
{
    /*Justificacion:
     *Se usa float para manejar precios con decimales.
     *Los atributos son privados para aplicar encapsulamiento, asi el inventario no puede modificarse directamente desde main
     *Solo puede cambiar mediante los metodos Comprar y surtir donde existen validaciones para evitar errores.
     *Se usa int para el inventario porque las piezas son enteras.
     */
    public class Producto
    {
        //Atributos 
        private string nombre;
        private float precio;
        private int stock;
        //Constructor
        public Producto(string nombre, float precio, int stock)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.stock = stock;
        }
        //Metodo para mostrar producto 
        public string MostrarProducto()
        {
            return nombre +"  Precio: $" + precio +"  Stock: " + stock;
        }
        //Metodo de compra
        public string Comprar(int cantidad)
        {
            if (cantidad <= stock && cantidad > 0)
            {   
                float total = cantidad * precio;

                stock =  stock - cantidad;

                return "Compra realizada. Total: $" + total;
            }
            return "No hay suficiente inventario.";
        }

        //Metodo para surtir
        public string Surtir(int cantidad)
        {
            if (cantidad > 0)
            {
                stock = stock + cantidad;

                return "Inventario actualizado.";
            }
            return "Cantidad invalida.";
        }
    }
}
    

    

