using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrincipiosSOLID.OCP
{
    public abstract class Descuento
    {
        public abstract double Aplicar(double monto);
    }

    public class DescuentoEstudiante : Descuento
    {
        public override double Aplicar(double monto) => monto * 0.8;
    }

    public class DescuentoSenior : Descuento
    {
        public override double Aplicar(double monto) => monto * 0.7;
    }

    public class OCPAplicado
    {
        public void Ejecutar()
        {
            List<Descuento> descuentos = new List<Descuento>
            {
                new DescuentoEstudiante(),
                new DescuentoSenior()
            };

            foreach (var d in descuentos)
            {
                Console.WriteLine($"Monto con descuento: {d.Aplicar(100)}");
            }
        }
    }
}
