using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class NodoDoble
    {
        public int nroEspacio;
        public Vehiculo dato = null;

        public NodoDoble sig = null;
        public NodoDoble ant = null;

        public NodoDoble(int nro)
        {
            nroEspacio = nro;
        }
    }
}
