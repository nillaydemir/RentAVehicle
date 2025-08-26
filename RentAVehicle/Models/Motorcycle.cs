namespace RentAVehicle.Models
{
    public class Motorcycle : Vehicle
    {
        public int EngineDisplacement { get; set; }

        public Motorcycle()
        {
        }

        public Motorcycle(string brand, string model, string plateNumber, string fuel, decimal dailyFee, string vehicleType, string imagePath, string description,int engineDisplacement)
         : base(brand, model, plateNumber, fuel, dailyFee, vehicleType, imagePath, description)
        {
            EngineDisplacement = engineDisplacement;
            RequiredLicenceType = "A";

        }


        public override decimal HesaplaUcret(int numOfDay)
        {
            return DailyFee * numOfDay;
        }
    }
}
