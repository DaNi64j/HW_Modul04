namespace HW_Modul04
{
    public abstract class VehicleFactory
    {
        public abstract IVehicle CreateVehicle(); // Создание объекта

        public void TestDrive() // Тестирование
        {
            IVehicle vehicle = CreateVehicle();
            vehicle.DisplayInfo();
            vehicle.Drive();
            vehicle.Refuel();
        }
    }
}