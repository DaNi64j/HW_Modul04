namespace HW_Modul04
{
    public class Truck : IVehicle
    {
        public int LoadCapacity { get; set; } // Грузоподъемность
        public int AxleCount { get; set; }    // Количество осей

        public Truck(int loadCapacity, int axleCount)
        {
            LoadCapacity = loadCapacity;
            AxleCount = axleCount;
        }

        public void Drive()
        {
            Console.WriteLine($"Грузовик ({LoadCapacity} тонн) движется по шоссе");
        }

        public void Refuel()
        {
            Console.WriteLine("Заправка грузовика дизельным топливом");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- ГРУЗОВИК ---");
            Console.WriteLine($"Грузоподъемность: {LoadCapacity} тонн");
            Console.WriteLine($"Количество осей: {AxleCount}");
        }
    }
}