using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Program
    {
        enum MenuOpciones
        {
            Agregar = 1,
            Mostrar,
            Actualizar,
            Eliminar,
            ExportarExcel,
            Contar,
            Salir
        }
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            ExportarExcel e = new ExportarExcel();
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Agregar personjae");
                Console.WriteLine("2. Mostrar personaje");
                Console.WriteLine("3. Actualizar un personaje");
                Console.WriteLine("4. Eliminar personaje");
                Console.WriteLine("5. Exportar");
                Console.WriteLine("6. Contar personajes");
                Console.WriteLine("7. Salir");

                int opcion;
                if (int.TryParse(Console.ReadLine(), out opcion) && Enum.IsDefined(typeof(MenuOpciones), opcion))
                {
                    MenuOpciones seleccion = (MenuOpciones)opcion;
                    switch (seleccion)
                    {
                        case MenuOpciones.Agregar:
                            acciones.agregarPersonaje();
                            break;
                        case MenuOpciones.Mostrar:
                            acciones.mostrarPersonajes();
                            break;
                        case MenuOpciones.Actualizar:
                            acciones.actualizarPersonaje();
                            break;
                        case MenuOpciones.Eliminar:
                            acciones.eliminarPersonaje();
                            break;
                        case MenuOpciones.Contar:
                            acciones.contarPersonajes();
                            break;
                        case MenuOpciones.ExportarExcel:
                            e.Exportar(acciones.enviarLista());
                            break;
                        case MenuOpciones.Salir:
                            continuar = false;
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                }
            }
        }
    }
}
