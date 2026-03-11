namespace PizzaConstructor
{
    public class SlicedPizza : IPriceable
    {
        public string Name { get; set; }
        public PizzaBase Base { get; set; }
        public PizzaSize Size { get; set; }
        public List<PizzaSlice> Slices { get; set; }
        public PizzaEdge Edge { get; set; }

        public decimal Price
        {
            get
            {
                decimal multiplier = Size.GetPriceMultiplier();
                decimal total = Base.Price * multiplier;
                foreach (var slice in Slices)
                    foreach (var ing in slice.Ingredients)
                        total += ing.Price * multiplier;
                if (Edge != null)
                    total += Edge.Price * multiplier;
                return total;
            }
        }

        public SlicedPizza(string name, PizzaBase pizzaBase, PizzaSize size)
        {
            Name = name;
            Base = pizzaBase ?? throw new ArgumentNullException(nameof(pizzaBase));
            Size = size;
            int sliceCount = size switch
            {
                PizzaSize.Small => 6,
                PizzaSize.Medium => 8,
                PizzaSize.Large => 12,
                _ => 8
            };
            Slices = new List<PizzaSlice>();
            for (int i = 1; i <= sliceCount; i++)
                Slices.Add(new PizzaSlice { Index = i });
        }

        public override string ToString()
        {
            string edgeInfo = Edge != null ? $", бортик: {Edge.Name}" : "";
            return $"{Name} [{Size.GetName()}] (покусочная) - {Price} (основа: {Base.Name}{edgeInfo})";
        }
    }
}