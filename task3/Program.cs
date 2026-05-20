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

            LightElementNode button = new LightElementNode("button", DisplayType.Inline, ClosingType.Paired, new List<string> { "btn", "btn-primary" });
            button.Add(new LightTextNode("Натисни мене"));

            LightElementNode image = new LightElementNode("img", DisplayType.Inline, ClosingType.Single, new List<string> { "avatar" });

            button.AddEventListener("click", () => 
            {
                Console.WriteLine("Подія 'click': Кнопку було натиснуто!");
            });

            image.AddEventListener("mouseover", () => 
            {
                Console.WriteLine("Подія 'mouseover': Мишка наведена на зображення!");
            });

            image.AddEventListener("click", () => 
            {
                Console.WriteLine("Подія 'click': Зображення було натиснуто!");
            });

            Console.WriteLine(button.OuterHTML);
            button.TriggerEvent("click");
            
            Console.WriteLine();

            Console.WriteLine(image.OuterHTML);
            image.TriggerEvent("mouseover");
            image.TriggerEvent("click");
        }
    }
}