using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Personaje
    {
        public Personaje()
        {
        }

        public Personaje(string nombre, string casa, int edad, string varita)
        {
            Nombre = nombre;
            Casa = casa;
            Edad = edad;
            Varita = varita;
        }

        public string Nombre { get; set; }
        public string Casa { get; set; }
        public int Edad { get; set; }
        public string Varita { get; set; }
    }
}
