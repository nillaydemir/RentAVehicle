using RentAVehicle.Models;

namespace RentAVehicle.ViewModels
{
    public class RentalViewModel
    {
        public int VehicleId { get; set; }
        public string VehicleType { get; set; }  // Araç türü kontrol için
        public string RequiredLicenseType { get; set; } // Gerekli ehliyet tipi
        public decimal DailyFee { get; set; }
        public Vehicle Vehicle { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);
      
        // Hesaplama amaçlı (toplam ücret)
        public decimal TotalFee => (EndDate - StartDate).Days * DailyFee;
    }
}
