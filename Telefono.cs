using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace DispositivosApp
{
    public class Telefono : IDispositivoElectronico
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; private set; }

        public Telefono(string marca, string modelo, bool estaEncendido = false)
        {
            Marca = marca;
            Modelo = modelo;
            EstaEncendido = estaEncendido;
        }

        public void Encender()
        {
            if (!EstaEncendido)
            {
                EstaEncendido = true;
                Console.WriteLine($"[TELÉFONO] {Marca} {Modelo} encendido.");
            }
            else
            {
                Console.WriteLine($"[TELÉFONO] {Marca} {Modelo} ya estaba encendido.");
            }
        }

        public void Apagar()
        {
            if (EstaEncendido)
            {
                EstaEncendido = false;
                Console.WriteLine($"[TELÉFONO] {Marca} {Modelo} apagado.");
            }
            else
            {
                Console.WriteLine($"[TELÉFONO] {Marca} {Modelo} ya estaba apagado.");
            }
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "Encendido" : "Apagado";
            Console.WriteLine($"[TELÉFONO] Marca: {Marca}, Modelo: {Modelo}, Estado: {estado}");
        }
    }
}
