using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrincipiosSOLID.SRP
{
    public class Reporte
    {
        public string GenerarContenido()
        {
            return "Contenido del reporte";
        }
    }

    public class ReportePrinter
    {
        public void Imprimir(string contenido)
        {
            Console.WriteLine($"Imprimiendo: {contenido}");
        }
    }

    public class SRPAplicado
    {
        public void Ejecutar()
        {
            var reporte = new Reporte();
            var printer = new ReportePrinter();
            printer.Imprimir(reporte.GenerarContenido());
        }
    }
}
