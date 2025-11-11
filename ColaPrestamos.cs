using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace producto_2_primerintento_
{
    internal class ColaPrestamos
    {
        private Queue<string> cola = new Queue<string>();

        public void Encolar(string nombre)
        {
            try
            {
                cola.Enqueue(nombre);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al encolar: " + ex.Message);
            }
        }

        public string Desencolar()
        {
            try
            {
                if (cola.Count > 0)
                    return cola.Dequeue();
                else
                    throw new Exception("La cola está vacía.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desencolar: " + ex.Message);
                return null;
            }
        }

        public bool EstaVacia()
        {
            return cola.Count == 0;
        }
    }
}
