using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace producto_2_primerintento_
{
    public class Libro

    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Anio { get; set; }

        public Libro(string titulo, string autor, int anio)
        {
            Titulo = titulo;
            Autor = autor;
            Anio = anio;
        }

        public string Mostrar()
        {
            return $"Título: {Titulo} | Autor: {Autor} | Año: {Anio}";
        }
    }
}
