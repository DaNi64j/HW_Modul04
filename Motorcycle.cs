namespace HW_Modul04
{
    public class Motorcycle : IVehicle
    {
        public string Type { get; set; }    // Тип (спортивный / туристический)
        public int EngineVolume { get; set; } // Объем двигателя

        public Motorcycle(string type, int engineVolume)
        {
            Type = type;
            EngineVolume = engineVolume;
        }

        public void Drive()
        {
            Console.WriteLine($"{Type} мотоцикл ({EngineVolume} cc) едет по трассе");
        }

        public void Refuel()
        {
            Console.WriteLine($"Заправка мотоцикла ({EngineVolume} cc)");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- МОТОЦИКЛ ---");
            Console.WriteLine($"Тип: {Type}");
            Console.WriteLine($"Объем двигателя: {EngineVolume} cc");
        }
    }
}