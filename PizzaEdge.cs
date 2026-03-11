namespace PizzaConstructor
{
    public class PizzaEdge : Entity, IPriceable
    {
        private string _name;
        private List<Ingredient> _ingredients;
        private List<Pizza> _allowedPizzas;
        private List<Pizza> _excludedPizzas;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название бортика не может быть пустым");
                _name = value;
            }
        }

        public IReadOnlyList<Ingredient> Ingredients => _ingredients.AsReadOnly();

        public decimal Price
        {
            get
            {
                decimal total = 0;
                foreach (var ingredient in _ingredients)
                    total += ingredient.Price;
                return total;
            }
        }

        public IReadOnlyList<Pizza> AllowedPizzas => _allowedPizzas.AsReadOnly();
        public IReadOnlyList<Pizza> ExcludedPizzas => _excludedPizzas.AsReadOnly();

        public PizzaEdge(string name, IEnumerable<Ingredient> ingredients)
        {
            Name = name;
            _ingredients = new List<Ingredient>(ingredients);
            _allowedPizzas = new List<Pizza>();
            _excludedPizzas = new List<Pizza>();
        }

        public void AddIngredient(Ingredient ingredient)
        {
            if (!_ingredients.Contains(ingredient))
                _ingredients.Add(ingredient);
        }

        public void RemoveIngredient(Ingredient ingredient) => _ingredients.Remove(ingredient);

        public void AllowForPizza(Pizza pizza)
        {
            if (!_allowedPizzas.Contains(pizza))
            {
                _allowedPizzas.Add(pizza);
                if (_excludedPizzas.Contains(pizza))
                    _excludedPizzas.Remove(pizza);
            }
        }

        public void ExcludeForPizza(Pizza pizza)
        {
            if (!_excludedPizzas.Contains(pizza))
            {
                _excludedPizzas.Add(pizza);
                if (_allowedPizzas.Contains(pizza))
                    _allowedPizzas.Remove(pizza);

                if (pizza.Edge != null && pizza.Edge.Id == this.Id)
                    pizza.Edge = null;
            }
        }

        public bool CanBeUsedWithPizza(Pizza pizza)
        {
            if (_excludedPizzas.Contains(pizza)) return false;
            if (_allowedPizzas.Count > 0 && !_allowedPizzas.Contains(pizza)) return false;
            return true;
        }

        public bool IsUsedInPizza(Pizza pizza) => pizza.Edge != null && pizza.Edge.Id == this.Id;

        public override string ToString()
        {
            string ingredientsList = _ingredients.Any()
                ? string.Join(", ", _ingredients.Select(i => i.Name))
                : "без ингредиентов";
            return $"{Name} бортик - {Price} (ингредиенты: {ingredientsList})";
        }
    }
}