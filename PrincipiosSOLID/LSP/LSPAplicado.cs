using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrincipiosSOLID.LSP
{
    public abstract class Ave
    {
        public abstract void MostrarComportamiento();
    }

    public class Golondrina : Ave
    {
        public override void MostrarComportamiento()
        {
            Console.WriteLine("La golondrina vuela alto.");
        }
    }

    public class Pinguino : Ave
    {
        public override void MostrarComportamiento()
        {
            Console.WriteLine("El pingüino nada en aguas frías.");
        }
    }

    public class LSPAplicado
    {
        public void Ejecutar()
        {
            Ave ave1 = new Golondrina();
            Ave ave2 = new Pinguino();

            ave1.MostrarComportamiento();
            ave2.MostrarComportamiento();
        }
    }
}
