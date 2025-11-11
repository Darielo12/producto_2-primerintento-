using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace producto_2_primerintento_
{

    public partial class GESTION_LIBROS : Form
    {
        ListaDoble listaLibros = new ListaDoble();
        ColaPrestamos colaPrestamos = new ColaPrestamos();
        PilaDevoluciones pilaDevoluciones = new PilaDevoluciones();

        public GESTION_LIBROS()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            try
            {
                listaLibros.Mostrar(lstLibros);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar los libros: " + ex.Message);
            }
        }
        

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string titulo = txtTitulo.Text.Trim();
                string autor = txtAutor.Text.Trim();
                int anio = int.Parse(txtAnio.Text.Trim());

                if (titulo == "" || autor == "")
                    throw new Exception("Debes llenar todos los campos.");

                Libro libro = new Libro(titulo, autor, anio);
                listaLibros.Agregar(libro);
                MessageBox.Show(" Libro registrado correctamente.");

                txtTitulo.Clear();
                txtAutor.Clear();
                txtAnio.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show(" El año debe ser un número entero.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string texto = txtBusqueda.Text.Trim();
                if (texto == "")
                    throw new Exception("Por favor ingresa un texto de búsqueda.");

                Libro encontrado = listaLibros.Buscar(texto);
                if (encontrado != null)
                    MessageBox.Show("Libro encontrado:\n" + encontrado.Mostrar());
                else
                    MessageBox.Show("No se encontró ningún libro con ese criterio.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la búsqueda: " + ex.Message);
            }
        }

        private void btnOrdenarTitulo_Click(object sender, EventArgs e)
        {
            try
            {
                listaLibros.OrdenarPorTitulo();
                listaLibros.Mostrar(lstLibros);
                MessageBox.Show("✅ Libros ordenados por título.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ordenar: " + ex.Message);
            }
        }

        private void btnOrdenarAnio_Click(object sender, EventArgs e)
        {
            try
            {
                listaLibros.OrdenarPorAnio();
                listaLibros.Mostrar(lstLibros);
                MessageBox.Show("Libros ordenados por año.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ordenar: " + ex.Message);
            }
        }

        private void btnPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                if (listaLibros.Inicio == null)
                    throw new Exception("No hay libros registrados.");

                string nombre = Interaction.InputBox("Nombre del usuario:", "Solicitud de préstamo");



                if (nombre.Trim() == "")
                    throw new Exception("Debe ingresar un nombre.");

                colaPrestamos.Encolar(nombre);
                MessageBox.Show(" Préstamo solicitado por " + nombre);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al solicitar préstamo: " + ex.Message);
            }
        }

        private void btnDevolucion_Click(object sender, EventArgs e)
        {
            try
            {
                if (colaPrestamos.EstaVacia())
                    throw new Exception("No hay préstamos pendientes.");

                string devuelto = colaPrestamos.Desencolar();
                pilaDevoluciones.Apilar(devuelto);
                MessageBox.Show(" Devolución registrada: " + devuelto);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la devolución: " + ex.Message);
            }

        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            try
            {
                pilaDevoluciones.Mostrar(lstLibros);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar historial: " + ex.Message);
            }
        }
    }
    }

