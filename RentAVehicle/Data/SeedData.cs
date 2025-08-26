using RentAVehicle.Data;
using RentAVehicle.Models;

public static class SeedData
{
    public static string GetLicenceType(string vehicleType)
    {
        return vehicleType switch
        {
            "Car" => "B",
            "Truck" => "C",
            "Motorcycle" => "A",
            _ => "B"
        };
    }

    public static void Initialize(RentAVehicleDbContext context)
    {

        

        if (!context.Vehicles.Any())
        {
            context.Vehicles.AddRange(
                new Car
                {
                    Brand = "Toyota",
                    Model = "Corolla",
                    PlateNumber = "34ABC123",
                    FuelType = "Benzin",
                    DailyFee = 800,
                    IsAvailable = true,
                    Description = "Toyota Corolla, konforlu sürüş deneyimi ve düşük yakıt tüketimi ile ideal bir aile aracıdır.",
                    RequiredLicenceType = GetLicenceType("Car"),
                    ImagePath = "/images/corolla.jpg",
                   NumberOfDoors = 4,
                   VehicleType ="Car"
                },
                new Car
                {
                    Brand = "Honda",
                    Model = "Civic",
                    PlateNumber = "34DEF456",
                    FuelType = "Dizel",
                    DailyFee = 900,
                    IsAvailable = true,
                    Description = "Honda Civic, sportif tasarımı ve yüksek performansı ile dikkat çeker.",
                    RequiredLicenceType = GetLicenceType("Car"),
                    ImagePath = "/images/civic.jpg",
                    NumberOfDoors=4,
                    VehicleType = "Car"
                },
                new Truck
                {
                    Brand = "Mercedes",
                    Model = "Actros",
                    PlateNumber = "06TRK789",
                    FuelType = "Dizel",
                    DailyFee = 2000,
                    IsAvailable = true,
                    Description = "Mercedes Actros, yüksek yük kapasitesi ile uzun yol taşımacılığı için uygundur.",
                    RequiredLicenceType = GetLicenceType("Truck"),
                    ImagePath = "/images/actros.jpg", 
                    LoadCapacity = 100,
                    VehicleType = "Truck"

                },
                new Motorcycle
                {
                    Brand = "Yamaha",
                    Model = "R25",
                    PlateNumber = "35MTR111",
                    FuelType = "Benzin",
                    DailyFee = 600,
                    IsAvailable = true,
                    Description = "Yamaha R25, hafif yapısı ve çevikliği ile şehir içi ve kısa mesafeler için idealdir.",
                    RequiredLicenceType = GetLicenceType("Motorcycle"),
                    ImagePath = "/images/r25.jpg",
                    EngineDisplacement =200,
                    VehicleType = "Motorcycle"

                },
                new Motorcycle
                {
                    Brand = "Kawasaki",
                    Model = "Ninja 400",
                    PlateNumber = "35MTR222",
                    FuelType = "Benzin",
                    DailyFee = 750,
                    IsAvailable = true,
                    Description = "Kawasaki Ninja 400, güçlü motoru ve dinamik tasarımı ile hız tutkunları için birebirdir.",
                    RequiredLicenceType = GetLicenceType("Motorcycle"),
                    ImagePath = "/images/ninja400.jpg",
                    EngineDisplacement =200,
                      VehicleType = "Motorcycle"

                }
            );

            

            context.SaveChanges();
        }

        //ekstra vehicle ekleme alanı 
      /*  context.Vehicles.Add(
            new Truck
        {
            Brand = "Freightliner",
            Model = "M2 106",
            PlateNumber = "34FRG456",
            FuelType = "Dizel",
            DailyFee = 2500,
            IsAvailable = true,
            Description = "Freightliner M2 106, güçlü motoru ve yüksek yük kapasitesiyle inşaat ve ağır taşımacılık için idealdir.",
            RequiredLicenceType = GetLicenceType("Truck"),
            ImagePath = "/images/truck.jpg",
            LoadCapacity = 120,
            VehicleType = "Truck"
        });*/

        context.SaveChanges();
    }
}
