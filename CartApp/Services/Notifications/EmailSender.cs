using System;
using CartApp.Services.Notify.interfaces;

namespace CartApp.Services.Notify
{
    public class EmailSender : IEmailSender
    {
        public void Send(string recipient, string subject, string body)
        {
            Console.WriteLine();
            Console.WriteLine("=== Enviando Email ===");
            Console.WriteLine($"Para: {recipient}");
            Console.WriteLine($"Asunto: {subject}");
            Console.WriteLine("Contenido:");
            Console.WriteLine(body);
            Console.WriteLine("======================");
            Console.WriteLine();
        }
    }
}
