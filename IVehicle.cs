namespace HW_Modul04
{
    // Интерфейс транспорта
    public interface IVehicle
    {
        void Drive();       // Ехать
        void Refuel();      // Заправить / зарядить
        void DisplayInfo(); // Вывод информации
    }
}