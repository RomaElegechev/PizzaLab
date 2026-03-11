namespace PizzaConstructor
{
    public class OrderItem
    {
        public IPriceable Pizza { get; set; }
        public List<OrderItemAllocation> Allocations { get; set; } = new List<OrderItemAllocation>();
        public decimal TotalPrice => Pizza.Price;
    }
}