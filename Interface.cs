namespace PizzaConstructor
{
    public interface IEntity
    {
        Guid Id { get; }
    }

    public interface IPriceable
    {
        decimal Price { get; }
    }

    public interface IRepository<T> where T : IEntity
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(Guid id);
        T GetById(Guid id);
        IEnumerable<T> GetAll();
    }
}