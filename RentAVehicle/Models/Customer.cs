namespace RentAVehicle.Models
{
    public class Customer
    {
        private int _id;
        private string _firstName;
        private string _lastName;
        private string _licenceNo;
        private string _licenceType;
        private string _phone;
        private string _email;
        private string _passwordHash;
        public ICollection<Rental> Rentals { get; set; }
        public Customer() { }
        public int Id
        {
            get { return _id; }
           private  set { _id = value; } // sadece class içinde set edilebilir
        }

        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("İsim boş olamaz.");
                _firstName = value;
            }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Soyisim boş olamaz.");
                _lastName = value;
            }
        }

        public string LicenceNo
        {
            get { return _licenceNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ehliyet numarası boş olamaz.");
                _licenceNo = value;
                _licenceType = DetermineLicenceType(value); // otomatik set
            }
        }

        public string LicenceType
        {
            get { return _licenceType; }
            private set { _licenceType = value; } // dışarıdan değiştirilemez
        }

        public string Phone
        {
            get { return _phone; }
            set
            {
                if (value.Length < 10)
                    throw new ArgumentException("Telefon numarası geçersiz.");
                _phone = value;
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (!value.Contains("@"))
                    throw new ArgumentException("Geçerli bir e-posta giriniz.");
                _email = value;
            }
        }

        public string PasswordHash
        {
            get { return _passwordHash; }
            private set { _passwordHash = value; } // dışarıdan set edilemez
        }


       

        public Customer(string firstName, string lastName, string licenceNo, string phone, string email, string passwordHash)
        {
            FirstName = firstName;
            LastName = lastName;
            LicenceNo = licenceNo; // LicenceType otomatik set edilecek
            Phone = phone;
            Email = email;
            PasswordHash = passwordHash;
        }

        // LicenceNo'ya göre lisans tipi belirleme (son harf ile)
        private string DetermineLicenceType(string licenceNo)
        {
            if (string.IsNullOrEmpty(licenceNo))
                return "Bilinmiyor";

            string lastChar = licenceNo.Trim().ToUpper().Last().ToString();

            switch (lastChar)
            {
                case "A":
                    return "A";
                case "B":
                    return "B";
                case "C":
                    return "C";
                default:
                    return "Bilinmiyor";
            }
        }
    }
}
