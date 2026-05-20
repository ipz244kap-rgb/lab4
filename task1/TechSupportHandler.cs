using System;

namespace BehavioralPatternsLab
{
    public class TechSupportHandler : SupportHandler
    {
        public override bool Handle(string request)
        {
            if (request == "3")
            {
                Console.WriteLine("Технічна підтримка: Перезавантажте роутер. Якщо проблема залишиться, ми відправимо майстра.");
                return true;
            }
            else if (_nextHandler != null)
            {
                return _nextHandler.Handle(request);
            }
            return false;
        }
    }
}