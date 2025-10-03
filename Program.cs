using System;
using System.Collections.Generic;

namespace HW_Modul04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<IVehicle> vehicles = new List<IVehicle>();

            while (true)
            {
                Console.WriteLine("СИСТЕМА УПРАВЛЕНИЯ ТРАНСПОРТОМ");
                Console.WriteLine("\nВыберите тип транспортного средства:");
                Console.WriteLine("1. Автомобиль");
                Console.WriteLine("2. Мотоцикл");
                Console.WriteLine("3. Грузовик");
                Console.WriteLine("4. Автобус");
                Console.WriteLine("5. Электросамокат");
                Console.WriteLine("6. Показать все созданные транспортные средства");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                VehicleFactory factory = null;

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите марку автомобиля: ");
                        string brand = Console.ReadLine();
                        Console.Write("Введите модель: ");
                        string model = Console.ReadLine();
                        Console.Write("Введите тип топлива (бензин/дизель/электро): ");
                        string fuel = Console.ReadLine();
                        factory = new CarFactory(brand, model, fuel);
                        break;

                    case "2":
                        Console.Write("Введите тип мотоцикла (спортивный/туристический/круизер): ");
                        string motoType = Console.ReadLine();
                        Console.Write("Введите объем двигателя (cc): ");
                        int volume = int.Parse(Console.ReadLine());
                        factory = new MotorcycleFactory(motoType, volume);
                        break;

                    case "3":
                        Console.Write("Введите грузоподъемность (тонн): ");
                        int capacity = int.Parse(Console.ReadLine());
                        Console.Write("Введите количество осей: ");
                        int axles = int.Parse(Console.ReadLine());
                        factory = new TruckFactory(capacity, axles);
                        break;

                    case "4":
                        Console.Write("Введите вместимость (количество пассажиров): ");
                        int passengers = int.Parse(Console.ReadLine());
                        Console.Write("Введите тип маршрута (городской/междугородний): ");
                        string route = Console.ReadLine();
                        factory = new BusFactory(passengers, route);
                        break;

                    case "5":
                        Console.Write("Введите максимальную скорость (км/ч): ");
                        int speed = int.Parse(Console.ReadLine());
                        Console.Write("Введите емкость батареи (мАч): ");
                        int battery = int.Parse(Console.ReadLine());
                        factory = new ElectricScooterFactory(speed, battery);
                        break;

                    case "6":
                        Console.WriteLine("СПИСОК ВСЕХ ТРАНСПОРТНЫХ СРЕДСТВ:");
                        if (vehicles.Count == 0)
                        {
                            Console.WriteLine("Транспортные средства еще не созданы.");
                        }
                        else
                        {
                            for (int i = 0; i < vehicles.Count; i++)
                            {
                                Console.WriteLine($"\n--- Транспорт #{i + 1} ---");
                                vehicles[i].DisplayInfo();
                            }
                        }
                        Console.WriteLine("\nНажмите Enter для продолжения...");
                        Console.ReadLine();
                        continue;

                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        continue;
                }

                if (factory != null)
                {
                    IVehicle vehicle = factory.CreateVehicle();
                    vehicles.Add(vehicle);

                    Console.WriteLine("\nТранспортное средство создано");
                    factory.TestDrive();

                    Console.WriteLine("\nНажмите Enter для продолжения...");
                    Console.ReadLine();
                }
            }

            Console.WriteLine("\nСпасибо за использование системы");
        }
    }
}
