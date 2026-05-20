using System;
using System.Text;

namespace BehavioralPatternsLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            TextEditor editor = new TextEditor();

            editor.Write("Перший рядок тексту. ");
            editor.Print();
            editor.Save();

            editor.Write("Додаємо другий рядок. ");
            editor.Print();
            editor.Save();

            editor.Write("Ой, цей текст я написала випадково!");
            editor.Print();

            Console.WriteLine("\nСпроба відмінити помилку:");
            editor.Undo();
            editor.Print();

            Console.WriteLine("\nВідкат до самого початку:");
            editor.Undo();
            editor.Print();

            Console.WriteLine("\nСпроба скасувати ще раз:");
            editor.Undo();
        }
    }
}