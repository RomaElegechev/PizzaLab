namespace PizzaConstructor
{
    public class CombinedPizza : IPriceable
    {
        private readonly Dictionary<Pizza, double> _pizzaParts;
        private PizzaBase _base;
        private PizzaEdge _edge;
        private PizzaSize _size;

        public string Name { get; set; }
        public IReadOnlyDictionary<Pizza, double> PizzaParts => _pizzaParts;

        public PizzaSize Size
        {
            get => _size;
            set => _size = value;
        }

        public PizzaBase Base
        {
            get => _base;
            set
            {
                if (value == null)
                    throw new ArgumentException("Основа пиццы не может быть null");
                _base = value;
            }
        }

        public PizzaEdge Edge
        {
            get => _edge;
            set
            {
                if (_edge != null && value != null)
                {
                    Console.WriteLine($"Бортик '{_edge.Name}' заменен на '{value.Name}'");
                }
                _edge = value;
            }
        }

        public float Price
        {
            get
            {
                float multiplier = Size.GetPriceMultiplier();
                float total = Base.Price * multiplier;

                foreach (var (pizza, percentage) in _pizzaParts)
                {
                    float pizzaPrice = pizza.Price * (float)percentage / 100f;
                    total += pizzaPrice * multiplier;
                }

                if (Edge != null)
                {
                    total += Edge.Price * multiplier;
                }

                return total;
            }
        }

        public CombinedPizza(string name, PizzaBase pizzaBase, PizzaSize size)
        {
            Name = name;
            Base = pizzaBase ?? throw new ArgumentNullException(nameof(pizzaBase));
            Size = size;
            _pizzaParts = new Dictionary<Pizza, double>();
        }

        public void AddPizzaPart(Pizza pizza, double percentage)
        {
            if (pizza == null)
                throw new ArgumentNullException(nameof(pizza));

            if (percentage <= 0 || percentage > 100)
                throw new ArgumentException("Процент должен быть от 1 до 100");

            double totalPercentage = _pizzaParts.Values.Sum() + percentage;
            if (totalPercentage > 100)
                throw new ArgumentException($"Сумма процентов не может превышать 100%. Текущая сумма: {totalPercentage}%");

            _pizzaParts[pizza] = percentage;
        }

        public void RemovePizzaPart(Pizza pizza)
        {
            _pizzaParts.Remove(pizza);
        }

        public override string ToString()
        {
            string parts = string.Join(", ", _pizzaParts.Select(p => $"{p.Key.Name} ({p.Value}%)"));
            string edgeInfo = Edge != null ? $", бортик: {Edge.Name}" : "";
            string sizeInfo = $"[{Size.GetName()}]";
            return $"{Name} {sizeInfo} - {Price} (основа: {Base.Name}{edgeInfo})\n  Части: {parts}";
        }
    }
}