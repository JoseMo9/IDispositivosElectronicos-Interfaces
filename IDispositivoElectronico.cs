using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DispositivosApp
{
    public interface IDispositivoElectronico
    {
        void Encender();
        void Apagar();
        void MostrarEstado();
    }
}

