namespace HW_Modul04
{
    public class ElectricScooter : IVehicle
    {
        public int MaxSpeed { get; set; }       // Максимальная скорость
        public int BatteryCapacity { get; set; } // Емкость батареи

        public ElectricScooter(int maxSpeed, int batteryCapacity)
        {
            MaxSpeed = maxSpeed;
            BatteryCapacity = batteryCapacity;
        }

        public void Drive()
        {
            Console.WriteLine($"Электросамокат движется со скоростью {MaxSpeed} км/ч");
        }

        public void Refuel()
        {
            Console.WriteLine($"Зарядка батареи ({BatteryCapacity} мАч)");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- ЭЛЕКТРОСАМОКАТ ---");
            Console.WriteLine($"Максимальная скорость: {MaxSpeed} км/ч");
            Console.WriteLine($"Емкость батареи: {BatteryCapacity} мАч");
        }
    }
}