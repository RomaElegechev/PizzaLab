namespace PizzaConstructor
{
    public class Order : Entity
    {
        private string _orderNumber;
        private List<OrderItem> _items;
        private DateTime _orderTime;
        private DateTime? _scheduledTime;
        private OrderStatus _status;
        private List<Guest> _guests;

        public string OrderNumber
        {
            get => _orderNumber;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Номер заказа не может быть пустым");
                _orderNumber = value;
            }
        }

        public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
        public IReadOnlyList<Guest> Guests => _guests.AsReadOnly();
        public DateTime OrderTime { get => _orderTime; private set => _orderTime = value; }
        public DateTime? ScheduledTime { get => _scheduledTime; set => _scheduledTime = value; }

        public OrderStatus Status
        {
            get => _status;
            set
            {
                _status = value;
                Console.WriteLine($"\n=== СТАТУС ЗАКАЗА #{_orderNumber} ИЗМЕНЕН ===");
                Console.WriteLine(this);
                Console.WriteLine("Состав заказа:");
                foreach (var item in Items)
                    Console.WriteLine($"  • {item.Pizza}");
            }
        }

        public decimal TotalPrice => _items.Sum(item => item.TotalPrice);
        public bool IsScheduled => _scheduledTime.HasValue;

        public Order(string orderNumber)
        {
            OrderNumber = orderNumber;
            _orderTime = DateTime.Now;
            _status = OrderStatus.Created;
            _items = new List<OrderItem>();
            _guests = new List<Guest>();
        }

        public void AddGuest(Guest guest)
        {
            if (!_guests.Any(g => g.Id == guest.Id))
                _guests.Add(guest);
        }

        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        public void RemoveItem(OrderItem item) => _items.Remove(item);

        public void Schedule(DateTime scheduledTime)
        {
            if (scheduledTime < DateTime.Now)
                throw new ArgumentException("Время отложенного заказа не может быть в прошлом");
            _scheduledTime = scheduledTime;
            Status = OrderStatus.Scheduled;
        }

        public void CancelSchedule()
        {
            _scheduledTime = null;
            Status = OrderStatus.Created;
        }

        public void Complete() => Status = OrderStatus.Completed;
        public void Cancel() => Status = OrderStatus.Cancelled;

        public Dictionary<Guest, decimal> CalculateGuestBalances()
        {
            var balances = _guests.ToDictionary(g => g, g => 0m);
            foreach (var item in _items)
            {
                if (item.Allocations.Count == 0)
                {
                    if (_guests.Count > 0)
                    {
                        decimal share = Math.Round(item.TotalPrice / _guests.Count, 2);
                        decimal totalAllocated = 0;
                        for (int i = 0; i < _guests.Count; i++)
                        {
                            var guest = _guests[i];
                            decimal amount = (i == _guests.Count - 1) ? item.TotalPrice - totalAllocated : share;
                            balances[guest] += amount;
                            totalAllocated += amount;
                        }
                    }
                }
                else
                {
                    foreach (var alloc in item.Allocations)
                        balances[alloc.Guest] += alloc.Amount;
                }
            }
            return balances;
        }

        public override string ToString()
        {
            string scheduled = IsScheduled ? $", Отложен на: {ScheduledTime:g}" : "";
            string statusEmoji = _status switch
            {
                OrderStatus.Created => "🆕",
                OrderStatus.Scheduled => "⏰",
                OrderStatus.Completed => "✅",
                OrderStatus.Cancelled => "❌",
                _ => "❓"
            };

            return $"{statusEmoji} Заказ #{OrderNumber} от {OrderTime:g}{scheduled}\n" +
                   $"  Статус: {_status.GetName()}\n" +
                   $"  Гостей: {_guests.Count}\n" +
                   $"  Позиций: {_items.Count}\n" +
                   $"  Сумма: {TotalPrice}";
        }
    }

    public enum OrderStatus
    {
        Created = 1,
        Scheduled = 2,
        Completed = 3,
        Cancelled = 4
    }

    public static class OrderStatusExtensions
    {
        public static string GetName(this OrderStatus status) => status switch
        {
            OrderStatus.Created => "Создан",
            OrderStatus.Scheduled => "Отложен",
            OrderStatus.Completed => "Выполнен",
            OrderStatus.Cancelled => "Отменён",
            _ => "Неизвестно"
        };
    }
}