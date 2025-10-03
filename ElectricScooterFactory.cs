namespace HW_Modul04
{
    public class ElectricScooterFactory : VehicleFactory
    {
        private int maxSpeed;
        private int batteryCapacity;

        public ElectricScooterFactory(int maxSpeed, int batteryCapacity)
        {
            this.maxSpeed = maxSpeed;
            this.batteryCapacity = batteryCapacity;
        }

        public override IVehicle CreateVehicle()
        {
            return new ElectricScooter(maxSpeed, batteryCapacity);
        }
    }
}