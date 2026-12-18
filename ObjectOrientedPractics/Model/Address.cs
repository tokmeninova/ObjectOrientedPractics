using ObjectOrientedPractics.Services;



namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Представляет адрес доставки покупателя.
    /// </summary>
    public class Address : ICloneable, IEquatable<Address>
    {
        /// <summary>
        /// Почтовый индекс.
        /// </summary>
        private int _index;

        /// <summary>
        /// Страна или регион.
        /// </summary>
        private string _country;

        /// <summary>
        /// Город или населённый пункт.
        /// </summary>
        private string _city;

        /// <summary>
        /// Улица.
        /// </summary>
        private string _street;

        /// <summary>
        /// Номер дома.
        /// </summary>
        private string _building;

        /// <summary>
        /// Номер квартиры или помещения.
        /// </summary>
        private string _apartment;
  
    /// <summary>
    /// Почтовый индекс. Шестизначное число.
    /// </summary>
    public int Index
        {
            get 
            {
                return _index; 
            }
            set
            {
                if (value < 100000 || value > 999999)
                {
                    throw new ArgumentException(
                        "Почтовый индекс должен содержать 6 цифр.");
                }

                _index = value;
            }
        }

        /// <summary>
        /// Страна или регион. Не более 50 символов.
        /// </summary>
        public string Country
        {
            get
            {
                return _country; 
            }
            set
            {
                ValueValidator.AssertStringOnLength(
                    value, 50, nameof(Country));

                _country = value;
            }
        }

        /// <summary>
        /// Город. Не более 50 символов.
        /// </summary>
        public string City
        {
            get 
            {
                return _city; 
            }
            set
            {
                ValueValidator.AssertStringOnLength(
                    value, 50, nameof(City));

                _city = value;
            }
        }

        /// <summary>
        /// Улица. Не более 100 символов.
        /// </summary>
        public string Street
        {
            get 
            { 
                return _street;
            }
            set
            {
                ValueValidator.AssertStringOnLength(
                    value, 100, nameof(Street));

                _street = value;
            }
        }

        /// <summary>
        /// Номер дома. Не более 10 символов.
        /// </summary>
        public string Building
        {
            get 
            { 
                return _building;
            }
            set
            {
                ValueValidator.AssertStringOnLength(
                    value, 10, nameof(Building));

                _building = value;
            }
        }

        /// <summary>
        /// Номер квартиры. Не более 10 символов.
        /// </summary>
        public string Apartment
        {
            get 
            { 
                return _apartment;
            }
            set
            {
                ValueValidator.AssertStringOnLength(
                    value, 10, nameof(Apartment));

                _apartment = value;
            }
        }
        /// <summary>
        /// Возвращает адрес в виде строки.
        /// </summary>
        /// <returns>Полный адрес доставки.</returns>
        public override string ToString()
        {
            return $"{Index}, {Country}, {City}, " +
                   $"{Street}, {Building}, {Apartment}";
        }

        /// <summary>
        /// Создаёт пустой адрес.
        /// </summary>
        public Address()
        {
            _index = 0;
            _country = string.Empty;
            _city = string.Empty;
            _street = string.Empty;
            _building = string.Empty;
            _apartment = string.Empty;
        }

        /// <summary>
        /// Создаёт адрес с указанными данными.
        /// </summary>
        /// <param name="index">Почтовый индекс.</param>
        /// <param name="country">Страна.</param>
        /// <param name="city">Город.</param>
        /// <param name="street">Улица.</param>
        /// <param name="building">Номер дома.</param>
        /// <param name="apartment">Номер квартиры.</param>
        public Address(
            int index,
            string country,
            string city,
            string street,
            string building,
            string apartment)
        {
            Index = index;
            Country = country;
            City = city;
            Street = street;
            Building = building;
            Apartment = apartment;

        }
        /// <summary>
        /// Создаёт копию адреса.
        /// </summary>
        /// <returns>Копия объекта Address.</returns>
        public object Clone()
        {
            return MemberwiseClone();
        }
        /// <summary>
        /// Сравнивает текущий адрес с другим адресом.
        /// </summary>
        /// <param name="other">Другой адрес.</param>
        /// <returns>True, если адреса равны.</returns>
        public bool Equals(Address? other)
        {
            if (other == null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return Index == other.Index &&
                   Country == other.Country &&
                   City == other.City &&
                   Street == other.Street &&
                   Building == other.Building &&
                   Apartment == other.Apartment;
        }
        /// <summary>
        /// Сравнивает текущий объект с другим объектом.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>True, если объекты равны.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not Address)
            {
                return false;
            }

            return Equals((Address)obj);
        }
        /// <summary>
        /// Возвращает хеш-код адреса.
        /// </summary>
        /// <returns>Хеш-код адреса.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(
                Index,
                Country,
                City,
                Street,
                Building,
                Apartment);
        }

    }
}
