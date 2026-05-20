using System;
using System.Text;

namespace BehavioralPatternsLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var bot = new BotSupportHandler();
            var billing = new BillingSupportHandler();
            var tech = new TechSupportHandler();
            var human = new HumanOperatorHandler();

            bot.SetNext(billing).SetNext(tech).SetNext(human);

            bool isResolved = false;

            while (!isResolved)
            {
                Console.WriteLine("\n-Головне меню підтримки");
                Console.WriteLine("Оберіть потрібний пункт:");
                Console.WriteLine("1 - Дізнатися стан рахунку (Автовідповідач)");
                Console.WriteLine("2 - Питання щодо нарахувань (Фінансовий відділ)");
                Console.WriteLine("3 - Проблеми з підключенням (Технічна підтримка)");
                Console.WriteLine("4 - Зв'язок з живим оператором (Менеджер)");
                Console.WriteLine("Будь-який інший символ - Не знаю, що обрати");
                
                Console.Write("\nВаш вибір: ");
                string choice = Console.ReadLine();

                isResolved = bot.Handle(choice);

                if (!isResolved)
                {
                    Console.WriteLine("\nНа жаль, ми не змогли розпізнати ваш запит. Спробуйте ще раз.");
                }
            }
        }
    }
}