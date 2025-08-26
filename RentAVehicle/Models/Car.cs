namespace RentAVehicle.Models
{
    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car() { }

        public Car(string brand, string model, string plateNumber, string fuel, decimal dailyFee, string vehicleType, string imagePath,string description, int numberOfDoors)
       : base(brand, model, plateNumber, fuel, dailyFee, vehicleType, imagePath,description  )
        {
            NumberOfDoors = numberOfDoors;
            RequiredLicenceType = "B";
        }

        public override decimal HesaplaUcret(int numOfDay)
        {
            return DailyFee * numOfDay;
        }
    }
}
