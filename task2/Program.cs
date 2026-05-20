using System;

namespace DesignPatterns.Mediator
{
    class Program
    {
        static void Main(string[] args)
        {
            CommandCentre commandCentre = new CommandCentre();

            Runway runway1 = new Runway(commandCentre);
            Runway runway2 = new Runway(commandCentre);
            
            commandCentre.RegisterRunway(runway1);
            commandCentre.RegisterRunway(runway2);

            Aircraft boeing = new Aircraft("Boeing-747", commandCentre);
            Aircraft airbus = new Aircraft("Airbus-A320", commandCentre);
            Aircraft cessna = new Aircraft("Cessna-172", commandCentre);

            boeing.Land();
            Console.WriteLine();

            airbus.Land();
            Console.WriteLine();

            cessna.Land();
            Console.WriteLine();

            boeing.TakeOff();
            Console.WriteLine();

            cessna.Land();
        }
    }
}