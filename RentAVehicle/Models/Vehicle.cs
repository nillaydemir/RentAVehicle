namespace RentAVehicle.Models
{
    public abstract class Vehicle
    {
        private int _id;
        private string _brand;
        private string _model;
        private string _plateNumber;
        private string _fuelType;
        private decimal _dailyFee;
        private string _vehicleType;
        private bool _isAvailable;
        private string _imagePath;
        public string RequiredLicenceType {  get; set; }
        private string _description;

        public ICollection<Rental> Rentals { get; set; }

        public int Id
        {
            get { return _id; }
            private set { _id = value; } // dışarıdan set edilemez
        }

        public string Brand
        {
            get { return _brand; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka boş olamaz.");
                _brand = value;
            }
        }

        public string Model
        {
            get { return _model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model boş olamaz.");
                _model = value;
            }
        }

        public string PlateNumber
        {
            get { return _plateNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Plaka boş olamaz.");
                _plateNumber = value;
            }
        }

        public string FuelType
        {
            get { return _fuelType; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Yakıt türü boş olamaz.");
                _fuelType = value;
            }
        }

        public decimal DailyFee
        {
            get { return _dailyFee; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Günlük ücret sıfır veya negatif olamaz.");
                _dailyFee = value;
            }
        }

        public string VehicleType
        {
            get { return _vehicleType; }
            set { _vehicleType = value; } // sadece constructor'dan set edilebilir
        }

        public bool IsAvailable
        {
            get { return _isAvailable; }
            set { _isAvailable = value; } // dışarıdan değiştirilemez


        }

        public string ImagePath
        {
            get { return _imagePath; }
            set { _imagePath = value; }
        }


        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public Vehicle() { }

        public Vehicle(string plateNumber, string brand, string model, string fuelType,
                       decimal dailyFee, string vehicleType, string imagePath, string description)
        {
            PlateNumber = plateNumber;
            Brand = brand;
            Model = model;
            FuelType = fuelType;
            DailyFee = dailyFee;
            VehicleType = vehicleType;
            IsAvailable = true;  // default
            ImagePath = imagePath;
            Description = description;
        }

        public abstract decimal HesaplaUcret(int numOfDay);
    }
}
