using System;
using System.Collections.Generic;
using System.Text;

namespace BehavioralPatternsLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("ЗАВДАННЯ 3:\n");

            LightElementNode button = new LightElementNode("button", DisplayType.Inline, ClosingType.Paired, new List<string> { "btn", "btn-primary" });
            button.Add(new LightTextNode("Натисни мене"));

            LightElementNode htmlImage = new LightElementNode("img", DisplayType.Inline, ClosingType.Single, new List<string> { "avatar" });

            button.AddEventListener("click", () => 
            {
                Console.WriteLine("Подія 'click': Кнопку було натиснуто!");
            });

            htmlImage.AddEventListener("mouseover", () => 
            {
                Console.WriteLine("Подія 'mouseover': Мишка наведена на зображення!");
            });

            htmlImage.AddEventListener("click", () => 
            {
                Console.WriteLine("Подія 'click': Зображення було натиснуто!");
            });

            Console.WriteLine(button.OuterHTML);
            button.TriggerEvent("click");
            
            Console.WriteLine();

            Console.WriteLine(htmlImage.OuterHTML);
            htmlImage.TriggerEvent("mouseover");
            htmlImage.TriggerEvent("click");


            Console.WriteLine("\n\nЗАВДАННЯ 4:\n");
            
            LightImageNode localImage = new LightImageNode("C:/Images/avatar.png");
            LightImageNode networkImage = new LightImageNode("https://ua.korrespondent.net/ukraine/4461238-znamenytyi-kit-stepan-dopomahaie-tvarynam-v-ukraini");

            Console.WriteLine(localImage.OuterHTML);
            localImage.Load();

            Console.WriteLine();

            Console.WriteLine(networkImage.OuterHTML);
            networkImage.Load();
            
            Console.WriteLine("\nДемонстрацію завершено!");
        }
    }
}