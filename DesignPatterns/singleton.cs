using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactoryPattern;
using observePattern;
using System.Xml.Linq;

namespace singletonpattern
{
    public sealed class Logger
    {
        private static readonly Logger _instance = new Logger();

        private Logger() { }

        public static Logger Instance => _instance;

        public void Log(string message) => Console.WriteLine($"Log: {message}");

        static void Main(string[] args)
        {
            Console.WriteLine("\n=== Design Patterns Demo ===");

            // Singleton Pattern: Logger
            Logger.Instance.Log("Singleton Logger started.");
            Logger.Instance.Log("Logging another message.");

            // Factory Pattern: Document Creation
            Console.WriteLine("=== Singleton Pattern Demo ===");

            // Accessing the singleton instance of Logger
            Logger.Instance.Log("Application started.");
            Logger.Instance.Log("Performing some operations...");
            Logger.Instance.Log("Application finished.");

            Console.WriteLine("=== End of Singleton Demo ===");

            // Observer Pattern: WeatherStation
            Console.WriteLine("=== Observer Pattern Demo ===");

            // Create a weather station (subject)
            var station = new WeatherStation();

            // Create observers (displays)
            var display1 = new WeatherDisplay("Display 1");
            var display2 = new WeatherDisplay("Display 2");

            // Register observers
            station.Register(display1);
            station.Register(display2);

            // Notify observers with new weather data
            station.Notify("Sunny 34°C");

            // Unregister one display
            station.Unregister(display1);

            // Notify again
            station.Notify("Rainy 25°C");

            Console.WriteLine("=== End of Observer Pattern Demo ===");
        }

    }
}
