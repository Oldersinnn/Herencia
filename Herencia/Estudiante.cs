using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Estudiante : Personaje
    {
        public Estudiante(string nombre, string casa, int edad, string varita, string materiaFavorita, int year)
            : base(nombre, casa, edad, varita)
        {
            MateriaFavorita = materiaFavorita;
            Year = year;
        }

        public string MateriaFavorita { get; set; }
        public int Year { get; set; }
    }
}
