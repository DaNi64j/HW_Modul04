namespace HW_Modul04
{
    public class Car : IVehicle
    {
        public string Brand { get; set; }  // Марка
        public string Model { get; set; }  // Модель
        public string FuelType { get; set; } // Тип топлива

        public Car(string brand, string model, string fuelType)
        {
            Brand = brand;
            Model = model;
            FuelType = fuelType;
        }

        public void Drive()
        {
            Console.WriteLine($"{Brand} {Model} едет по дороге");
        }

        public void Refuel()
        {
            Console.WriteLine($"Заправка {Brand} {Model} топливом: {FuelType}");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- АВТОМОБИЛЬ ---");
            Console.WriteLine($"Марка: {Brand}");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Тип топлива: {FuelType}");
        }
    }
}