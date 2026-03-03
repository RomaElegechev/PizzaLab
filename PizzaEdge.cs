using System;
using System.Collections.Generic;
using System.Linq;

namespace PizzaConstructor
{
    public class PizzaEdge : Entity, IPriceable
    {
        private string _name;
        private float _price;
        private List<Pizza> _allowedPizzas;
        private List<Pizza> _excludedPizzas;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название бортика не может быть пустым");
                _name = value;
            }
        }

        public float Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Цена не может быть отрицательной");
                _price = value;
            }
        }

        public IReadOnlyList<Pizza> AllowedPizzas => _allowedPizzas.AsReadOnly();
        public IReadOnlyList<Pizza> ExcludedPizzas => _excludedPizzas.AsReadOnly();

        public PizzaEdge(string name, float price)
        {
            Name = name;
            Price = price;
            _allowedPizzas = new List<Pizza>();
            _excludedPizzas = new List<Pizza>();
        }

        public void AllowForPizza(Pizza pizza)
        {
            if (!_allowedPizzas.Contains(pizza))
            {
                _allowedPizzas.Add(pizza);
                if (_excludedPizzas.Contains(pizza))
                    _excludedPizzas.Remove(pizza);
            }
        }

        public void ExcludeForPizza(Pizza pizza)
        {
            if (!_excludedPizzas.Contains(pizza))
            {
                _excludedPizzas.Add(pizza);
                if (_allowedPizzas.Contains(pizza))
                    _allowedPizzas.Remove(pizza);
            }
        }

        public bool IsUsedInPizza(Pizza pizza)
        {
            return pizza.Edge != null && pizza.Edge.Id == Id;
        }

        public bool CanBeUsedWithPizza(Pizza pizza)
        {
            if (_excludedPizzas.Contains(pizza))
                return false;

            if (_allowedPizzas.Count > 0 && !_allowedPizzas.Contains(pizza))
                return false;

            return true;
        }

        public override string ToString()
        {
            return $"{Name} бортик - {Price}";
        }
    }
}