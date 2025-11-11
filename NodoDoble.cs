using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace producto_2_primerintento_
{
    internal class NodoDoble
    {
         
        public Libro Dato;
        public NodoDoble Siguiente;
        public NodoDoble Anterior;

        public NodoDoble(Libro dato)// Constructor de la clase NodoDoble
        {
            Dato = dato;// Asigna el dato del nodo
            Siguiente = null;// Inicializa el siguiente nodo como nulo
            Anterior = null;// Inicializa el nodo anterior como nulo
        }
    }
}
