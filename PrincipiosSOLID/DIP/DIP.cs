using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrincipiosSOLID.DIP
{
    public interface INotificador
    {
        void Enviar(string mensaje);
    }

    public class EmailNotificador : INotificador
    {
        public void Enviar(string mensaje)
        {
            Console.WriteLine($"Enviando por Email: {mensaje}");
        }
    }

    public class SMSNotificador : INotificador
    {
        public void Enviar(string mensaje)
        {
            Console.WriteLine($"Enviando por SMS: {mensaje}");
        }
    }

    public class DIP
    {
        private readonly INotificador _notificador;

        public DIP(INotificador notificador)
        {
            _notificador = notificador;
        }

        public void Ejecutar()
        {
            _notificador.Enviar("Tu pedido ha sido procesado.");
        }
    }
}
