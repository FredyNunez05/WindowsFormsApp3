using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class NodoArbol
    {
        public string placa;
        public int nroEspacio;

        public NodoArbol izq = null;
        public NodoArbol der = null;

        public NodoArbol(string p, int espacio)
        {
            placa = p;
            nroEspacio = espacio;
        }
    }
}
