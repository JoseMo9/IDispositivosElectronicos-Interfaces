using System;

namespace DispositivosApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instancias precargadas
            var telefono = new Telefono(marca: "Samsung", modelo: "Galaxy S23", estaEncendido: false);
            var laptop = new Laptop(marca: "Dell", modelo: "XPS 15", nivelBateria: 78, estaEncendido: false);

            Console.WriteLine("=== ESTADO INICIAL ===");
            telefono.MostrarEstado();
            laptop.MostrarEstado();

            Console.WriteLine("\n=== ENCENDER DISPOSITIVOS ===");
            telefono.Encender();
            laptop.Encender();

            Console.WriteLine("\n=== ESTADO LUEGO DE ENCENDER ===");
            telefono.MostrarEstado();
            laptop.MostrarEstado();

            Console.WriteLine("\n=== APAGAR DISPOSITIVOS ===");
            telefono.Apagar();
            laptop.Apagar();

            Console.WriteLine("\n=== ESTADO FINAL ===");
            telefono.MostrarEstado();
            laptop.MostrarEstado();

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
