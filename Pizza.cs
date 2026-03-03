namespace PizzaConstructor
{
    public class Pizza : Entity, IPriceable
    {
        private string _name;
        private List<Ingredient> _ingredients;
        private PizzaBase _base;
        private PizzaEdge _edge;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название пиццы не может быть пустым");
                _name = value;
            }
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

        public IReadOnlyList<Ingredient> Ingredients => _ingredients.AsReadOnly();

        public float Price
        {
            get
            {
                float total = Base.Price;

                foreach (var ingredient in _ingredients)
                {
                    total += ingredient.Price;
                }

                if (Edge != null)
                {
                    total += Edge.Price;
                }

                return total;
            }
        }

        public Pizza(string name, PizzaBase pizzaBase, IEnumerable<Ingredient> ingredients = null)
        {
            if (pizzaBase == null)
                throw new ArgumentException("Нельзя создать пиццу без основы");

            Name = name;
            Base = pizzaBase;
            _ingredients = ingredients != null ? new List<Ingredient>(ingredients) : new List<Ingredient>();
        }

        public void AddIngredient(Ingredient ingredient)
        {
            if (!_ingredients.Contains(ingredient))
                _ingredients.Add(ingredient);
        }

        public void RemoveIngredient(Ingredient ingredient)
        {
            _ingredients.Remove(ingredient);
        }

        public override string ToString()
        {
            string ingredientsList = _ingredients.Any()
                ? $"Ингредиенты: {string.Join(", ", _ingredients.Select(i => i.Name))}"
                : "Без ингредиентов";
            string edgeInfo = Edge != null ? $", бортик: {Edge.Name}" : "";
            return $"{Name} - {Price} (основа: {Base.Name}{edgeInfo})\n  {ingredientsList}";
        }
    }
}