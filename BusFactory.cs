namespace HW_Modul04
{
    public class BusFactory : VehicleFactory
    {
        private int passengerCapacity;
        private string routeType;

        public BusFactory(int passengerCapacity, string routeType)
        {
            this.passengerCapacity = passengerCapacity;
            this.routeType = routeType;
        }

        public override IVehicle CreateVehicle()
        {
            return new Bus(passengerCapacity, routeType);
        }
    }
}