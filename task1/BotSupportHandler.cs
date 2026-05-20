using System;

namespace BehavioralPatternsLab
{
    public class BotSupportHandler : SupportHandler
    {
        public override bool Handle(string request)
        {
            if (request == "1")
            {
                Console.WriteLine("Бот: Ваш поточний баланс становить 150 грн. Дякуємо за звернення!");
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