namespace Practical2
{
    internal class Program
    {
        public interface IObserver
        {
            void Update(int temperature);
        }

        public class TemperatureSensor
        {
            public event Action<int>? TemperatureChanged;

            private int _temperature;
            public int Temperature
            {
                get => _temperature;
                set
                {
                    if (_temperature != value)
                    {
                        _temperature = value;
                        TemperatureChanged?.Invoke(_temperature);
                    }
                }
            }

            protected virtual void OnTemperatureChanged(int newTemperature)
            {
                TemperatureChanged?.Invoke(newTemperature);
            }
        }

        public class Display : IObserver
        {
            public void Update(int temperature)
            {
                Console.WriteLine($"[Display] Temperature: {temperature}°C");
            }
        }

        public class AirConditioner : IObserver
        {
            public void Update(int temperature)
            {
                if (temperature < 17)
                    Console.WriteLine("[AirConditioner] Увімкнено обігрів.");
                else if (temperature > 25)
                    Console.WriteLine("[AirConditioner] Увімкнено охолодження.");
                else
                    Console.WriteLine("[AirConditioner] Кондиціонер вимкнений.");

            }
        }

        public class SecuritySystem : IObserver
        {
            public void Update(int temperature)
            {
                if (temperature > 30)
                    Console.WriteLine("[SecuritySystem] Увага! Висока температура!");
                else if (temperature < 0)
                    Console.WriteLine("[SecuritySystem] Увага! Низька температура!");
                else
                    Console.WriteLine("[SecuritySystem] Температура в нормі.");
            }

        }
        static void Main(string[] args)
        {
            var sensor = new TemperatureSensor();
            var display = new Display();
            var airConditioner = new AirConditioner();
            var securitySystem = new SecuritySystem();

            sensor.TemperatureChanged += display.Update;
            sensor.TemperatureChanged += airConditioner.Update;
            sensor.TemperatureChanged += securitySystem.Update;

            int[] testTemperatures = { -5, 10, 20, 30, 35 };

            foreach (var temp in testTemperatures)
            {
                Console.WriteLine($"\nЗміна температури на {temp}°C:");
                sensor.Temperature = temp;
            }
        }
    }
}
