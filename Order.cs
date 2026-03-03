namespace PizzaConstructor
{
    public class Order : Entity
    {
        private string _orderNumber;
        private List<IPriceable> _items;
        private DateTime _orderTime;
        private DateTime? _scheduledTime;
        private OrderStatus _status;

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

        public IReadOnlyList<IPriceable> Items => _items.AsReadOnly();

        public DateTime OrderTime
        {
            get => _orderTime;
            private set => _orderTime = value;
        }

        public DateTime? ScheduledTime
        {
            get => _scheduledTime;
            set => _scheduledTime = value;
        }

        public OrderStatus Status
        {
            get => _status;
            set
            {
                _status = value;
                Console.WriteLine($"\nСТАТУС ЗАКАЗА #{_orderNumber} ИЗМЕНЕН");
                Console.WriteLine(this);
                Console.WriteLine("Состав заказа:");
                foreach (var item in Items)
                {
                    Console.WriteLine(item);
                }
            }
        }

        public float TotalPrice => _items.Sum(item => item.Price);

        public bool IsScheduled => _scheduledTime.HasValue;

        public Order(string orderNumber)
        {
            OrderNumber = orderNumber;
            _orderTime = DateTime.Now;
            _status = OrderStatus.Created;
            _items = new List<IPriceable>();
        }

        public void AddItem(IPriceable item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            _items.Add(item);
        }

        public void RemoveItem(IPriceable item)
        {
            _items.Remove(item);
        }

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

        public void Complete()
        {
            Status = OrderStatus.Completed;
        }

        public void Cancel()
        {
            Status = OrderStatus.Cancelled;
        }

        public override string ToString()
        {
            string scheduled = IsScheduled ? $", Отложен на: {ScheduledTime:g}" : "";

            return $"Заказ #{OrderNumber} от {OrderTime:g}{scheduled}\n" +
                   $"  Статус: {_status.GetName()}\n" +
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
        public static string GetName(this OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Created => "Создан",
                OrderStatus.Scheduled => "Отложен",
                OrderStatus.Completed => "Выполнен",
                OrderStatus.Cancelled => "Отменён",
                _ => "Неизвестно"
            };
        }
    }
}