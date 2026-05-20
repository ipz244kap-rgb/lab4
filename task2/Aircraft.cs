using System;

namespace DesignPatterns.Mediator
{
    public class Aircraft
    {
        public string Name { get; }
        private CommandCentre _commandCentre;

        public Aircraft(string name, CommandCentre commandCentre)
        {
            this.Name = name;
            _commandCentre = commandCentre;
        }

        public void Land()
        {
            Console.WriteLine($"Aircraft {this.Name} is landing.");
            _commandCentre.RequestLanding(this);
        }

        public void TakeOff()
        {
            Console.WriteLine($"Aircraft {this.Name} is taking off.");
            _commandCentre.RequestTakeOff(this);
        }
    }
}