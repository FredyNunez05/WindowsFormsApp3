using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pila
    {
        public Nodo cima = null;

        public void Apilar(Vehiculo v)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = v;

            if (cima == null)
                cima = nuevo;
            else
            {
                nuevo.sig = cima;
                cima = nuevo;
            }
        }

        public void MostrarHistorial()
        {
            Nodo temp = cima;

            if (temp == null)
            {
                Console.WriteLine("Historial vacío.");
                return;
            }

            while (temp != null)
            {
                Console.WriteLine($"<- Salió Auto: {temp.dato.placa}");
                temp = temp.sig;
            }
        }
    }
}
