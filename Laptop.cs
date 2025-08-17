using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace DispositivosApp
{
    public class Laptop : IDispositivoElectronico
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; private set; }

        private int _nivelBateria;
        public int NivelBateria
        {
            get => _nivelBateria;
            set
            {
                if (value < 0) _nivelBateria = 0;
                else if (value > 100) _nivelBateria = 100;
                else _nivelBateria = value;
            }
        }

        public Laptop(string marca, string modelo, int nivelBateria = 100, bool estaEncendido = false)
        {
            Marca = marca;
            Modelo = modelo;
            NivelBateria = nivelBateria;
            EstaEncendido = estaEncendido;
        }

        public void Encender()
        {
            if (!EstaEncendido)
            {
                EstaEncendido = true;
                Console.WriteLine($"[LAPTOP] {Marca} {Modelo} encendida.");
            }
            else
            {
                Console.WriteLine($"[LAPTOP] {Marca} {Modelo} ya estaba encendida.");
            }
        }

        public void Apagar()
        {
            if (EstaEncendido)
            {
                EstaEncendido = false;
                Console.WriteLine($"[LAPTOP] {Marca} {Modelo} apagada.");
            }
            else
            {
                Console.WriteLine($"[LAPTOP] {Marca} {Modelo} ya estaba apagada.");
            }
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "Encendida" : "Apagada";
            Console.WriteLine($"[LAPTOP] Marca: {Marca}, Modelo: {Modelo}, Estado: {estado}, Batería: {NivelBateria}%");
        }
    }
}

