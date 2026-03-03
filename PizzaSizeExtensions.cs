namespace PizzaConstructor
{
    public enum PizzaSize
    {
        Small = 1,
        Medium = 2,
        Large = 3
    }

    public static class PizzaSizeExtensions
    {
        public static string GetName(this PizzaSize size)
        {
            return size switch
            {
                PizzaSize.Small => "Маленькая",
                PizzaSize.Medium => "Средняя",
                PizzaSize.Large => "Большая",
                _ => "Неизвестный размер"
            };
        }

        public static float GetPriceMultiplier(this PizzaSize size)
        {
            return size switch
            {
                PizzaSize.Small => 0.8f,
                PizzaSize.Medium => 1.0f,
                PizzaSize.Large => 1.3f,
                _ => 1.0f
            };
        }
    }
}