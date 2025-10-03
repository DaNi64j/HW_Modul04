namespace HW_Modul04
{
    public class Bus : IVehicle
    {
        public int PassengerCapacity { get; set; } // Вместимость
        public string RouteType { get; set; }      // Тип маршрута

        public Bus(int passengerCapacity, string routeType)
        {
            PassengerCapacity = passengerCapacity;
            RouteType = routeType;
        }

        public void Drive()
        {
            Console.WriteLine($"{RouteType} автобус на {PassengerCapacity} мест следует по маршруту");
        }

        public void Refuel()
        {
            Console.WriteLine("Заправка автобуса");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- АВТОБУС ---");
            Console.WriteLine($"Вместимость: {PassengerCapacity} пассажиров");
            Console.WriteLine($"Тип маршрута: {RouteType}");
        }
    }
}