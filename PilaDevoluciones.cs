using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace producto_2_primerintento_
{
    internal class PilaDevoluciones
    {
        private Stack<string> pila = new Stack<string>();

        public void Apilar(string dato)
        {
            try
            {
                pila.Push(dato);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al apilar: " + ex.Message);
            }
        }

        public void Mostrar(ListBox lista)
        {
            try
            {
                lista.Items.Clear();
                foreach (string item in pila)
                {
                    lista.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar pila: " + ex.Message);
            }
        }

    }
}

