namespace PizzaConstructor
{
    public class IngredientPriceComparer : IComparer<Ingredient>
    {
        public int Compare(Ingredient x, Ingredient y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            return x.Price.CompareTo(y.Price);
        }
    }

    public class IngredientNameComparer : IComparer<Ingredient>
    {
        public int Compare(Ingredient x, Ingredient y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            return string.Compare(x.Name, y.Name);
        }
    }

    public class PizzaPriceComparer : IComparer<Pizza>
    {
        public int Compare(Pizza x, Pizza y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            return x.Price.CompareTo(y.Price);
        }
    }
}