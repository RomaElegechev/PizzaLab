namespace PizzaConstructor
{
    public class Guest : Entity
    {
        public string Name { get; set; }

        public Guest(string name)
        {
            Name = name;
        }

        public override string ToString() => Name;
    }
}