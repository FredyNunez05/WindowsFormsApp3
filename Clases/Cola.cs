using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Cola
    {
        public Nodo frente = null;
        public Nodo final = null;

        public void Encolar(Vehiculo v)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = v;

            if (frente == null)
                frente = nuevo;
            else
                final.sig = nuevo;

            final = nuevo;
        }

        public Vehiculo Desencolar()
        {
            Vehiculo aux = null;

            if (frente != null)
            {
                aux = frente.dato;
                frente = frente.sig;
            }

            return aux;
        }

        public bool EstaVacia()
        {
            return frente == null;
        }
    }
}
