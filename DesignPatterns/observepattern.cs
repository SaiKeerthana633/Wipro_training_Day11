using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace observePattern
{
    public interface IObserver
    {
        void Update(string weather);
    }

    public class WeatherDisplay : IObserver
    {
        private readonly string _name;
        public WeatherDisplay(string name) => _name = name;
        public void Update(string weather) => Console.WriteLine($"{_name} received: {weather}");
    }

    public class MockObserver : IObserver
    {
        public List<string> ReceivedUpdates { get; } = new List<string>();

        public void Update(string weather)
        {
            ReceivedUpdates.Add(weather);
        }
    }
    public class WeatherStation
    {
        private List<IObserver> observers = new List<IObserver>();

        public void Register(IObserver observer) => observers.Add(observer);
        public void Unregister(IObserver observer) => observers.Remove(observer);

        public void Notify(string weather)
        {
            foreach (var observer in observers)
                observer.Update(weather);
        }
        
    }
}
