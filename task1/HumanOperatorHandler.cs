using System;

namespace BehavioralPatternsLab
{
    public class HumanOperatorHandler : SupportHandler
    {
        public override bool Handle(string request)
        {
            if (request == "4")
            {
                Console.WriteLine("Оператор: Доброго дня! З'єдную вас із вільним спеціалістом. Очікуйте...");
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