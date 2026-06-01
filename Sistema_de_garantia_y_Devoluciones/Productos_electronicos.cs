using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_garantia_y_Devoluciones
{
    internal class Productos_electronicos : Productos
    {
        private int meses_uso;

        //constructor
        public Productos_electronicos(string NombreProducto, float precioProducto, string codigoProducto, int mesesUso) : base(NombreProducto, codigoProducto,precioProducto)
        {
            this.meses_uso = mesesUso;
        }
        //propiedades
        public int MesesUso
        {
            get { return meses_uso; }
            set
            {
                if (value > 0)
                {
                    meses_uso = value;
                }
            }
        }
        //metodo
        public override string MensajeProducto()
        {
            return $"Dispositivo Electronico: {Nombreproductos}. Tiempo en uso previo: {meses_uso} meses.";
        }
    }
}
