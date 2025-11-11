using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace producto_2_primerintento_
{
    internal class ListaDoble
    {
        public NodoDoble Inicio;
        public NodoDoble Fin;

        public ListaDoble()
        {
            Inicio = null;
            Fin = null;
        }

        public void Agregar(Libro libro)
        {
            try
            {
                NodoDoble nuevo = new NodoDoble(libro);
                if (Inicio == null)
                {
                    Inicio = nuevo;
                    Fin = nuevo;
                }
                else
                {
                    Fin.Siguiente = nuevo;
                    nuevo.Anterior = Fin;
                    Fin = nuevo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar libro: " + ex.Message);
            }
        }

        public void Mostrar(ListBox lista)
        {
            try
            {
                lista.Items.Clear();
                NodoDoble actual = Inicio;
                while (actual != null)
                {
                    lista.Items.Add(actual.Dato.Mostrar());
                    actual = actual.Siguiente;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar lista: " + ex.Message);
            }
        }

        public Libro Buscar(string texto)
        {
            try
            {
                NodoDoble actual = Inicio;
                texto = texto.ToLower();
                while (actual != null)
                {
                    string t = actual.Dato.Titulo.ToLower();
                    string a = actual.Dato.Autor.ToLower();
                    if (t.Contains(texto) || a.Contains(texto))
                    {
                        return actual.Dato;
                    }
                    actual = actual.Siguiente;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar libro: " + ex.Message);
            }
            return null;
        }

        public void OrdenarPorTitulo()
        {
            try
            {
                if (Inicio == null) return;
                bool intercambiado;
                do
                {
                    intercambiado = false;
                    NodoDoble actual = Inicio;
                    while (actual.Siguiente != null)
                    {
                        if (string.Compare(actual.Dato.Titulo, actual.Siguiente.Dato.Titulo, true) > 0)
                        {
                            Libro temp = actual.Dato;
                            actual.Dato = actual.Siguiente.Dato;
                            actual.Siguiente.Dato = temp;
                            intercambiado = true;
                        }
                        actual = actual.Siguiente;
                    }
                } while (intercambiado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ordenar por título: " + ex.Message);
            }
        }

        public void OrdenarPorAnio()
        {
            try
            {
                if (Inicio == null) return;
                bool intercambiado;
                do
                {
                    intercambiado = false;
                    NodoDoble actual = Inicio;
                    while (actual.Siguiente != null)
                    {
                        if (actual.Dato.Anio > actual.Siguiente.Dato.Anio)
                        {
                            Libro temp = actual.Dato;
                            actual.Dato = actual.Siguiente.Dato;
                            actual.Siguiente.Dato = temp;
                            intercambiado = true;
                        }
                        actual = actual.Siguiente;
                    }
                } while (intercambiado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ordenar por año: " + ex.Message);
            }
        }
    }
}
