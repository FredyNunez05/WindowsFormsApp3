using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaDoble
    {
        public NodoDoble primero = null;
        public NodoDoble ultimo = null;

        public ListaDoble(int cantidadEspacios)
        {
            for (int i = 1; i <= cantidadEspacios; i++)
            {
                NodoDoble nuevo = new NodoDoble(i);

                if (primero == null)
                {
                    primero = nuevo;
                    ultimo = nuevo;
                }
                else
                {
                    ultimo.sig = nuevo;
                    nuevo.ant = ultimo;
                    ultimo = nuevo;
                }
            }
        }

        public NodoDoble BuscarEspacioLibre()
        {
            NodoDoble temp = primero;

            while (temp != null)
            {
                if (temp.dato == null)
                    return temp;

                temp = temp.sig;
            }

            return null;
        }

        public Vehiculo LiberarEspacio(int nro)
        {
            NodoDoble temp = primero;

            while (temp != null)
            {
                if (temp.nroEspacio == nro)
                {
                    if (temp.dato != null)
                    {
                        Vehiculo v = temp.dato;
                        temp.dato = null;
                        return v;
                    }

                    break;
                }

                temp = temp.sig;
            }

            return null;
        }

        public void MostrarMapa()
        {
            NodoDoble temp = primero;

            Console.WriteLine("\n=== MAPA DEL ESTACIONAMIENTO ===");

            while (temp != null)
            {
                string estado = (temp.dato == null)
                    ? "LIBRE"
                    : $"OCUPADO {temp.dato}";

                Console.WriteLine($"Espacio {temp.nroEspacio}: {estado}");

                temp = temp.sig;
            }

            Console.WriteLine("=================================");
        }
    }
}
