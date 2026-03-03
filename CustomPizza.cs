namespace PizzaConstructor
{
    public class CustomPizza : IPriceable
    {
        private List<Ingredient> _ingredients;
        private PizzaBase _base;
        private PizzaEdge _edge;
        private PizzaSize _size;

        public string Name { get; set; }
        public IReadOnlyList<Ingredient> Ingredients => _ingredients.AsReadOnly();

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

                foreach (var ingredient in _ingredients)
                {
                    total += ingredient.Price * multiplier;
                }

                if (Edge != null)
                {
                    total += Edge.Price * multiplier;
                }

                return total;
            }
        }

        public CustomPizza(string name, PizzaBase pizzaBase, PizzaSize size, IEnumerable<Ingredient> ingredients = null)
        {
            Name = name;
            Base = pizzaBase ?? throw new ArgumentNullException(nameof(pizzaBase));
            Size = size;
            _ingredients = ingredients != null ? new List<Ingredient>(ingredients) : new List<Ingredient>();
        }

        public void AddIngredient(Ingredient ingredient)
        {
            if (!_ingredients.Contains(ingredient))
            {
                _ingredients.Add(ingredient);
            }
        }

        public void RemoveIngredient(Ingredient ingredient)
        {
            _ingredients.Remove(ingredient);
        }

        public override string ToString()
        {
            string ingredientsList = _ingredients.Any()
                ? string.Join(", ", _ingredients.Select(i => i.Name))
                : "без ингредиентов";
            string edgeInfo = Edge != null ? $", бортик: {Edge.Name}" : "";
            string sizeInfo = $"[{Size.GetName()}]";
            return $"{Name} {sizeInfo} - {Price} (основа: {Base.Name}{edgeInfo})\n  Ингредиенты: {ingredientsList}";
        }
    }
}