namespace HW_Modul04
{
    public class TruckFactory : VehicleFactory
    {
        private int loadCapacity;
        private int axleCount;

        public TruckFactory(int loadCapacity, int axleCount)
        {
            this.loadCapacity = loadCapacity;
            this.axleCount = axleCount;
        }

        public override IVehicle CreateVehicle()
        {
            return new Truck(loadCapacity, axleCount);
        }
    }
}