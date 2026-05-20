using System;
using System.Collections.Generic;

namespace DesignPatterns.Mediator
{
    public class CommandCentre
    {
        private List<Runway> _runways = new List<Runway>();
        private Dictionary<Aircraft, Runway> _aircraftRunwayMap = new Dictionary<Aircraft, Runway>();

        public void RegisterRunway(Runway runway)
        {
            _runways.Add(runway);
        }

        public void RequestLanding(Aircraft aircraft)
        {
            Console.WriteLine($"Checking runway.");
            
            foreach (var runway in _runways)
            {
                if (!runway.IsBusy)
                {
                    Console.WriteLine($"Aircraft {aircraft.Name} has landed.");
                    runway.IsBusy = true;
                    runway.HighLightRed();
                    _aircraftRunwayMap[aircraft] = runway;
                    return;
                }
            }
            
            Console.WriteLine($"Could not land, the runway is busy.");
        }

        public void RequestTakeOff(Aircraft aircraft)
        {
            if (_aircraftRunwayMap.TryGetValue(aircraft, out Runway runway))
            {
                runway.IsBusy = false;
                runway.HighLightGreen();
                _aircraftRunwayMap.Remove(aircraft);
                Console.WriteLine($"Aircraft {aircraft.Name} has took off.");
            }
        }
    }
}