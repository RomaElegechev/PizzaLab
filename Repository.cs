namespace PizzaConstructor
{
    public class Repository<T> : IRepository<T> where T : Entity
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (_items.Any(x => x.Id == entity.Id))
                throw new InvalidOperationException("Объект с таким ID уже существует");

            _items.Add(entity);
        }

        public void Update(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var existingIndex = _items.FindIndex(x => x.Id == entity.Id);
            if (existingIndex == -1)
                throw new InvalidOperationException("Объект не найден");

            _items[existingIndex] = entity;
        }

        public void Delete(Guid id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null)
                throw new InvalidOperationException("Объект не найден");

            _items.Remove(item);
        }

        public T GetById(Guid id)
        {
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<T> GetAll()
        {
            return _items.ToList();
        }

        public IEnumerable<T> Find(Func<T, bool> predicate)
        {
            return _items.Where(predicate);
        }
    }
}