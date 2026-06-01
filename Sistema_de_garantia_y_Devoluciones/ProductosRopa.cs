using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_garantia_y_Devoluciones
{
    internal class ProductosRopa:Productos
    {
        private bool TieneEtiqueta;

        public ProductosRopa(string NombreProducto, float precioProducto, string codigoProducto, bool etiqueta) : base(NombreProducto, codigoProducto, precioProducto)
        {
            this.TieneEtiqueta = etiqueta;
        }

        public bool Producto_prenda
        {
            get { return TieneEtiqueta; }
            set { TieneEtiqueta = value; }
        }
        // metodo
        public override string MensajeProducto()
        {
            string etiqueta;

            if (TieneEtiqueta == true)
            {
                etiqueta = "Sí";
            }
            else
            {
                etiqueta = "No";
            }

            return $"Prenda de Vestir: {nombre_producto}. ¿Conserva etiquetas originales ?: {etiqueta}.";
            
        }
    }
}
