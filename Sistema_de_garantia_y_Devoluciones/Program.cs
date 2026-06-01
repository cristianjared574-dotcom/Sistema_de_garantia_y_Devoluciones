using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_garantia_y_Devoluciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            // Lista genérica de la clase base
            List<Productos> devoluciones = new List<Productos>();

            devoluciones.Add(new Productos_electronicos("Laptop HP", 15000, "E001", 8));
            devoluciones.Add(new Productos_electronicos("Smart TV Samsung", 12000,"E002", 18));
            devoluciones.Add(new ProductosRopa("Playera Deportiva", 450, "R001", true));
            devoluciones.Add(new ProductosRopa("Pantalón de Mezclilla", 800, "R002", false));

            float totalReembolso = 0;

            Console.WriteLine("**** PROCESAMIENTO DE DEVOLUCIONES ****\n");

            foreach (var producto in devoluciones)
            {
                Console.WriteLine(producto.MensajeProducto());

                float reembolso = producto.CalcularReembolso();

                // Regla especial para electrónicos
                if (producto is Productos_electronicos electronico && electronico.MesesUso > 12)
                {
                    Console.WriteLine("[GARANTÍA RECHAZADA: El periodo de cobertura ha expirado]");
                    reembolso = 0;
                }

                Console.WriteLine($"Reembolso del artículo: ${reembolso}");
                Console.WriteLine();

                totalReembolso += reembolso;
            }

            Console.WriteLine($"TOTAL A REEMBOLSAR: ${totalReembolso}");
        }
    }
}
    

