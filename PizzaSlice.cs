namespace PizzaConstructor
{
    public class PizzaSlice
    {
        public int Index { get; set; }
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

        public override string ToString()
        {
            string ingredients = Ingredients.Count == 0 ? "без ингредиентов" : string.Join(", ", Ingredients.Select(i => i.Name));
            return $"Кусок {Index}: {ingredients}";
        }
    }
}