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
        public static string GetName(this PizzaSize size) => size switch
        {
            PizzaSize.Small => "Маленькая",
            PizzaSize.Medium => "Средняя",
            PizzaSize.Large => "Большая",
            _ => "Неизвестный размер"
        };

        public static decimal GetPriceMultiplier(this PizzaSize size) => size switch
        {
            PizzaSize.Small => 0.8m,
            PizzaSize.Medium => 1.0m,
            PizzaSize.Large => 1.3m,
            _ => 1.0m
        };
    }
}