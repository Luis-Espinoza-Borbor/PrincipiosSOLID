using PrincipiosSOLID.DIP;
using PrincipiosSOLID.ISP;
using PrincipiosSOLID.LSP;
using PrincipiosSOLID.OCP;
using PrincipiosSOLID.SRP;
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== SRP ===");
        new SRPAplicado().Ejecutar();

        Console.WriteLine("\n=== OCP ===");
        new OCPAplicado().Ejecutar();

        Console.WriteLine("\n=== LSP ===");
        new LSPAplicado().Ejecutar();

        Console.WriteLine("\n=== ISP ===");
        new ISPAplicado().Ejecutar();

        Console.WriteLine("\n=== DIP ===");
        new DIP(new EmailNotificador()).Ejecutar();
    }
}

