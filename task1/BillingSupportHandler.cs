using System;

namespace BehavioralPatternsLab
{
    public class BillingSupportHandler : SupportHandler
    {
        public override bool Handle(string request)
        {
            if (request == "2")
            {
                Console.WriteLine("Фінансовий відділ: Вашу останню оплату зараховано успішно. Чим ще можу допомогти?");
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