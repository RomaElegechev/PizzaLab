namespace PizzaConstructor
{
    public class UserInterface
    {
        public void Clear() => Console.Clear();
        public void ShowHeader(string header) => Console.WriteLine($"{header}\n");
        public void PrintMessage(string message) => Console.WriteLine(message);
        public void PrintError(string error) => Console.WriteLine($"Ошибка: {error}");
        public void PrintSuccess(string message) => Console.WriteLine(message);
        public void PrintWarning(string message) => Console.WriteLine(message);
        public string ReadLine() => Console.ReadLine();
        public void WaitForKey(string message = "Нажмите любую клавишу...") { Console.WriteLine(message); Console.ReadKey(true); }

        public int GetInt(string prompt, int minValue, int maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result) && result >= minValue && result <= maxValue)
                    return result;
                PrintError($"Введите число от {minValue} до {maxValue}");
            }
        }

        public decimal GetDecimal(string prompt, decimal minValue = 0)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal result) && result >= minValue)
                    return result;
                PrintError($"Введите число не меньше {minValue}");
            }
        }

        public double GetDouble(string prompt, double minValue, double maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out double result) && result >= minValue && result <= maxValue)
                    return result;
                PrintError($"Введите число от {minValue} до {maxValue}");
            }
        }

        public string GetString(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();
                if (allowEmpty || !string.IsNullOrWhiteSpace(input))
                    return input ?? "";
                PrintError("Значение не может быть пустым");
            }
        }

        public Guid GetGuid(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (Guid.TryParse(input, out Guid result))
                    return result;
                PrintError("Некорректный формат ID");
            }
        }

        public DateTime GetFutureDateTime()
        {
            while (true)
            {
                Console.Write("Введите дату (ГГГГ-ММ-ДД): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
                {
                    PrintError("Неверный формат даты");
                    continue;
                }
                Console.Write("Введите время (ЧЧ:ММ): ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan time))
                {
                    PrintError("Неверный формат времени");
                    continue;
                }
                DateTime dateTime = date.Date.Add(time);
                if (dateTime < DateTime.Now)
                {
                    PrintError("Дата и время не могут быть в прошлом");
                    continue;
                }
                return dateTime;
            }
        }

        public int ShowMenu(string title, params string[] options)
        {
            Console.WriteLine($"\n{title}");
            for (int i = 0; i < options.Length; i++)
                Console.WriteLine($"{i + 1}. {options[i]}");
            Console.WriteLine("0. Назад");
            return GetInt("Выберите действие: ", 0, options.Length);
        }

        public void PrintEntity(Entity entity, string additionalInfo = "")
        {
            Console.WriteLine($"ID: {entity.Id}");
            if (!string.IsNullOrEmpty(additionalInfo))
                Console.WriteLine($"  {additionalInfo}");
        }

        public void ShowIngredients(IEnumerable<Ingredient> ingredients, bool showHeader = true)
        {
            if (showHeader) ShowHeader("СПИСОК ИНГРЕДИЕНТОВ");
            var list = ingredients.ToList();
            if (!list.Any()) { PrintMessage("Список пуст"); return; }
            Console.WriteLine($"Всего: {list.Count}\n");
            foreach (var ing in list.OrderBy(i => i.Name))
            {
                PrintEntity(ing, ing.ToString());
                Console.WriteLine();
            }
        }

        public void ShowBases(IEnumerable<PizzaBase> bases, bool showHeader = true)
        {
            if (showHeader) ShowHeader("СПИСОК ОСНОВ");
            var list = bases.ToList();
            if (!list.Any()) { PrintMessage("Список пуст"); return; }
            Console.WriteLine($"Всего: {list.Count}\n");
            foreach (var b in list)
            {
                PrintEntity(b, b.ToString());
                Console.WriteLine();
            }
        }

        public void ShowEdges(IEnumerable<PizzaEdge> edges, bool showHeader = true)
        {
            if (showHeader) ShowHeader("СПИСОК БОРТИКОВ");
            var list = edges.ToList();
            if (!list.Any()) { PrintMessage("Список пуст"); return; }
            Console.WriteLine($"Всего: {list.Count}\n");
            foreach (var e in list)
            {
                PrintEntity(e, e.ToString());
                Console.WriteLine();
            }
        }

        public void ShowPizzas(IEnumerable<Pizza> pizzas, bool showHeader = true)
        {
            if (showHeader) ShowHeader("СПИСОК ПИЦЦ");
            var list = pizzas.ToList();
            if (!list.Any()) { PrintMessage("Список пуст"); return; }
            Console.WriteLine($"Всего: {list.Count}\n");
            foreach (var p in list.OrderBy(p => p.Name))
            {
                PrintEntity(p, p.ToString());
                Console.WriteLine($"  Основа: {p.Base.Name}");
                Console.WriteLine($"  Ингредиенты: {(p.Ingredients.Any() ? string.Join(", ", p.Ingredients.Select(i => i.Name)) : "нет")}");
                if (p.Edge != null) Console.WriteLine($"  Бортик: {p.Edge.Name}");
                Console.WriteLine();
            }
        }

        public void ShowOrders(IEnumerable<Order> orders, bool detailed = true)
        {
            var list = orders.ToList();
            if (!list.Any()) { PrintMessage("Заказов нет"); return; }
            Console.WriteLine($"Всего заказов: {list.Count}\n");
            foreach (var o in list)
            {
                Console.WriteLine(o);
                if (detailed)
                {
                    Console.WriteLine("  Состав:");
                    foreach (var item in o.Items)
                    {
                        Console.WriteLine($"    • {item.Pizza}");
                        if (item.Allocations.Any())
                        {
                            Console.WriteLine($"      Распределение: {string.Join(", ", item.Allocations.Select(a => $"{a.Guest.Name}: {a.Amount}"))}");
                        }
                    }
                    var balances = o.CalculateGuestBalances();
                    Console.WriteLine("  К оплате по гостям:");
                    foreach (var kv in balances)
                        Console.WriteLine($"    {kv.Key.Name}: {kv.Value}");
                }
                Console.WriteLine();
            }
        }

        public T ChooseEntity<T>(IEnumerable<T> entities, string prompt) where T : Entity
        {
            var list = entities.ToList();
            if (!list.Any())
            {
                PrintWarning("Нет доступных элементов");
                return null;
            }
            foreach (var e in list)
                PrintEntity(e, e.ToString());
            Console.WriteLine();
            Guid id = GetGuid(prompt);
            return list.FirstOrDefault(e => e.Id == id);
        }

        public List<Guest> ChooseMultipleGuests(IEnumerable<Guest> guests, string prompt)
        {
            var list = guests.ToList();
            if (!list.Any()) return new List<Guest>();
            Console.WriteLine("Доступные гости:");
            for (int i = 0; i < list.Count; i++)
                Console.WriteLine($"{i + 1}. {list[i].Name}");
            Console.WriteLine("Введите номера гостей через запятую (например, 1,3) или 'all' для всех:");
            string input = Console.ReadLine();
            if (input.Trim().ToLower() == "all")
                return list.ToList();
            var indices = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                               .Select(s => int.TryParse(s.Trim(), out int idx) ? idx : 0)
                               .Where(idx => idx >= 1 && idx <= list.Count)
                               .Select(idx => list[idx - 1])
                               .ToList();
            return indices;
        }
    }
}