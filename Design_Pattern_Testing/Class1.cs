using FactoryPattern;
using Moq;
using observePattern;
using singletonpattern;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Security.Policy;
using System.Threading.Tasks;
using Xunit;

namespace Design_Pattern
{ 
    public class LoggerTests
    {
        #region Singleton Pattern Tests

        [Fact]
        public void Singleton_Logger_ShouldReturnSameInstance()
        {
            var logger1 = singletonpattern.Logger.Instance;
            var logger2 = singletonpattern.Logger.Instance;

            Assert.Same(logger1, logger2);
        }

        [Fact]
        public void FactoryPattern_Logger_ShouldReturnSameInstance()
        {
            var logger1 = FactoryPattern.Logger.Instance;
            var logger2 = FactoryPattern.Logger.Instance;

            Assert.Same(logger1, logger2);
        }

        [Fact]
        public void FactoryPattern_Logger_Log_ShouldWriteExpectedMessage()
        {
            // Arrange
            var sw = new StringWriter();
            Console.SetOut(sw); // Redirect console output to a StringWriter

            // Act
            FactoryPattern.Logger.Instance.Log("Hello Test");

            // Assert
            var output = sw.ToString().Trim();
            Assert.Equal("Log: Hello Test", output);
        }

        #endregion

        #region Observer Pattern Tests

        [Fact]
        public void RegisteredObservers_ShouldReceiveUpdates()
        {
            // Arrange
            var station = new WeatherStation();
            var observer1 = new MockObserver();
            var observer2 = new MockObserver();

            station.Register(observer1);
            station.Register(observer2);

            // Act
            station.Notify("Sunny");

            // Assert
            Assert.Contains("Sunny", observer1.ReceivedUpdates);
            Assert.Contains("Sunny", observer2.ReceivedUpdates);
        }

        [Fact]
        public void UnregisteredObserver_ShouldNotReceiveUpdates()
        {
            // Arrange
            var station = new WeatherStation();
            var observer1 = new MockObserver();
            var observer2 = new MockObserver();

            station.Register(observer1);
            station.Register(observer2);
            station.Unregister(observer2);

            // Act
            station.Notify("Rainy");

            // Assert
            Assert.Contains("Rainy", observer1.ReceivedUpdates);
            Assert.DoesNotContain("Rainy", observer2.ReceivedUpdates);
        }

        #endregion
    }
}
