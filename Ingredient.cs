namespace PizzaConstructor
{
    public class Ingredient : Entity, IPriceable
    {
        private string _name;
        private float _price;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название ингредиента не может быть пустым");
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
                _price = value;
            }
        }

        public Ingredient(string name, float price)
        {
            Name = name;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Name} - {Price}";
        }
    }
}