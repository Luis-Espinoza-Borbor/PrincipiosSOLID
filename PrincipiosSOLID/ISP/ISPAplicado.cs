using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrincipiosSOLID.ISP
{
    public interface IImprimible
    {
        void Imprimir();
    }

    public interface IExportable
    {
        void ExportarPDF();
    }

    public class Documento : IImprimible, IExportable
    {
        public void Imprimir() => Console.WriteLine("Imprimiendo documento...");
        public void ExportarPDF() => Console.WriteLine("Exportando a PDF...");
    }

    public class Tarjeta : IImprimible
    {
        public void Imprimir() => Console.WriteLine("Imprimiendo tarjeta...");
    }

    public class ISPAplicado
    {
        public void Ejecutar()
        {
            IImprimible doc = new Documento();
            doc.Imprimir();

            IExportable exportable = new Documento();
            exportable.ExportarPDF();

            IImprimible tarjeta = new Tarjeta();
            tarjeta.Imprimir();
        }
    }
}
