using System;

namespace MaquinaCafeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var maquina = new MaquinaCafe();

            Console.WriteLine("=== Máquina de Café ITLA ===\n");
            Console.WriteLine("Menú disponible:");
            foreach (var item in maquina.ObtenerMenu())
            {
                Console.WriteLine($"  {item.Value.Nombre} - RD$ {item.Value.Precio} (Stock: {item.Value.Stock})");
            }

            Console.WriteLine("\nInsertando RD$150...");
            maquina.InsertarMoneda(150);
            Console.WriteLine($"Saldo actual: RD$ {maquina.Saldo}");

            Console.WriteLine("\nSeleccionando 'Cafe'...");
            bool exito = maquina.SeleccionarBebida("Cafe");
            Console.WriteLine(exito ? "¡Bebida dispensada!" : "No se pudo dispensar la bebida.");

            int cambio = maquina.ObtenerCambio();
            Console.WriteLine($"Cambio entregado: RD$ {cambio}");
        }
    }
}