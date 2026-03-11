/*
namespace PizzaConstructor
{
    public class PizzaConsoleManager
    {
        private Repository<Ingredient> _ingredientRepo;
        private Repository<PizzaBase> _baseRepo;
        private Repository<Pizza> _pizzaRepo;
        private Repository<PizzaEdge> _edgeRepo;
        private OrderRepository _orderRepo;

        public PizzaConsoleManager()
        {
            _ingredientRepo = new Repository<Ingredient>();
            _baseRepo = new Repository<PizzaBase>();
            _pizzaRepo = new Repository<Pizza>();
            _edgeRepo = new Repository<PizzaEdge>();
            _orderRepo = new OrderRepository();

            Ingredient cheese = new Ingredient("Сыр", 50);
            Ingredient tomato = new Ingredient("Помидоры", 30);
            Ingredient mushrooms = new Ingredient("Шампиньоны", 40);
            Ingredient pepperoni = new Ingredient("Пепперони", 80);

            _ingredientRepo.Add(cheese);
            _ingredientRepo.Add(tomato);
            _ingredientRepo.Add(mushrooms);
            _ingredientRepo.Add(pepperoni);

            var classicBase = new PizzaBase("Классическое", 100);
            var blackBase = new PizzaBase("Кунжутное", 115); 
            var thickBase = new PizzaBase("Толстое", 120); 

            _baseRepo.Add(classicBase);
            _baseRepo.Add(blackBase);
            _baseRepo.Add(thickBase);
        }

        public void Run()
        {
            while (true)
            {
                ConsoleHelper.ClearWithHeader("ГЛАВНОЕ МЕНЮ");

                int choice = ConsoleHelper.ShowMenu("Список действий: ",
                    "Управление ингредиентами",
                    "Управление основами",
                    "Управление бортиками",
                    "Управление пиццами",
                    "Управление заказами");

                switch (choice)
                {
                    case 1: 
                        ManageIngredients(); 
                        break;
                    case 2: 
                        ManageBases(); 
                        break;
                    case 3: 
                        ManageEdges(); 
                        break;
                    case 4: 
                        ManagePizzas(); 
                        break;
                    case 5: 
                        ManageOrders(); 
                        break;
                    case 0:
                        Console.WriteLine("Программа успешно завершена!");
                        return;
                }
            }
        }

        private void ManageIngredients()
        {
            while (true)
            {
                ConsoleHelper.ClearWithHeader("УПРАВЛЕНИЕ ИНГРЕДИЕНТАМИ");

                int choice = ConsoleHelper.ShowMenu("Ингредиенты:",
                    "Добавить ингредиент",
                    "Удалить ингредиент",
                    "Редактировать ингредиент",
                    "Показать все ингредиенты",
                    "Сортировать ингредиенты");

                switch (choice)
                {
                    case 1: 
                        AddIngredient(); 
                        break;
                    case 2: 
                        RemoveIngredient(); 
                        break;
                    case 3: 
                        EditIngredient(); 
                        break;
                    case 4: 
                        ShowAllIngredients(); 
                        break;
                    case 5: 
                        SortIngredients(); 
                        break;
                    case 0: return;
                }

                if (choice != 0) ConsoleHelper.WaitForKey();
            }
        }

        private void AddIngredient()
        {
            ConsoleHelper.ClearWithHeader("ДОБАВЛЕНИЕ ИНГРЕДИЕНТА");

            try
            {
                string name = ConsoleHelper.GetString("Введите название ингредиента: ");

                if (_ingredientRepo.GetAll().Any(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"\nИнгредиент с названием '{name}' уже существует!");
                    return;
                }

                float price = ConsoleHelper.GetFloat("Введите цену: ");

                var ingredient = new Ingredient(name, price);
                _ingredientRepo.Add(ingredient);

                ConsoleHelper.PrintEntity(ingredient, ingredient.ToString());
                Console.WriteLine($"\nИнгредиент успешно добавлен!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        private void RemoveIngredient()
        {
            bool continueRemoving = true;
            while (continueRemoving)
            {
                ConsoleHelper.ClearWithHeader("УДАЛЕНИЕ ИНГРЕДИЕНТА");

                ShowAllIngredients(false);

                if (!_ingredientRepo.GetAll().Any())
                {
                    Console.WriteLine("\nНет ингредиентов для удаления");
                    return;
                }

                Console.WriteLine("\nВведите ID ингредиента для удаления (или введите 0 для выхода):");
                string input = Console.ReadLine();

                if (input == "0")
                {
                    continueRemoving = false;
                    continue;
                }

                if (Guid.TryParse(input, out Guid id))
                {
                    try
                    {
                        var ingredient = _ingredientRepo.GetById(id);
                        if (ingredient == null)
                        {
                            Console.WriteLine("\nИнгредиент не найден");
                            ConsoleHelper.WaitForKey();
                            continue;
                        }

                        foreach (var pizza in _pizzaRepo.GetAll())
                        {
                            Console.WriteLine($"Из пиццы {pizza}\n удалён {ingredient}");
                            pizza.RemoveIngredient(ingredient);
                        }

                        _ingredientRepo.Delete(id);
                        Console.WriteLine($"\nИнгредиент '{ingredient.Name}' удален");

                        int choice = ConsoleHelper.ShowMenu("Продолжить удаление?",
                            "Да",
                            "Нет");

                        if (choice == 2) continueRemoving = false;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nОшибка: {ex.Message}");
                        ConsoleHelper.WaitForKey();
                    }
                }
                else
                {
                    Console.WriteLine("\nНекорректный ID");
                    ConsoleHelper.WaitForKey();
                }
            }
        }

        private void EditIngredient()
        {
            ConsoleHelper.ClearWithHeader("РЕДАКТИРОВАНИЕ ИНГРЕДИЕНТА");

            ShowAllIngredients(false);

            if (!_ingredientRepo.GetAll().Any())
            {
                Console.WriteLine("\nНет ингредиентов для редактирования");
                return;
            }

            Guid id = ConsoleHelper.GetGuid("Введите ID ингредиента для редактирования: ");

            var ingredient = _ingredientRepo.GetById(id);
            if (ingredient == null)
            {
                Console.WriteLine("\nИнгредиент не найден");
                return;
            }

            Console.WriteLine($"\nТекущие данные: {ingredient}");
            Console.WriteLine("(Оставьте поле пустым, чтобы оставить без изменений)\n");

            string newName = ConsoleHelper.GetString("Новое название: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_ingredientRepo.GetAll().Any(i => i.Id != id && i.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"\nИнгредиент с названием '{newName}' уже существует!");

                    int choice = ConsoleHelper.ShowMenu("Продолжить редактирование?",
                        "Да, изменить только цену",
                        "Нет, отменить редактирование");

                    if (choice == 2) return;
                }
                else
                {
                    try
                    {
                        ingredient.Name = newName;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nОшибка при изменении названия: {ex.Message}");
                        return;
                    }
                }
            }

            string priceInput = ConsoleHelper.GetString("Новая цена: ", true);
            if (!string.IsNullOrWhiteSpace(priceInput))
            {
                if (float.TryParse(priceInput, out float newPrice))
                {
                    try
                    {
                        ingredient.Price = newPrice;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nОшибка при установке цены: {ex.Message}");
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("\nНекорректный формат цены");
                    return;
                }
            }

            _ingredientRepo.Update(ingredient);
            Console.WriteLine($"\nИнгредиент обновлен: {ingredient}");
        }

        private void ShowAllIngredients(bool showHeader = true)
        {
            if (showHeader)
                ConsoleHelper.ClearWithHeader("СПИСОК ИНГРЕДИЕНТОВ");

            var ingredients = _ingredientRepo.GetAll().ToList();

            if (!ingredients.Any())
            {
                Console.WriteLine("Список ингредиентов пуст");
                return;
            }

            Console.WriteLine($"Всего ингредиентов: {ingredients.Count}\n");

            foreach (var ingredient in ingredients.OrderBy(i => i.Name))
            {
                ConsoleHelper.PrintEntity(ingredient, ingredient.ToString());
                Console.WriteLine();
            }
        }

        private void SortIngredients()
        {
            ConsoleHelper.ClearWithHeader("СОРТИРОВКА ИНГРЕДИЕНТОВ");

            int choice = ConsoleHelper.ShowMenu("Выберите тип сортировки",
                "По названию (А-Я)",
                "По названию (Я-А)",
                "По цене (возрастание)",
                "По цене (убывание)");

            IEnumerable<Ingredient> sorted = _ingredientRepo.GetAll();

            switch (choice)
            {
                case 1:
                    sorted = sorted.OrderBy(i => i.Name);
                    Console.WriteLine("\nСортировка по названию (А-Я)");
                    break;
                case 2:
                    sorted = sorted.OrderByDescending(i => i.Name);
                    Console.WriteLine("\nСортировка по названию (Я-А)");
                    break;
                case 3:
                    sorted = sorted.OrderBy(i => i.Price);
                    Console.WriteLine("\nСортировка по цене (возрастание)");
                    break;
                case 4:
                    sorted = sorted.OrderByDescending(i => i.Price);
                    Console.WriteLine("\nСортировка по цене (убывание)");
                    break;
                case 0:
                    return;
            }

            foreach (var ingredient in sorted)
            {
                ConsoleHelper.PrintEntity(ingredient, ingredient.ToString());
            }
        }

        private void ManageBases()
        {
            while (true)
            {
                ConsoleHelper.ClearWithHeader("УПРАВЛЕНИЕ ОСНОВАМИ");

                int choice = ConsoleHelper.ShowMenu("Основы для пиццы",
                    "Добавить основу",
                    "Удалить основу",
                    "Редактировать основу",
                    "Показать все основы",
                    "Фильтр основ");

                switch (choice)
                {
                    case 1: AddBase(); break;
                    case 2: RemoveBase(); break;
                    case 3: EditBase(); break;
                    case 4: ShowAllBases(); break;
                    case 5: FilterBases(); break;
                    case 0: return;
                }

                if (choice != 0) ConsoleHelper.WaitForKey();
            }
        }

        private void AddBase()
        {
            ConsoleHelper.ClearWithHeader("ДОБАВЛЕНИЕ ОСНОВЫ");

            try
            {
                string name = ConsoleHelper.GetString("Введите название основы: ");

                if (_baseRepo.GetAll().Any(b => b.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"\nОснова с названием '{name}' уже существует!");
                    return;
                }

                float price = ConsoleHelper.GetFloat("Введите цену: ");

                var pizzaBase = new PizzaBase(name, price);
                _baseRepo.Add(pizzaBase);

                ConsoleHelper.PrintEntity(pizzaBase, pizzaBase.ToString());
                Console.WriteLine($"\nОснова успешно добавлена!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        private void RemoveBase()
        {
            ConsoleHelper.ClearWithHeader("УДАЛЕНИЕ ОСНОВЫ");

            ShowAllBases(false);

            if (!_baseRepo.GetAll().Any())
            {
                Console.WriteLine("\nНет основ для удаления");
                return;
            }

            Guid id = ConsoleHelper.GetGuid("Введите ID основы для удаления: ");

            try
            {
                var pizzaBase = _baseRepo.GetById(id);
                if (pizzaBase == null)
                {
                    Console.WriteLine("\nОснова не найдена");
                    return;
                }

                _baseRepo.Delete(id);
                Console.WriteLine($"\nОснова '{pizzaBase.Name}' удалена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        private void EditBase()
        {
            ConsoleHelper.ClearWithHeader("РЕДАКТИРОВАНИЕ ОСНОВЫ");

            ShowAllBases(false);

            if (!_baseRepo.GetAll().Any())
            {
                Console.WriteLine("\nНет основ для редактирования");
                return;
            }

            Guid id = ConsoleHelper.GetGuid("Введите ID основы для редактирования: ");

            var pizzaBase = _baseRepo.GetById(id);
            if (pizzaBase == null)
            {
                Console.WriteLine("\nОснова не найдена");
                return;
            }

            Console.WriteLine($"\nТекущие данные: {pizzaBase}");
            Console.WriteLine("(Оставьте поле пустым, чтобы оставить без изменений)\n");

            string newName = ConsoleHelper.GetString("Новое название: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_baseRepo.GetAll().Any(b => b.Id != id && b.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"\nОснова с названием '{newName}' уже существует!");

                    int choice = ConsoleHelper.ShowMenu("Продолжить редактирование?",
                        "Да, изменить только цену",
                        "Нет, отменить редактирование");

                    if (choice == 2) return;
                }
                else
                {
                    pizzaBase.Name = newName;
                }
            }

            string priceInput = ConsoleHelper.GetString("Новая цена: ", true);
            if (!string.IsNullOrWhiteSpace(priceInput))
            {
                if (float.TryParse(priceInput, out float newPrice))
                {
                    try
                    {
                        float oldPrice = pizzaBase.Price;
                        bool wasClassic = pizzaBase.Name == "Классическое";

                        pizzaBase.Price = newPrice;

                        if (wasClassic || pizzaBase.Name == "Классическое")
                        {
                            CheckOtherBasesAfterClassicChange();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nОшибка при установке цены: {ex.Message}");
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("\nНекорректный формат цены");
                    return;
                }
            }

            _baseRepo.Update(pizzaBase);
            Console.WriteLine($"\nОснова обновлена: {pizzaBase}");
        }

        private void CheckOtherBasesAfterClassicChange()
        {
            var classicBase = _baseRepo.GetAll().FirstOrDefault(b => b.Name == "Классическое");
            if (classicBase == null) return;

            var otherBases = _baseRepo.GetAll().Where(b => b.Name != "Классическое").ToList();
            bool hasErrors = false;

            foreach (var otherBase in otherBases)
            {
                float maxPrice = classicBase.Price * 1.2f;
                if (otherBase.Price > maxPrice)
                {
                    Console.WriteLine($"\nВнимание! Основа '{otherBase.Name}' (цена: {otherBase.Price}) превышает 20% от новой цены классической основы ({classicBase.Price})");
                    Console.WriteLine($"  Максимально допустимая цена: {maxPrice}");
                    hasErrors = true;
                }
            }

            if (hasErrors)
            {
                foreach (var otherBase in otherBases)
                {
                    float maxPrice = classicBase.Price * 1.2f;
                    if (otherBase.Price > maxPrice)
                    {
                        otherBase.Price = maxPrice;
                        _baseRepo.Update(otherBase);
                        Console.WriteLine($"Цена основы '{otherBase.Name}' снижена до {maxPrice}");
                    }
                }
            }
        }

        private void ShowAllBases(bool showHeader = true)
        {
            if (showHeader)
                ConsoleHelper.ClearWithHeader("СПИСОК ОСНОВ");

            var bases = _baseRepo.GetAll().ToList();

            if (!bases.Any())
            {
                Console.WriteLine("Список основ пуст");
                return;
            }

            Console.WriteLine($"Всего основ: {bases.Count}\n");

            foreach (var pizzaBase in bases)
            {
                ConsoleHelper.PrintEntity(pizzaBase, pizzaBase.ToString());
                Console.WriteLine();
            }
        }

        private void FilterBases()
        {
            ConsoleHelper.ClearWithHeader("ФИЛЬТР ОСНОВ");

            Console.WriteLine("1. Показать классическую основу");
            Console.WriteLine("2. Показать основы дороже указанной цены");
            Console.WriteLine("3. Показать основы дешевле указанной цены");
            Console.WriteLine("4. Показать все основы");

            int choice = ConsoleHelper.GetInt("Выберите действие: ", 1, 4);

            var bases = _baseRepo.GetAll().ToList();

            switch (choice)
            {
                case 1:
                    var classic = bases.FirstOrDefault(b => b.Name == "Классическое");
                    if (classic != null)
                    {
                        ConsoleHelper.PrintEntity(classic, classic.ToString());
                    }
                    else
                    {
                        Console.WriteLine("Классическая основа не найдена");
                    }
                    break;

                case 2:
                    float minPrice = ConsoleHelper.GetFloat("Введите минимальную цену: ");
                    var expensiveBases = bases.Where(b => b.Price > minPrice).ToList();
                    foreach (var b in expensiveBases)
                    {
                        ConsoleHelper.PrintEntity(b, b.ToString());
                        Console.WriteLine();
                    }
                    break;

                case 3:
                    float maxPrice = ConsoleHelper.GetFloat("Введите максимальную цену: ");
                    var cheapBases = bases.Where(b => b.Price < maxPrice).ToList();
                    foreach (var b in cheapBases)
                    {
                        ConsoleHelper.PrintEntity(b, b.ToString());
                        Console.WriteLine();
                    }
                    break;

                case 4:
                    ShowAllBases();
                    break;
            }
        }

        private void ManageEdges()
        {
            while (true)
            {
                ConsoleHelper.ClearWithHeader("УПРАВЛЕНИЕ БОРТИКАМИ");

                int choice = ConsoleHelper.ShowMenu("Бортики для пиццы",
                    "Добавить бортик",
                    "Удалить бортик",
                    "Редактировать бортик",
                    "Показать все бортики",
                    "Управление совместимостью",
                    "Фильтр бортиков");

                switch (choice)
                {
                    case 1: 
                        AddEdge(); 
                        break;
                    case 2: 
                        RemoveEdge(); 
                        break;
                    case 3: 
                        EditEdge(); 
                        break;
                    case 4: 
                        ShowAllEdges(); 
                        break;
                    case 5: 
                        ManageEdgeCompatibility(); 
                        break;
                    case 6: 
                        FilterEdges(); 
                        break;
                    case 0: return;
                }

                if (choice != 0) ConsoleHelper.WaitForKey();
            }
        }

        private void AddEdge()
        {
            ConsoleHelper.ClearWithHeader("ДОБАВЛЕНИЕ БОРТИКА");

            try
            {
                string name = ConsoleHelper.GetString("Введите название бортика: ");

                if (_edgeRepo.GetAll().Any(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"\nБортик с названием '{name}' уже существует!");
                    return;
                }

                var ingredients = _ingredientRepo.GetAll().ToList();
                var selectedIngredients = new List<Ingredient>();

                if (!ingredients.Any())
                {
                    Console.WriteLine("\nВ системе нет ингредиентов! Бортик будет без ингредиентов.");
                }
                else
                {
                    Console.WriteLine("\nДоступные ингредиенты для бортика (вводите ID для добавления, 0 для завершения):");
                    foreach (var ing in ingredients)
                    {
                        ConsoleHelper.PrintEntity(ing, ing.ToString());
                    }

                    bool addingIngredients = true;
                    while (addingIngredients)
                    {
                        Console.WriteLine($"\nТекущие ингредиенты бортика: {string.Join(", ", selectedIngredients.Select(i => i.Name))}");
                        Console.Write("Введите ID ингредиента для добавления (или 0 для завершения): ");
                        string input = Console.ReadLine();

                        if (input == "0")
                        {
                            addingIngredients = false;
                            continue;
                        }

                        if (Guid.TryParse(input, out Guid ingId))
                        {
                            var ingredient = _ingredientRepo.GetById(ingId);
                            if (ingredient != null)
                            {
                                if (!selectedIngredients.Any(i => i.Id == ingId))
                                {
                                    selectedIngredients.Add(ingredient);
                                    Console.WriteLine($"{ingredient.Name} добавлен в бортик");
                                }
                                else
                                {
                                    Console.WriteLine("Этот ингредиент уже добавлен");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ингредиент не найден");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Некорректный ID");
                        }
                    }
                }

                if (!selectedIngredients.Any())
                {
                    Console.WriteLine("\nБортик будет создан без ингредиентов (цена 0)");
                }

                var edge = new PizzaEdge(name, selectedIngredients);

                var pizzas = _pizzaRepo.GetAll().ToList();

                if (pizzas.Any())
                {
                    int configureChoice = ConsoleHelper.ShowMenu("Настроить совместимость бортика сейчас?",
                        "Да, настроить",
                        "Нет, настрою позже");

                    if (configureChoice == 1)
                    {
                        foreach (var pizza in pizzas)
                        {
                            Console.WriteLine($"\n{pizza.Name}");
                            int compatChoice = ConsoleHelper.ShowMenu("Разрешить бортик для этой пиццы?",
                                "Да, разрешить",
                                "Нет, запретить",
                                "Не указывать");

                            if (compatChoice == 1)
                            {
                                edge.AllowForPizza(pizza);
                            }
                            else if (compatChoice == 2)
                            {
                                edge.ExcludeForPizza(pizza);
                            }
                        }
                    }
                }

                _edgeRepo.Add(edge);

                ConsoleHelper.PrintEntity(edge, edge.ToString());
                Console.WriteLine($"\nБортик успешно добавлен!");
                Console.WriteLine($"  Цена бортика (сумма ингредиентов): {edge.Price}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        private void EditEdge()
        {
            ConsoleHelper.ClearWithHeader("РЕДАКТИРОВАНИЕ БОРТИКА");

            ShowAllEdges(false);

            if (!_edgeRepo.GetAll().Any())
            {
                Console.WriteLine("\nНет бортиков для редактирования");
                return;
            }

            Guid id = ConsoleHelper.GetGuid("Введите ID бортика для редактирования: ");

            var edge = _edgeRepo.GetById(id);
            if (edge == null)
            {
                Console.WriteLine("\nБортик не найден");
                return;
            }

            Console.WriteLine($"\nТекущие данные: {edge}");
            Console.WriteLine("(Оставьте поле пустым, чтобы оставить без изменений)\n");

            string newName = ConsoleHelper.GetString("Новое название: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_edgeRepo.GetAll().Any(e => e.Id != id && e.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"\nБортик с названием '{newName}' уже существует!");

                    int choice = ConsoleHelper.ShowMenu("Продолжить редактирование?",
                        "Да, изменить только состав",
                        "Нет, отменить редактирование");

                    if (choice == 2) return;
                }
                else
                {
                    edge.Name = newName;
                }
            }

            int ingredientsChoice = ConsoleHelper.ShowMenu("Управление ингредиентами бортика",
                "Добавить ингредиенты",
                "Удалить ингредиенты",
                "Пропустить");

            if (ingredientsChoice == 1)
            {
                var availableIngredients = _ingredientRepo.GetAll()
                    .Where(i => !edge.Ingredients.Any(ei => ei.Id == i.Id))
                    .ToList();

                if (availableIngredients.Any())
                {
                    Console.WriteLine("\nДоступные ингредиенты для добавления:");
                    foreach (var ing in availableIngredients)
                    {
                        ConsoleHelper.PrintEntity(ing, ing.ToString());
                    }

                    bool addingIngredients = true;
                    while (addingIngredients)
                    {
                        Console.WriteLine($"\nТекущие ингредиенты бортика: {string.Join(", ", edge.Ingredients.Select(i => i.Name))}");
                        Console.Write("Введите ID ингредиента для добавления (или 0 для завершения): ");
                        string input = Console.ReadLine();

                        if (input == "0")
                        {
                            addingIngredients = false;
                            continue;
                        }

                        if (Guid.TryParse(input, out Guid ingId))
                        {
                            var ingredient = _ingredientRepo.GetById(ingId);
                            if (ingredient != null && !edge.Ingredients.Any(i => i.Id == ingId))
                            {
                                edge.AddIngredient(ingredient);
                                Console.WriteLine($"{ingredient.Name} добавлен. Новая цена бортика: {edge.Price}");
                            }
                            else
                            {
                                Console.WriteLine("Ингредиент не найден или уже добавлен");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Некорректный ID");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("\nНет доступных ингредиентов для добавления");
                }
            }
            else if (ingredientsChoice == 2)
            {
                if (edge.Ingredients.Any())
                {
                    Console.WriteLine("\nТекущие ингредиенты бортика:");
                    foreach (var ing in edge.Ingredients)
                    {
                        ConsoleHelper.PrintEntity(ing, ing.ToString());
                    }

                    bool removingIngredients = true;
                    while (removingIngredients)
                    {
                        Console.Write("Введите ID ингредиента для удаления (или 0 для завершения): ");
                        string input = Console.ReadLine();

                        if (input == "0")
                        {
                            removingIngredients = false;
                            continue;
                        }

                        if (Guid.TryParse(input, out Guid ingId))
                        {
                            var ingredient = edge.Ingredients.FirstOrDefault(i => i.Id == ingId);
                            if (ingredient != null)
                            {
                                edge.RemoveIngredient(ingredient);
                                Console.WriteLine($"{ingredient.Name} удален. Новая цена бортика: {edge.Price}");
                            }
                            else
                            {
                                Console.WriteLine("Ингредиент не найден в бортике");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Некорректный ID");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("\nВ бортике нет ингредиентов для удаления");
                }
            }

            _edgeRepo.Update(edge);
            Console.WriteLine($"\nБортик обновлен: {edge}");
        }

        private void RemoveEdge()
        {
            ConsoleHelper.ClearWithHeader("УДАЛЕНИЕ БОРТИКА");

            ShowAllEdges(false);

            if (!_edgeRepo.GetAll().Any())
            {
                Console.WriteLine("\nНет бортиков для удаления");
                return;
            }

            Guid id = ConsoleHelper.GetGuid("Введите ID бортика для удаления: ");

            try
            {
                var edge = _edgeRepo.GetById(id);
                if (edge == null)
                {
                    Console.WriteLine("\nБортик не найден");
                    return;
                }

                _edgeRepo.Delete(id);
                Console.WriteLine($"\nБортик '{edge.Name}' успешно удален");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        private void ShowAllEdges(bool showHeader = true)
        {
            if (showHeader)
                ConsoleHelper.ClearWithHeader("СПИСОК БОРТИКОВ");

            var edges = _edgeRepo.GetAll().ToList();

            if (!edges.Any())
            {
                Console.WriteLine("Список бортиков пуст");
                return;
            }

            Console.WriteLine($"Всего бортиков: {edges.Count}\n");

            foreach (var edge in edges)
            {
                ConsoleHelper.PrintEntity(edge, edge.ToString());
                Console.WriteLine();
            }
        }

        private void ManageEdgeCompatibility()
        {
            ConsoleHelper.ClearWithHeader("УПРАВЛЕНИЕ СОВМЕСТИМОСТЬЮ БОРТИКОВ");

            ShowAllEdges(false);
            var edges = _edgeRepo.GetAll().ToList();

            if (!edges.Any())
            {
                Console.WriteLine("\nНет бортиков для настройки");
                return;
            }

            Console.WriteLine("\nВыберите бортик для настройки:");
            foreach (var edgePizza in edges)
            {
                ConsoleHelper.PrintEntity(edgePizza, edgePizza.ToString());
            }

            Guid edgeId = ConsoleHelper.GetGuid("Введите ID бортика: ");
            var edge = _edgeRepo.GetById(edgeId);

            if (edge == null)
            {
                Console.WriteLine("\nБортик не найден");
                return;
            }

            bool continueEditing = true;
            while (continueEditing)
            {
                ConsoleHelper.ClearWithHeader($"НАСТРОЙКА СОВМЕСТИМОСТИ: {edge.Name}");

                Console.WriteLine($"Текущие настройки бортика '{edge.Name}':\n");
                Console.WriteLine("Разрешён для пицц:");
                if (edge.AllowedPizzas.Any())
                {
                    foreach (var pizza in edge.AllowedPizzas)
                    {
                        Console.WriteLine($" {pizza.Name}");
                    }
                }
                else
                {
                    Console.WriteLine("  (нет явных разрешений)");
                }

                Console.WriteLine("\nЗапрещён для пицц:");
                if (edge.ExcludedPizzas.Any())
                {
                    foreach (var pizza in edge.ExcludedPizzas)
                    {
                        string used = edge.IsUsedInPizza(pizza) ? " [ИСПОЛЬЗУЕТСЯ СЕЙЧАС]" : "";
                        Console.WriteLine($"{pizza.Name}{used}");
                    }
                }
                else
                {
                    Console.WriteLine("  (нет запретов)");
                }

                int choice = ConsoleHelper.ShowMenu("Выберите действие",
                    "Настроить для конкретной пиццы",
                    "Показать все пиццы и их статусы",
                    "Завершить настройку");

                switch (choice)
                {
                    case 1:
                        ConfigureSinglePizza(edge);
                        break;
                    case 2:
                        ShowAllPizzasWithEdgeStatus(edge);
                        break;
                    case 3:
                        continueEditing = false;
                        break;
                    case 0:
                        continueEditing = false;
                        break;
                }
            }

            _edgeRepo.Update(edge);
            Console.WriteLine("\nНастройки совместимости сохранены");
        }

        private void ConfigureSinglePizza(PizzaEdge edge)
        {
            ConsoleHelper.ClearWithHeader($"НАСТРОЙКА ДЛЯ КОНКРЕТНОЙ ПИЦЦЫ");

            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                Console.WriteLine("Нет пицц для настройки");
                return;
            }

            Console.WriteLine("Доступные пиццы:");
            foreach (var pizza in pizzas)
            {
                string currentStatus = "не указано";
                if (edge.AllowedPizzas.Contains(pizza))
                    currentStatus = "разрешён";
                else if (edge.ExcludedPizzas.Contains(pizza))
                    currentStatus = "запрещён";

                string used = edge.IsUsedInPizza(pizza) ? " [ИСПОЛЬЗУЕТСЯ]" : "";
                ConsoleHelper.PrintEntity(pizza, $"{pizza.Name} - текущий статус: {currentStatus}{used}");
            }

            Guid pizzaId = ConsoleHelper.GetGuid("\nВведите ID пиццы для настройки: ");
            var selectedPizza = _pizzaRepo.GetById(pizzaId);

            if (selectedPizza == null)
            {
                Console.WriteLine("Пицца не найдена");
                return;
            }

            bool currentAllowed = edge.AllowedPizzas.Contains(selectedPizza);
            bool currentExcluded = edge.ExcludedPizzas.Contains(selectedPizza);
            bool isUsed = edge.IsUsedInPizza(selectedPizza);

            Console.WriteLine($"\nПицца: {selectedPizza.Name}");
            Console.WriteLine($"Текущий статус: {(currentAllowed ? "разрешён" : currentExcluded ? "запрещён" : "не указано")}");

            if (isUsed)
            {
                Console.WriteLine($"ВНИМАНИЕ: Этот бортик СЕЙЧАС ИСПОЛЬЗУЕТСЯ в пицце '{selectedPizza.Name}'!");
                Console.WriteLine("Если вы запретите бортик, он будет автоматически удалён из этой пиццы.");
            }

            int choice = ConsoleHelper.ShowMenu("Выберите новое состояние",
                "Разрешить бортик",
                "Запретить бортик",
                "Сбросить (убрать явное указание)");

            switch (choice)
            {
                case 1:
                    if (isUsed)
                    {
                        Console.WriteLine("Бортик уже используется в этой пицце, оставляем как есть");
                    }
                    edge.AllowForPizza(selectedPizza);
                    Console.WriteLine($"Бортик разрешён для пиццы '{selectedPizza.Name}'");
                    break;

                case 2:
                    if (isUsed)
                    {
                        int confirm = ConsoleHelper.ShowMenu("Бортик используется в этой пицце. Что делать?",
                            "Удалить бортик из пиццы и запретить",
                            "Отменить действие");

                        if (confirm == 1)
                        {
                            selectedPizza.Edge = null;
                            _pizzaRepo.Update(selectedPizza);
                            Console.WriteLine($"Бортик удалён из пиццы '{selectedPizza.Name}'");

                            edge.ExcludeForPizza(selectedPizza);
                            Console.WriteLine($"Бортик запрещён для пиццы '{selectedPizza.Name}'");
                        }
                    }
                    else
                    {
                        edge.ExcludeForPizza(selectedPizza);
                        Console.WriteLine($"Бортик запрещён для пиццы '{selectedPizza.Name}'");
                    }
                    break;

                case 3: 
                    if (edge.AllowedPizzas.Contains(selectedPizza))
                    {
                        var allowedList = new List<Pizza>(edge.AllowedPizzas);
                        allowedList.Remove(selectedPizza);

                        if (isUsed)
                        {
                            Console.WriteLine("Нельзя сбросить статус для используемого бортика");
                        }
                        else
                        {
                            if (edge.AllowedPizzas.Contains(selectedPizza))
                                edge.GetType().GetField("_allowedPizzas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                                    ?.SetValue(edge, new List<Pizza>(edge.AllowedPizzas.Where(p => p.Id != selectedPizza.Id)));

                            if (edge.ExcludedPizzas.Contains(selectedPizza))
                                edge.GetType().GetField("_excludedPizzas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                                    ?.SetValue(edge, new List<Pizza>(edge.ExcludedPizzas.Where(p => p.Id != selectedPizza.Id)));

                            Console.WriteLine($"Статус сброшен для пиццы '{selectedPizza.Name}'");
                        }
                    }
                    break;
            }
        }

        private void ShowAllPizzasWithEdgeStatus(PizzaEdge edge)
        {
            ConsoleHelper.ClearWithHeader($"СТАТУСЫ ДЛЯ ВСЕХ ПИЦЦ");

            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                Console.WriteLine("Нет пицц в системе");
                return;
            }

            Console.WriteLine($"Статусы совместимости для бортика '{edge.Name}':\n");

            foreach (var pizza in pizzas)
            {
                string status = "";

                if (edge.AllowedPizzas.Contains(pizza))
                {
                    status = "РАЗРЕШЁН";
                }
                else if (edge.ExcludedPizzas.Contains(pizza))
                {
                    status = "ЗАПРЕЩЁН";
                }
                else
                {
                    status = "НЕ ОПРЕДЕЛЕН";
                }

                string used = edge.IsUsedInPizza(pizza) ? " [ИСПОЛЬЗУЕТСЯ СЕЙЧАС]" : "";

                ConsoleHelper.PrintEntity(pizza, $"{pizza.Name}");
                Console.WriteLine($"  Статус: {status}{used}");
                Console.WriteLine();
            }
        }

        private void FilterEdges()
        {
            ConsoleHelper.ClearWithHeader("ФИЛЬТР БОРТИКОВ");

            Console.WriteLine("1. Показать бортики для конкретной пиццы");
            Console.WriteLine("2. Показать бортики, запрещенные для пиццы");
            Console.WriteLine("3. Показать все бортики");

            int choice = ConsoleHelper.GetInt("Выберите действие: ", 1, 3);

            var edges = _edgeRepo.GetAll().ToList();
            var pizzas = _pizzaRepo.GetAll().ToList();

            if (!pizzas.Any())
            {
                Console.WriteLine("Нет пицц для фильтрации");
                return;
            }

            if (choice == 1 || choice == 2)
            {
                Console.WriteLine("\nДоступные пиццы:");
                foreach (var pizza in pizzas)
                {
                    ConsoleHelper.PrintEntity(pizza, pizza.ToString());
                }

                Guid pizzaId = ConsoleHelper.GetGuid("Введите ID пиццы: ");
                var selectedPizza = _pizzaRepo.GetById(pizzaId);

                if (selectedPizza == null)
                {
                    Console.WriteLine("Пицца не найдена");
                    return;
                }

                if (choice == 1)
                {
                    var allowedEdges = edges.Where(e => e.CanBeUsedWithPizza(selectedPizza)).ToList();
                    Console.WriteLine($"\nБортики, доступные для пиццы '{selectedPizza.Name}':");
                    foreach (var edge in allowedEdges)
                    {
                        ConsoleHelper.PrintEntity(edge, edge.ToString());
                    }
                }
                else
                {
                    var excludedEdges = edges.Where(e => e.ExcludedPizzas.Contains(selectedPizza)).ToList();
                    Console.WriteLine($"\nБортики, запрещенные для пиццы '{selectedPizza.Name}':");
                    foreach (var edge in excludedEdges)
                    {
                        ConsoleHelper.PrintEntity(edge, edge.ToString());
                    }
                }
            }
            else
            {
                ShowAllEdges();
            }
        }

        private void ManagePizzas()
        {
            while (true)
            {
                ConsoleHelper.ClearWithHeader("УПРАВЛЕНИЕ ПИЦЦАМИ");

                int choice = ConsoleHelper.ShowMenu("Пиццы",
                    "Создать пиццу",
                    "Удалить пиццу",
                    "Редактировать пиццу",
                    "Показать все пиццы",
                    "Добавить ингредиент в пиццу",
                    "Удалить ингредиент из пиццы",
                    "Добавить бортик к пицце");

                switch (choice)
                {
                    case 1: 
                        CreatePizza(); 
                        break;
                    case 2: 
                        RemovePizza(); 
                        break;
                    case 3: 
                        EditPizza(); 
                        break;
                    case 4: 
                        ShowAllPizzas(); 
                        break;
                    case 5: 
                        AddIngredientToPizza(); 
                        break;
                    case 6: 
                        RemoveIngredientFromPizza(); 
                        break;
                    case 7: 
                        AddEdgeToPizza(); 
                        break;
                    case 0: return;
                }

                if (choice != 0) ConsoleHelper.WaitForKey();
            }
        }

        private void CreatePizza()
        {
            ConsoleHelper.ClearWithHeader("СОЗДАНИЕ ПИЦЦЫ");

            try
            {
                string name = ConsoleHelper.GetString("Введите название пиццы: ");

                if (_pizzaRepo.GetAll().Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"\n✗ Пицца с названием '{name}' уже существует!");
                    return;
                }

                ShowAllBases(false);
                var bases = _baseRepo.GetAll().ToList();

                if (!bases.Any())
                {
                    Console.WriteLine("\nСначала добавьте основы для пиццы!");
                    return;
                }

                Console.WriteLine("\nВыберите основу:");
                Guid baseId = ConsoleHelper.GetGuid("Введите ID основы: ");
                var selectedBase = _baseRepo.GetById(baseId);

                if (selectedBase == null)
                {
                    Console.WriteLine("Основа не найдена");
                    return;
                }

                var pizza = new Pizza(name, selectedBase);
                Console.WriteLine($"\nПицца с основой создана! Текущая цена: {pizza.Price}");

                int addIngredients = ConsoleHelper.ShowMenu("Добавить ингредиенты?",
                    "Да, добавить ингредиенты",
                    "Нет, оставить только основу");

                if (addIngredients == 1)
                {
                    ShowAllIngredients(false);
                    var ingredients = _ingredientRepo.GetAll().ToList();

                    if (!ingredients.Any())
                    {
                        Console.WriteLine("\nНет ингредиентов для добавления");
                    }
                    else
                    {
                        Console.WriteLine("\nДоступные ингредиенты (вводите ID для добавления, введите 0 для завершения):");
                        foreach (var ing in ingredients)
                        {
                            ConsoleHelper.PrintEntity(ing, ing.ToString());
                        }

                        bool addingIngredients = true;
                        while (addingIngredients)
                        {
                            Console.WriteLine($"\nТекущие ингредиенты: {string.Join(", ", pizza.Ingredients.Select(i => i.Name))}");
                            Console.Write("Введите ID ингредиента для добавления (или введите 0 для завершения): ");
                            string input = Console.ReadLine();

                            if (input == "0")
                            {
                                addingIngredients = false;
                                continue;
                            }

                            if (Guid.TryParse(input, out Guid ingId))
                            {
                                var ingredient = _ingredientRepo.GetById(ingId);
                                if (ingredient != null && !pizza.Ingredients.Any(i => i.Id == ingId))
                                {
                                    pizza.AddIngredient(ingredient);
                                    Console.WriteLine($"{ingredient.Name} добавлен");
                                }
                                else if (ingredient == null)
                                {
                                    Console.WriteLine("Ингредиент не найден");
                                }
                                else
                                {
                                    Console.WriteLine("Ингредиент уже добавлен");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Некорректный ID");
                            }
                        }
                    }
                }

                var edges = _edgeRepo.GetAll().ToList();
                if (edges.Any())
                {
                    int edgeChoice = ConsoleHelper.ShowMenu("Добавить бортик?",
                        "Да",
                        "Нет");

                    if (edgeChoice == 1)
                    {
                        ShowAllEdges(false);
                        Console.WriteLine("\nДоступные бортики:");
                        foreach (var edge in edges)
                        {
                            string compatible = edge.CanBeUsedWithPizza(pizza) ? "Можно" : "Нельзя";
                            ConsoleHelper.PrintEntity(edge, $"{edge} {compatible}");
                        }

                        Guid edgeId = ConsoleHelper.GetGuid("Выберите ID бортика: ");
                        var selectedEdge = _edgeRepo.GetById(edgeId);

                        if (selectedEdge != null && selectedEdge.CanBeUsedWithPizza(pizza))
                        {
                            pizza.Edge = selectedEdge;
                        }
                        else if (selectedEdge != null)
                        {
                            Console.WriteLine("\nЭтот бортик нельзя использовать с данной пиццей!");
                        }
                    }
                }

                _pizzaRepo.Add(pizza);
                ConsoleHelper.PrintEntity(pizza, pizza.ToString());
                Console.WriteLine($"\nПицца успешно создана!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        private void RemovePizza()
        {
            ConsoleHelper.ClearWithHeader("УДАЛЕНИЕ ПИЦЦЫ");

            ShowAllPizzas(false);

            if (!_pizzaRepo.GetAll().Any())
            {
                Console.WriteLine("\nНет пицц для удаления");
                return;
            }

            Guid id = ConsoleHelper.GetGuid("Введите ID пиццы для удаления: ");

            try
            {
                var pizza = _pizzaRepo.GetById(id);
                if (pizza == null)
                {
                    Console.WriteLine("\nПицца не найдена");
                    return;
                }

                _pizzaRepo.Delete(id);
                Console.WriteLine($"\nПицца '{pizza.Name}' удалена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        private void EditPizza()
        {
            ConsoleHelper.ClearWithHeader("РЕДАКТИРОВАНИЕ ПИЦЦЫ");

            ShowAllPizzas(false);

            if (!_pizzaRepo.GetAll().Any())
            {
                Console.WriteLine("\nНет пицц для редактирования");
                return;
            }

            Guid id = ConsoleHelper.GetGuid("Введите ID пиццы для редактирования: ");

            var pizza = _pizzaRepo.GetById(id);
            if (pizza == null)
            {
                Console.WriteLine("\nПицца не найдена");
                return;
            }

            Console.WriteLine($"\nТекущие данные: {pizza}");
            Console.WriteLine("(Оставьте поле пустым, чтобы оставить без изменений)\n");

            string newName = ConsoleHelper.GetString("Новое название: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_pizzaRepo.GetAll().Any(p => p.Id != id && p.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"\nПицца с названием '{newName}' уже существует!");

                    int choice = ConsoleHelper.ShowMenu("Продолжить редактирование?",
                        "Да, оставить старое название",
                        "Нет, отменить редактирование");

                    if (choice == 2) return;
                }
                else
                {
                    try
                    {
                        pizza.Name = newName;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nОшибка при изменении названия: {ex.Message}");
                        return;
                    }
                }
            }

            _pizzaRepo.Update(pizza);
            Console.WriteLine($"\nПицца обновлена: {pizza}");
        }

        private void ShowAllPizzas(bool showHeader = true)
        {
            if (showHeader)
                ConsoleHelper.ClearWithHeader("СПИСОК ПИЦЦ");

            var pizzas = _pizzaRepo.GetAll().ToList();

            if (!pizzas.Any())
            {
                Console.WriteLine("Список пицц пуст");
                return;
            }

            Console.WriteLine($"Всего пицц: {pizzas.Count}\n");

            foreach (var pizza in pizzas.OrderBy(p => p.Name))
            {
                ConsoleHelper.PrintEntity(pizza, pizza.ToString());
                Console.WriteLine($"  Основа: {pizza.Base.Name}");
                Console.WriteLine($"  Ингредиенты: {string.Join(", ", pizza.Ingredients.Select(i => i.Name))}");
                if (pizza.Edge != null)
                    Console.WriteLine($"  Бортик: {pizza.Edge.Name}");
                Console.WriteLine();
            }
        }

        private void AddIngredientToPizza()
        {
            ConsoleHelper.ClearWithHeader("ДОБАВЛЕНИЕ ИНГРЕДИЕНТА В ПИЦЦУ");

            ShowAllPizzas(false);
            var pizzas = _pizzaRepo.GetAll().ToList();

            if (!pizzas.Any())
            {
                Console.WriteLine("\nНет пицц для редактирования");
                return;
            }

            Guid pizzaId = ConsoleHelper.GetGuid("Введите ID пиццы: ");
            var pizza = _pizzaRepo.GetById(pizzaId);

            if (pizza == null)
            {
                Console.WriteLine("\nПицца не найдена");
                return;
            }

            ShowAllIngredients(false);
            var ingredients = _ingredientRepo.GetAll().ToList();

            if (!ingredients.Any())
            {
                Console.WriteLine("\nНет ингредиентов для добавления");
                return;
            }

            Console.WriteLine("\nДоступные ингредиенты:");
            foreach (var ingredientPizza in ingredients)
            {
                ConsoleHelper.PrintEntity(ingredientPizza, ingredientPizza.ToString());
            }

            Guid ingId = ConsoleHelper.GetGuid("Введите ID ингредиента для добавления: ");
            var ingredient = _ingredientRepo.GetById(ingId);

            if (ingredient == null)
            {
                Console.WriteLine("Ингредиент не найден");
                return;
            }

            pizza.AddIngredient(ingredient);
            _pizzaRepo.Update(pizza);

            Console.WriteLine($"\nИнгредиент '{ingredient.Name}' добавлен в пиццу '{pizza.Name}'");
            Console.WriteLine($"Новая цена пиццы: {pizza.Price}");
        }

        private void RemoveIngredientFromPizza()
        {
            ConsoleHelper.ClearWithHeader("УДАЛЕНИЕ ИНГРЕДИЕНТА ИЗ ПИЦЦЫ");

            ShowAllPizzas(false);
            var pizzas = _pizzaRepo.GetAll().ToList();

            if (!pizzas.Any())
            {
                Console.WriteLine("\nНет пицц для редактирования");
                return;
            }

            Guid pizzaId = ConsoleHelper.GetGuid("Введите ID пиццы: ");
            var pizza = _pizzaRepo.GetById(pizzaId);

            if (pizza == null)
            {
                Console.WriteLine("\nПицца не найдена");
                return;
            }

            if (!pizza.Ingredients.Any())
            {
                Console.WriteLine("\nВ этой пицце нет ингредиентов");
                return;
            }

            Console.WriteLine($"\nИнгредиенты пиццы '{pizza.Name}':");
            foreach (var ingredientPizza in pizza.Ingredients)
            {
                ConsoleHelper.PrintEntity(ingredientPizza, ingredientPizza.ToString());
            }

            Guid ingId = ConsoleHelper.GetGuid("Введите ID ингредиента для удаления: ");
            var ingredient = pizza.Ingredients.FirstOrDefault(i => i.Id == ingId);

            if (ingredient == null)
            {
                Console.WriteLine("Ингредиент не найден в пицце");
                return;
            }

            pizza.RemoveIngredient(ingredient);
            _pizzaRepo.Update(pizza);

            Console.WriteLine($"\nИнгредиент '{ingredient.Name}' удален из пиццы '{pizza.Name}'");
            Console.WriteLine($"Новая цена пиццы: {pizza.Price}");
        }

        private void AddEdgeToPizza()
        {
            ConsoleHelper.ClearWithHeader("ДОБАВЛЕНИЕ БОРТИКА К ПИЦЦЕ");

            ShowAllPizzas(false);
            var pizzas = _pizzaRepo.GetAll().ToList();

            if (!pizzas.Any())
            {
                Console.WriteLine("\nНет пицц для редактирования");
                return;
            }

            Guid pizzaId = ConsoleHelper.GetGuid("Введите ID пиццы: ");
            var pizza = _pizzaRepo.GetById(pizzaId);

            if (pizza == null)
            {
                Console.WriteLine("\nПицца не найдена");
                return;
            }

            ShowAllEdges(false);
            var edges = _edgeRepo.GetAll().ToList();

            if (!edges.Any())
            {
                Console.WriteLine("\nНет бортиков для добавления");
                return;
            }

            Console.WriteLine("\nДоступные бортики:");
            foreach (var edgePizza in edges)
            {
                string compatible = edgePizza.CanBeUsedWithPizza(pizza) ? "Можно" : "Нельзя";
                ConsoleHelper.PrintEntity(edgePizza, $"{edgePizza} {compatible}");
            }

            Guid edgeId = ConsoleHelper.GetGuid("Выберите ID бортика: ");
            var edge = _edgeRepo.GetById(edgeId);

            if (edge == null)
            {
                Console.WriteLine("Бортик не найден");
                return;
            }

            try
            {
                pizza.Edge = edge;
                _pizzaRepo.Update(pizza);
                Console.WriteLine($"\nБортик '{edge.Name}' добавлен к пицце '{pizza.Name}'");
                Console.WriteLine($"Новая цена пиццы: {pizza.Price}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        private void ManageOrders()
        {
            while (true)
            {
                ConsoleHelper.ClearWithHeader("УПРАВЛЕНИЕ ЗАКАЗАМИ");

                int choice = ConsoleHelper.ShowMenu("Заказы",
                    "Создать новый заказ",
                    "Просмотреть все заказы",
                    "Найти заказ по номеру",
                    "Показать заказы по статусу",
                    "Показать отложенные заказы",
                    "Изменить статус заказа",
                    "Отменить заказ");

                switch (choice)
                {
                    case 1: 
                        CreateOrder(); 
                        break;
                    case 2: 
                        ShowAllOrders(); 
                        break;
                    case 3: 
                        FindOrderByNumber(); 
                        break;
                    case 4: 
                        ShowOrdersByStatus(); 
                        break;
                    case 5: 
                        ShowScheduledOrders(); 
                        break;
                    case 6: 
                        ChangeOrderStatus(); 
                        break;
                    case 7: 
                        CancelOrder(); 
                        break;
                    case 0: 
                        return;
                }

                if (choice != 0) ConsoleHelper.WaitForKey();
            }
        }

        private void CreateOrder()
        {
            ConsoleHelper.ClearWithHeader("СОЗДАНИЕ НОВОГО ЗАКАЗА");

            string orderNumber = _orderRepo.GenerateOrderNumber();
            Console.WriteLine($"Номер заказа: {orderNumber}");

            var order = new Order(orderNumber);

            bool addingItems = true;
            while (addingItems)
            {
                ConsoleHelper.ClearWithHeader($"ЗАКАЗ #{orderNumber} - ДОБАВЛЕНИЕ ПОЗИЦИЙ");
                Console.WriteLine($"Текущая сумма заказа: {order.TotalPrice}\n");

                int choice = ConsoleHelper.ShowMenu("Выберите тип пиццы для добавления",
                    "Готовая пицца из меню",
                    "Собрать свою пиццу",
                    "Комбинированная пицца (половинки)",
                    "Завершить формирование заказа");

                switch (choice)
                {
                    case 1: 
                        AddExistingPizzaToOrder(order); 
                        break;
                    case 2: 
                        AddCustomPizzaToOrder(order); 
                        break;
                    case 3: 
                        AddCombinedPizzaToOrder(order); 
                        break;
                    case 4: 
                        addingItems = false; 
                        break;
                    case 0: 
                        return;
                }
            }

            int scheduleChoice = ConsoleHelper.ShowMenu("Тип заказа",
                "Обычный (сейчас)",
                "Отложенный (указать время)");

            if (scheduleChoice == 2)
            {
                Console.WriteLine("\nВведите дату и время отложенного заказа:");
                DateTime scheduledTime = GetFutureDateTime();
                try
                {
                    order.Schedule(scheduledTime);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nОшибка: {ex.Message}");
                }
            }

            _orderRepo.Add(order);
            Console.WriteLine($"\nЗаказ #{orderNumber} успешно создан!");
            Console.WriteLine($"Итоговая сумма: {order.TotalPrice}");

            Console.WriteLine("\nСостав заказа:");
            foreach (var item in order.Items)
            {
                Console.WriteLine($"{item}");
            }
        }

        private void AddExistingPizzaToOrder(Order order)
        {
            ConsoleHelper.ClearWithHeader("ДОБАВЛЕНИЕ ГОТОВОЙ ПИЦЦЫ");

            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                Console.WriteLine("Нет готовых пицц в меню");
                ConsoleHelper.WaitForKey();
                return;
            }

            Console.WriteLine("Доступные пиццы:");
            foreach (var pizza in pizzas)
            {
                ConsoleHelper.PrintEntity(pizza, pizza.ToString());
                Console.WriteLine($"   Ингредиенты: {string.Join(", ", pizza.Ingredients.Select(ing => ing.Name))}");
            }

            Guid pizzaId = ConsoleHelper.GetGuid("\nВведите ID пиццы: ");
            var selectedPizza = _pizzaRepo.GetById(pizzaId);

            if (selectedPizza == null)
            {
                Console.WriteLine("Пицца не найдена");
                return;
            }

            Console.WriteLine("\nВыберите размер пиццы:");
            foreach (PizzaSize size in Enum.GetValues(typeof(PizzaSize)))
            {
                Console.WriteLine($"{(int)size}. {size.GetName()} (x{size.GetPriceMultiplier():F1})");
            }

            int sizeChoice = ConsoleHelper.GetInt("Размер: ", 1, 3);
            PizzaSize selectedSize = (PizzaSize)sizeChoice;

            var doubledIngredients = new List<Ingredient>();
            foreach (var ingredient in selectedPizza.Ingredients)
            {
                doubledIngredients.Add(ingredient);
                doubledIngredients.Add(ingredient);
            }

            var pizzaForOrder = new CustomPizza(
                selectedPizza.Name,
                selectedPizza.Base,
                selectedSize,
                doubledIngredients
            );

            Console.WriteLine($"\nБазовая цена пиццы: {selectedPizza.Price}");
            Console.WriteLine($"Цена с учетом размера {selectedSize.GetName()}: {pizzaForOrder.Price}");

            var edges = _edgeRepo.GetAll().ToList();
            if (edges.Any())
            {
                int edgeChoice = ConsoleHelper.ShowMenu("Добавить бортик?",
                    "Да",
                    "Нет");

                if (edgeChoice == 1)
                {
                    Console.WriteLine("\nДоступные бортики:");

                    foreach (var edge in edges)
                    {
                        string compatible = edge.CanBeUsedWithPizza(selectedPizza) ? "можно" : "нельзя";
                        string ingredients = edge.Ingredients.Any()
                            ? $" (ингредиенты: {string.Join(", ", edge.Ingredients.Select(i => i.Name))})"
                            : "";
                        ConsoleHelper.PrintEntity(edge, $"{edge.Name} - {edge.Price}{ingredients} {compatible}");
                    }

                    Guid edgeId = ConsoleHelper.GetGuid("Выберите ID бортика: ");
                    var selectedEdge = _edgeRepo.GetById(edgeId);

                    if (selectedEdge != null)
                    {
                        if (selectedEdge.CanBeUsedWithPizza(selectedPizza))
                        {
                            pizzaForOrder.Edge = selectedEdge;
                            Console.WriteLine($"Цена с бортиком: {pizzaForOrder.Price}");
                            Console.WriteLine($"Состав бортика: {string.Join(", ", selectedEdge.Ingredients.Select(i => i.Name))}");
                        }
                        else
                        {
                            Console.WriteLine("Этот бортик нельзя использовать с данной пиццей!");
                        }
                    }
                }
            }

            order.AddItem(pizzaForOrder);
            Console.WriteLine($"\nПицца добавлена в заказ!");
            Console.WriteLine($"  {pizzaForOrder}");
        }

        private void AddCustomPizzaToOrder(Order order)
        {
            ConsoleHelper.ClearWithHeader("СОЗДАНИЕ СВОЕЙ ПИЦЦЫ");

            string name = ConsoleHelper.GetString("Введите название пиццы: ");

            var bases = _baseRepo.GetAll().ToList();
            if (!bases.Any())
            {
                Console.WriteLine("Сначала добавьте основы для пиццы!");
                return;
            }

            Console.WriteLine("\nДоступные основы:");
            foreach (var b in bases)
            {
                ConsoleHelper.PrintEntity(b, b.ToString());
            }

            Guid baseId = ConsoleHelper.GetGuid("Выберите ID основы: ");
            var selectedBase = _baseRepo.GetById(baseId);

            if (selectedBase == null)
            {
                Console.WriteLine("Основа не найдена");
                return;
            }

            Console.WriteLine("\nВыберите размер пиццы:");
            foreach (PizzaSize size in Enum.GetValues(typeof(PizzaSize)))
            {
                Console.WriteLine($"{(int)size}. {size.GetName()} (x{size.GetPriceMultiplier():F1})");
            }

            int sizeChoice = ConsoleHelper.GetInt("Размер: ", 1, 3);
            PizzaSize selectedSize = (PizzaSize)sizeChoice;

            var pizza = new CustomPizza(name, selectedBase, selectedSize, new List<Ingredient>());

            Console.WriteLine($"\n✓ Пицца создана! Базовая цена основы: {selectedBase.Price}");
            Console.WriteLine($"  Цена с учетом размера {selectedSize.GetName()}: {pizza.Price}");

            var ingredients = _ingredientRepo.GetAll().ToList();
            if (ingredients.Any())
            {
                int addIngredientsChoice = ConsoleHelper.ShowMenu("Добавить ингредиенты?",
                    "Да, добавить ингредиенты",
                    "Нет, оставить только основу");

                if (addIngredientsChoice == 1)
                {
                    Console.WriteLine("\nДоступные ингредиенты (вводите ID для добавления, 0 для завершения):");
                    foreach (var ing in ingredients)
                    {
                        ConsoleHelper.PrintEntity(ing, ing.ToString());
                    }

                    bool addingIngredients = true;
                    while (addingIngredients)
                    {
                        Console.WriteLine($"\nТекущие ингредиенты: {string.Join(", ", pizza.Ingredients.Select(i => i.Name))}");
                        Console.WriteLine($"Текущая цена: {pizza.Price}");
                        Console.Write("Введите ID ингредиента для добавления (или 0 для завершения): ");
                        string input = Console.ReadLine();

                        if (input == "0")
                        {
                            addingIngredients = false;
                            continue;
                        }

                        if (Guid.TryParse(input, out Guid ingId))
                        {
                            var ingredient = _ingredientRepo.GetById(ingId);
                            if (ingredient != null)
                            {
                                if (!pizza.Ingredients.Any(i => i.Id == ingId))
                                {
                                    pizza.AddIngredient(ingredient);
                                    float priceBefore = pizza.Price - (ingredient.Price * selectedSize.GetPriceMultiplier());
                                    Console.WriteLine($"{ingredient.Name} добавлен. Цена ингредиента с учетом размера: {ingredient.Price * selectedSize.GetPriceMultiplier()}");
                                    Console.WriteLine($"  Новая цена пиццы: {pizza.Price}");
                                }
                                else
                                {
                                    Console.WriteLine("Этот ингредиент уже добавлен");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ингредиент не найден");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Некорректный ID");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("\nВ системе нет ингредиентов. Пицца будет только с основой.");
            }

            var edges = _edgeRepo.GetAll().ToList();
            if (edges.Any())
            {
                int edgeChoice = ConsoleHelper.ShowMenu("Добавить бортик?",
                    "Да",
                    "Нет");

                if (edgeChoice == 1)
                {
                    Console.WriteLine("\nДоступные бортики:");

                    var compatibleEdges = new List<PizzaEdge>();
                    foreach (var edge in edges)
                    {
                        if (edge.CanBeUsedWithPizza(ConvertToPizza(pizza)))
                        {
                            compatibleEdges.Add(edge);
                            ConsoleHelper.PrintEntity(edge, $"можно {edge}");
                        }
                        else
                        {
                            ConsoleHelper.PrintEntity(edge, $"нельзя {edge} (несовместим)");
                        }
                    }

                    if (!compatibleEdges.Any())
                    {
                        Console.WriteLine("\nНет совместимых бортиков для этой пиццы!");
                        return;
                    }

                    Guid edgeId = ConsoleHelper.GetGuid("Выберите ID бортика: ");
                    var selectedEdge = _edgeRepo.GetById(edgeId);

                    if (selectedEdge != null)
                    {
                        if (selectedEdge.CanBeUsedWithPizza(ConvertToPizza(pizza)))
                        {
                            pizza.Edge = selectedEdge;
                            Console.WriteLine($"Бортик добавлен. Цена бортика с учетом размера: {selectedEdge.Price * selectedSize.GetPriceMultiplier()}");
                            Console.WriteLine($"  Новая цена пиццы: {pizza.Price}");
                        }
                        else
                        {
                            Console.WriteLine("Этот бортик нельзя использовать с данной пиццей!");
                        }
                    }
                }
            }

            order.AddItem(pizza);
            Console.WriteLine($"\nСвоя пицца добавлена в заказ!");
            Console.WriteLine($"  {pizza}");
        }

        private Pizza ConvertToPizza(CustomPizza customPizza)
        {
            var tempPizza = new Pizza(
                customPizza.Name,
                customPizza.Base,
                customPizza.Ingredients
            );
            return tempPizza;
        }

        private void AddCombinedPizzaToOrder(Order order)
        {
            ConsoleHelper.ClearWithHeader("СОЗДАНИЕ КОМБИНИРОВАННОЙ ПИЦЦЫ");

            string name = ConsoleHelper.GetString("Введите название комбинированной пиццы: ");

            var bases = _baseRepo.GetAll().ToList();
            if (!bases.Any())
            {
                Console.WriteLine("Сначала добавьте основы для пиццы!");
                return;
            }

            Console.WriteLine("\nДоступные основы:");
            foreach (var b in bases)
            {
                ConsoleHelper.PrintEntity(b, b.ToString());
            }

            Guid baseId = ConsoleHelper.GetGuid("Выберите ID основы: ");
            var selectedBase = _baseRepo.GetById(baseId);

            if (selectedBase == null)
            {
                Console.WriteLine("Основа не найдена");
                return;
            }

            Console.WriteLine("\nВыберите размер пиццы:");
            foreach (PizzaSize size in Enum.GetValues(typeof(PizzaSize)))
            {
                Console.WriteLine($"{(int)size}. {size.GetName()} (x{size.GetPriceMultiplier():F1})");
            }

            int sizeChoice = ConsoleHelper.GetInt("Размер: ", 1, 3);
            PizzaSize selectedSize = (PizzaSize)sizeChoice;

            var combinedPizza = new CombinedPizza(name, selectedBase, selectedSize);

            var pizzas = _pizzaRepo.GetAll().ToList();
            if (pizzas.Count < 2)
            {
                Console.WriteLine("Нужно минимум 2 пиццы для комбинации!");
                return;
            }

            Console.WriteLine("\nДоступные пиццы:");
            foreach (var pizza in pizzas)
            {
                ConsoleHelper.PrintEntity(pizza, $"{pizza.Name} - {pizza.Price}");
            }

            double totalPercentage = 0;
            while (totalPercentage < 100)
            {
                Console.WriteLine($"\nОсталось распределить: {100 - totalPercentage}%");

                Guid pizzaId = ConsoleHelper.GetGuid("Введите ID пиццы (или 0 для завершения): ");
                if (pizzaId == Guid.Empty) break;

                var selectedPizza = _pizzaRepo.GetById(pizzaId);
                if (selectedPizza == null)
                {
                    Console.WriteLine("Пицца не найдена");
                    continue;
                }

                double maxPercentage = 100 - totalPercentage;
                double percentage = ConsoleHelper.GetDouble(
                    $"Введите процент для {selectedPizza.Name} (макс. {maxPercentage}%): ",
                    1, maxPercentage);

                try
                {
                    combinedPizza.AddPizzaPart(selectedPizza, percentage);
                    totalPercentage += percentage;
                    Console.WriteLine($"Добавлено! Текущая сумма: {totalPercentage}%");
                    Console.WriteLine($"Текущая цена с учетом размера: {combinedPizza.Price}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"✗ Ошибка: {ex.Message}");
                }
            }

            if (totalPercentage != 100)
            {
                Console.WriteLine($"\nСумма процентов ({totalPercentage}%) не равна 100%");
                int confirm = ConsoleHelper.ShowMenu("Продолжить?",
                    "Да, создать с текущими процентами",
                    "Нет, изменить состав");

                if (confirm == 2) return;
            }

            var edges = _edgeRepo.GetAll().ToList();
            if (edges.Any())
            {
                int edgeChoice = ConsoleHelper.ShowMenu("Добавить бортик?",
                    "Да",
                    "Нет");

                if (edgeChoice == 1)
                {
                    Console.WriteLine("\nДоступные бортики:");
                    foreach (var edge in edges)
                    {
                        ConsoleHelper.PrintEntity(edge, edge.ToString());
                    }

                    Guid edgeId = ConsoleHelper.GetGuid("Выберите ID бортика: ");
                    var selectedEdge = _edgeRepo.GetById(edgeId);

                    if (selectedEdge != null)
                    {
                        combinedPizza.Edge = selectedEdge;
                        Console.WriteLine($"Цена с бортиком: {combinedPizza.Price}");
                    }
                }
            }

            order.AddItem(combinedPizza);
            Console.WriteLine($"\nКомбинированная пицца добавлена в заказ!");
            Console.WriteLine($"  {combinedPizza}");
        }

        private void ShowAllOrders()
        {
            ConsoleHelper.ClearWithHeader("ВСЕ ЗАКАЗЫ");

            var orders = _orderRepo.GetAll().OrderByDescending(o => o.OrderTime).ToList();

            if (!orders.Any())
            {
                Console.WriteLine("Заказов пока нет");
                return;
            }

            Console.WriteLine($"Всего заказов: {orders.Count}\n");

            foreach (var order in orders)
            {
                Console.WriteLine(order);
                Console.WriteLine("  Состав заказа:");
                foreach (var item in order.Items)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine();
            }

            Console.WriteLine("СТАТИСТИКА");
            Console.WriteLine($"Общая выручка: {orders.Sum(o => o.TotalPrice)}");
            Console.WriteLine($"Средний чек: {orders.Average(o => o.TotalPrice):F2}");
            Console.WriteLine($"Выполнено заказов: {orders.Count(o => o.Status == OrderStatus.Completed)}");
            Console.WriteLine($"Отменено заказов: {orders.Count(o => o.Status == OrderStatus.Cancelled)}");
        }

        private void FindOrderByNumber()
        {
            ConsoleHelper.ClearWithHeader("ПОИСК ЗАКАЗА");

            var allOrders = _orderRepo.GetAll().OrderByDescending(o => o.OrderTime).ToList();

            if (!allOrders.Any())
            {
                Console.WriteLine("Заказов пока нет");
                return;
            }

            Console.WriteLine("ДОСТУПНЫЕ ЗАКАЗЫ\n");
            foreach (var orderPizza in allOrders)
            {
                Console.WriteLine($"{orderPizza.OrderNumber} - {orderPizza.OrderTime:g} - {orderPizza.Status.GetName()} - {orderPizza.TotalPrice}");
            }

            string orderNumber = ConsoleHelper.GetString("Введите номер заказа (например, ORD-1001): ");

            var order = _orderRepo.GetAll().FirstOrDefault(o => o.OrderNumber.Equals(orderNumber, StringComparison.OrdinalIgnoreCase));

            if (order == null)
            {
                Console.WriteLine($"\nЗаказ с номером {orderNumber} не найден");
                return;
            }

            Console.WriteLine($"\n{order}");
            Console.WriteLine("\nСостав заказа:");
            foreach (var item in order.Items)
            {
                Console.WriteLine($"{item}");
            }
        }

        private void ShowOrdersByStatus()
        {
            ConsoleHelper.ClearWithHeader("ЗАКАЗЫ ПО СТАТУСУ");

            Console.WriteLine("Выберите статус:");
            foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
            {
                Console.WriteLine($"{(int)status}. {status.GetName()}");
            }

            int statusChoice = ConsoleHelper.GetInt("Статус: ", 1, 4);
            OrderStatus selectedStatus = (OrderStatus)statusChoice;

            var orders = _orderRepo.GetOrdersByStatus(selectedStatus).ToList();

            if (!orders.Any())
            {
                Console.WriteLine($"\nНет заказов со статусом '{selectedStatus.GetName()}'");
                return;
            }

            Console.WriteLine($"\nЗАКАЗЫ СО СТАТУСОМ '{selectedStatus.GetName()}'\n");
            foreach (var order in orders)
            {
                Console.WriteLine($"{order.OrderNumber} от {order.OrderTime:g} - {order.TotalPrice}");
            }
        }

        private void ShowScheduledOrders()
        {
            ConsoleHelper.ClearWithHeader("ОТЛОЖЕННЫЕ ЗАКАЗЫ");

            var orders = _orderRepo.GetScheduledOrders()
                .OrderBy(o => o.ScheduledTime)
                .ToList();

            if (!orders.Any())
            {
                Console.WriteLine("Нет отложенных заказов");
                return;
            }

            Console.WriteLine("Будущие отложенные заказы:\n");
            foreach (var order in orders)
            {
                Console.WriteLine($"{order.OrderNumber} - {order.ScheduledTime:g}");
                Console.WriteLine($"  Сумма: {order.TotalPrice}");
            }
        }

        private void ChangeOrderStatus()
        {
            ConsoleHelper.ClearWithHeader("ИЗМЕНЕНИЕ СТАТУСА ЗАКАЗА");

            var allOrders = _orderRepo.GetAll().OrderByDescending(o => o.OrderTime).ToList();

            if (!allOrders.Any())
            {
                Console.WriteLine("Заказов пока нет");
                return;
            }

            Console.WriteLine("ТЕКУЩИЕ ЗАКАЗЫ\n");
            foreach (var orderPizza in allOrders)
            {
                Console.WriteLine($"{orderPizza.OrderNumber} от {orderPizza.OrderTime:g}");
                Console.WriteLine($"  Статус: {orderPizza.Status.GetName()}");
                Console.WriteLine($"  Сумма: {orderPizza.TotalPrice}");
                Console.WriteLine($"  Позиций: {orderPizza.Items.Count}");
                Console.WriteLine($"  ID: {orderPizza.Id}");
                Console.WriteLine();
            }

            string orderNumber = ConsoleHelper.GetString("Введите номер заказа для изменения статуса: ");

            var order = _orderRepo.GetAll().FirstOrDefault(o => o.OrderNumber.Equals(orderNumber, StringComparison.OrdinalIgnoreCase));

            if (order == null)
            {
                Console.WriteLine($"\nЗаказ с номером {orderNumber} не найден");
                return;
            }

            Console.WriteLine($"\nТекущий статус: {order.Status.GetName()}");
            Console.WriteLine($"Детали заказа:");
            Console.WriteLine(order);

            Console.WriteLine("\nВыберите новый статус:");
            var availableStatuses = Enum.GetValues(typeof(OrderStatus))
                .Cast<OrderStatus>()
                .Where(s => s != order.Status)
                .ToList();

            for (int i = 0; i < availableStatuses.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableStatuses[i].GetName()}");
            }

            int statusChoice = ConsoleHelper.GetInt("Новый статус: ", 1, availableStatuses.Count);
            OrderStatus newStatus = availableStatuses[statusChoice - 1];

            switch (newStatus)
            {
                case OrderStatus.Completed:
                    order.Complete();
                    break;
                case OrderStatus.Cancelled:
                    order.Cancel();
                    break;
                default:
                    var field = typeof(Order).GetField("_status", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    field?.SetValue(order, newStatus);

                    Console.WriteLine($"\nСТАТУС ЗАКАЗА #{order.OrderNumber} ИЗМЕНЕН");
                    Console.WriteLine(order);
                    Console.WriteLine("Состав заказа:");
                    foreach (var item in order.Items)
                    {
                        Console.WriteLine($"  • {item}");
                    }
                    break;
            }

            _orderRepo.Update(order);
        }

        private void CancelOrder()
        {
            ConsoleHelper.ClearWithHeader("ОТМЕНА ЗАКАЗА");

            var allOrders = _orderRepo.GetAll().OrderByDescending(o => o.OrderTime).ToList();

            if (!allOrders.Any())
            {
                Console.WriteLine("Заказов пока нет");
                return;
            }

            Console.WriteLine("ТЕКУЩИЕ ЗАКАЗЫ\n");
            foreach (var orderPizza in allOrders)
            {
                Console.WriteLine($"{orderPizza.OrderNumber} от {orderPizza.OrderTime:g}");
                Console.WriteLine($"  Статус: {orderPizza.Status.GetName()}");
                Console.WriteLine($"  Сумма: {orderPizza.TotalPrice}");
                Console.WriteLine($"  Позиций: {orderPizza.Items.Count}");
                Console.WriteLine($"  ID: {orderPizza.Id}");
                Console.WriteLine();
            }

            string orderNumber = ConsoleHelper.GetString("Введите номер заказа для отмены: ");

            var order = _orderRepo.GetAll().FirstOrDefault(o => o.OrderNumber.Equals(orderNumber, StringComparison.OrdinalIgnoreCase));

            if (order == null)
            {
                Console.WriteLine($"\nЗаказ с номером {orderNumber} не найден");
                return;
            }

            Console.WriteLine($"\n{order}");

            int confirm = ConsoleHelper.ShowMenu("Подтвердите отмену заказа",
                "Да, отменить заказ",
                "Нет, оставить");

            if (confirm == 1)
            {
                order.Cancel();
                _orderRepo.Update(order);
            }
        }

        private DateTime GetFutureDateTime()
        {
            while (true)
            {
                Console.Write("Введите дату (ГГГГ-ММ-ДД): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
                {
                    Console.WriteLine("Неверный формат даты");
                    continue;
                }

                Console.Write("Введите время (ЧЧ:ММ): ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan time))
                {
                    Console.WriteLine("Неверный формат времени");
                    continue;
                }

                DateTime dateTime = date.Date.Add(time);

                if (dateTime < DateTime.Now)
                {
                    Console.WriteLine("Дата и время не могут быть в прошлом");
                    continue;
                }

                return dateTime;
            }
        }
    }
}
*/