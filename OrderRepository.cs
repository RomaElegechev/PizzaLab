namespace PizzaConstructor
{
    public class OrderRepository : IRepository<Order>
    {
        private readonly List<Order> _orders = new List<Order>();
        private int _lastOrderNumber = 1000;

        public void Add(Order entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (_orders.Any(x => x.Id == entity.Id))
                throw new InvalidOperationException("Заказ с таким ID уже существует");
            _orders.Add(entity);
        }

        public void Update(Order entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            var existingIndex = _orders.FindIndex(x => x.Id == entity.Id);
            if (existingIndex == -1) throw new InvalidOperationException("Заказ не найден");
            _orders[existingIndex] = entity;
        }

        public void Delete(Guid id)
        {
            var order = _orders.FirstOrDefault(x => x.Id == id);
            if (order == null) throw new InvalidOperationException("Заказ не найден");
            _orders.Remove(order);
        }

        public Order GetById(Guid id) => _orders.FirstOrDefault(x => x.Id == id);
        public IEnumerable<Order> GetAll() => _orders.ToList();
        public IEnumerable<Order> Find(Func<Order, bool> predicate) => _orders.Where(predicate);
        public string GenerateOrderNumber() => $"ORD-{++_lastOrderNumber}";
        public IEnumerable<Order> GetOrdersByDate(DateTime date) => _orders.Where(o => o.OrderTime.Date == date.Date);
        public IEnumerable<Order> GetScheduledOrders() => _orders.Where(o => o.IsScheduled);
        public IEnumerable<Order> GetOrdersByStatus(OrderStatus status) => _orders.Where(o => o.Status == status);
    }
}