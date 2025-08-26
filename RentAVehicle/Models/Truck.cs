namespace RentAVehicle.Models
{
    public class Truck : Vehicle
    {
        public double LoadCapacity { get; set; }

        public Truck()
        {
        }
        public Truck(string brand, string model, string plateNumber, string fuel, decimal dailyFee, string vehicleType, string imagePath, string description, double loadCapacity)
          : base(brand, model, plateNumber, fuel, dailyFee, vehicleType, imagePath, description)
        {
            LoadCapacity = loadCapacity;
            RequiredLicenceType = "C";
        }
        public override decimal HesaplaUcret(int numOfDay)
        {
            return DailyFee * numOfDay;
        }
    }
}
