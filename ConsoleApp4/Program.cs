using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<INotifier> notifiers = new List<INotifier>
            {
                new EmailNotifier(),
                new SmsNotifier(),
                new TelegramNotifier()
            };

            foreach (var notifier in notifiers)
            {
                notifier.Send("Интерфейсы — это круто!");
            }
        }
    }
    public interface INotifier
    {
        void Send(string message);
    }

    public class EmailNotifier : INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"EmailNotifier.Send: {message}");
        }
    }

    public class SmsNotifier : INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"SmsNotifier.Send: {message}");
        }
    }

    public class TelegramNotifier : INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"TelegramNotifier.Send: {message}");
        }
    }
}
