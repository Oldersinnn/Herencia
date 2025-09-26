using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Acciones
    {
        Personaje p = new Personaje();
        private List<Personaje> personajes = new List<Personaje>();
        public void agregarPersonaje()
        {
            Console.WriteLine("Nombre del mago: ");
            p.Nombre = Console.ReadLine();
            Console.WriteLine("Casa del mago: ");
            p.Casa = Console.ReadLine();
            Console.WriteLine("Edad del mago: ");
            p.Edad = int.Parse(Console.ReadLine());
            Console.WriteLine("Varita del mago: ");
            p.Varita = Console.ReadLine();
            personajes.Add(new Personaje(p.Nombre, p.Casa, p.Edad, p.Varita));
            Console.WriteLine("Mago agregado exitosamente");
        }
        public void mostrarPersonajes()
        {
            foreach (var personaje in personajes)
            {
                Console.WriteLine("-------------------------------");
                Console.WriteLine($"Nombre: {personaje.Nombre}");
                Console.WriteLine($"Casa: {personaje.Casa}");
                Console.WriteLine($"Edad: {personaje.Edad}");
                Console.WriteLine($"Varita: {personaje.Varita}");
                Console.WriteLine("-------------------------------");
            }
        }
        public void eliminarPersonaje()
        {
            Console.WriteLine("Escribe el nombre del personaje");
            string nombre = Console.ReadLine();
            var personaje = personajes.FirstOrDefault(p => p.Nombre == nombre);
            if (personaje != null)
            {
                personajes.Remove(personaje);
                Console.WriteLine("Mago eliminado exitosamente");
            }
            else
            {
                Console.WriteLine("Mago no encontrado");
            }
        }
        public void actualizarPersonaje()
        {
            Console.WriteLine("Escribe el nombre del personaje");
            string nombre = Console.ReadLine();
            var personaje = personajes.FirstOrDefault(p => p.Nombre == nombre);
            if (personaje != null)
            {
                Console.WriteLine("Nuevo nombre del mago: ");
                personaje.Nombre = Console.ReadLine();
                Console.WriteLine("Nueva casa del mago: ");
                personaje.Casa = Console.ReadLine();
                Console.WriteLine("Nueva edad del mago: ");
                personaje.Edad = int.Parse(Console.ReadLine());
                Console.WriteLine("Nueva varita del mago: ");
                personaje.Varita = Console.ReadLine();
                Console.WriteLine("Mago actualizado exitosamente");
            }
            else
            {
                Console.WriteLine("Mago no encontrado");
            }
        }
        public void contarPersonajes()
        {
            Console.WriteLine($"Total de magos: {personajes.Count}");
        }

        public List<Personaje> enviarLista()
        {
            return personajes;
        }
    }
}
