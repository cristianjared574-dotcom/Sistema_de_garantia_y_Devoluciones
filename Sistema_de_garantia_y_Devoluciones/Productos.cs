using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_garantia_y_Devoluciones
{
    internal class Productos
    {
        //atributos
        protected string nombre_producto;
        protected float precio_producto;
        protected string codigo_producto;

        //constructor
        public Productos()
        {
            nombre_producto = "";
            codigo_producto = "";
            precio_producto = 0;
        }
        public Productos(string nombreProducto, string codigoProducto, float precioProducto)
        {
            this.nombre_producto = nombreProducto;
            this.codigo_producto = codigoProducto;
            precio_producto = precioProducto;
        }

        //propiedades
        public string Nombreproductos
        {
            get { return nombre_producto; }
            set { nombre_producto = value; }
        }
        public float PrecioProducto
        {
            get { return precio_producto; }
            set
            {
                if (value > 0)
                {
                    precio_producto = value;
                }
                else
                {
                    precio_producto = -1;
                }
            }
        }

        //metodo 
        public virtual string MensajeProducto()
        {
            return $"Evaluando producto: {nombre_producto}. Codigo: {codigo_producto}";
        }
        //metodo reembolso
        public virtual float CalcularReembolso()
        {
            return precio_producto; 
        }
    }
}
