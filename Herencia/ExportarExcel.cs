using ClosedXML.Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class ExportarExcel
    {
        Personaje p = new Personaje();
        Acciones a = new Acciones();
        public void Exportar(List<Personaje> personajes)
        {
            using (var workbook = new XLWorkbook())
            {

                var worksheet = workbook.Worksheets.Add("Personajes");
                string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\Personajes.xlsx";
                // Encabezados
                worksheet.Cell(1, 1).Value = "Nombre";
                worksheet.Cell(1, 2).Value = "Casa";
                worksheet.Cell(1, 3).Value = "Edad";
                worksheet.Cell(1, 4).Value = "Varita";

                // Datos
                for (int i = 0; i < personajes.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = personajes[i].Nombre;
                    worksheet.Cell(i + 2, 2).Value = personajes[i].Casa;
                    worksheet.Cell(i + 2, 3).Value = personajes[i].Edad;
                    worksheet.Cell(i + 2, 4).Value = personajes[i].Varita;
                }

                workbook.SaveAs(ruta);
            }
        }
    }

}
