namespace PizzaConstructor
{
    public class PizzaBase : Entity, IPriceable
    {
        private static float _classicBasePrice;
        private string _name;
        private float _price;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название основы не может быть пустым");
                _name = value;
            }
        }

        public float Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Цена не может быть отрицательной");

                if (_name != "Классическое" && _classicBasePrice > 0)
                {
                    float maxPrice = _classicBasePrice * 1.2f;
                    if (value > maxPrice)
                        throw new ArgumentException($"Цена не может превышать 20% от классической основы. Максимальная цена: {maxPrice}");
                }

                _price = value;

                if (_name == "Классическое")
                {
                    _classicBasePrice = value;
                }
            }
        }

        public static void SetClassicBasePrice(float price)
        {
            if (price < 0)
                throw new ArgumentException("Цена не может быть отрицательной");
            _classicBasePrice = price;
        }

        public PizzaBase(string name, float price)
        {
            Name = name;
            Price = price;

            if (name == "Классическое")
            {
                SetClassicBasePrice(price);
            }
        }

        public override string ToString()
        {
            return $"{Name} основа - {Price}";
        }
    }
}