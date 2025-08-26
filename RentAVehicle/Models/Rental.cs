namespace RentAVehicle.Models
{
    public class Rental
    {
        private int _id;
        private int _vehicleId;
        private int _customerId;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        private decimal _totalFee;
        public DateTime TodayDate { get; set; }
        public int Id
        {
            get { return _id; }
            private set { _id = value; }
        }

        // EF Core navigation property -> set public kalmalı
        public Vehicle Vehicle { get; set; }
        public int VehicleId
        {
            get { return _vehicleId; }
            private set { _vehicleId = value; }
        }

        public Customer Customer { get; set; }
        public int CustomerId
        {
            get { return _customerId; }
            private set { _customerId = value; }
        }

     

        public decimal TotalFee
        {
            get { return _totalFee; }
            set { _totalFee = value; }
        }

        public Rental() { } 

        public Rental(Vehicle vehicle, Customer customer, DateTime startDate, DateTime endDate, DateTime todayDate)
        {
          

            Vehicle = vehicle;
            VehicleId = vehicle.Id;
            Customer = customer;
            CustomerId = customer.Id;
            TodayDate = todayDate;
            StartDate = startDate;
            EndDate = endDate;

            int numOfDay = (endDate - startDate).Days;
            TotalFee = vehicle.HesaplaUcret(numOfDay);

            // Aracı meşgul duruma geçir
            vehicle.GetType().GetProperty("IsAvailable")?.SetValue(vehicle, false);
        }
    }
}
