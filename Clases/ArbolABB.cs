using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ArbolABB
    {
        public NodoArbol raiz = null;

        public void Insertar(string placa, int espacio)
        {
            NodoArbol nuevo = new NodoArbol(placa, espacio);

            if (raiz == null)
            {
                raiz = nuevo;
            }
            else
            {
                NodoArbol aux = raiz;
                NodoArbol padre;

                while (aux != null)
                {
                    padre = aux;

                    if (string.Compare(placa, aux.placa) < 0)
                    {
                        aux = aux.izq;

                        if (aux == null)
                        {
                            padre.izq = nuevo;
                            break;
                        }
                    }
                    else
                    {
                        aux = aux.der;

                        if (aux == null)
                        {
                            padre.der = nuevo;
                            break;
                        }
                    }
                }
            }
        }

        public void Eliminar(string placa)
        {
            raiz = EliminarRecursivo(raiz, placa);
        }

        private NodoArbol EliminarRecursivo(NodoArbol nodo, string placa)
        {
            if (nodo == null)
                return null;

            int comp = string.Compare(placa, nodo.placa);

            if (comp < 0)
            {
                nodo.izq = EliminarRecursivo(nodo.izq, placa);
            }
            else if (comp > 0)
            {
                nodo.der = EliminarRecursivo(nodo.der, placa);
            }
            else
            {
                if (nodo.izq == null && nodo.der == null)
                    return null;

                if (nodo.izq == null)
                    return nodo.der;

                if (nodo.der == null)
                    return nodo.izq;

                NodoArbol sucesor = ObtenerMinimo(nodo.der);

                nodo.placa = sucesor.placa;
                nodo.nroEspacio = sucesor.nroEspacio;

                nodo.der = EliminarRecursivo(nodo.der, sucesor.placa);
            }

            return nodo;
        }

        private NodoArbol ObtenerMinimo(NodoArbol nodo)
        {
            while (nodo.izq != null)
            {
                nodo = nodo.izq;
            }

            return nodo;
        }

        public int BuscarEspacio(string placaBusqueda)
        {
            NodoArbol temp = raiz;

            while (temp != null)
            {
                int comp = string.Compare(placaBusqueda, temp.placa);

                if (comp == 0)
                    return temp.nroEspacio;
                else if (comp < 0)
                    temp = temp.izq;
                else
                    temp = temp.der;
            }

            return -1;
        }
    }
}
