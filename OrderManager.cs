namespace PizzaConstructor
{
    public class OrderManager
    {
        private readonly OrderRepository _orderRepo;
        private readonly Repository<Pizza> _pizzaRepo;
        private readonly Repository<PizzaBase> _baseRepo;
        private readonly Repository<Ingredient> _ingredientRepo;
        private readonly Repository<PizzaEdge> _edgeRepo;
        private readonly UserInterface _ui;

        public OrderManager(
            OrderRepository orderRepo,
            Repository<Pizza> pizzaRepo,
            Repository<PizzaBase> baseRepo,
            Repository<Ingredient> ingredientRepo,
            Repository<PizzaEdge> edgeRepo,
            UserInterface ui)
        {
            _orderRepo = orderRepo;
            _pizzaRepo = pizzaRepo;
            _baseRepo = baseRepo;
            _ingredientRepo = ingredientRepo;
            _edgeRepo = edgeRepo;
            _ui = ui;
        }

        public void ManageOrders()
        {
            while (true)
            {
                _ui.Clear();
                _ui.ShowHeader("УПРАВЛЕНИЕ ЗАКАЗАМИ");
                int choice = _ui.ShowMenu("Заказы",
                    "Создать новый заказ",
                    "Просмотреть все заказы",
                    "Найти заказ по номеру",
                    "Показать заказы по статусу",
                    "Показать отложенные заказы",
                    "Изменить статус заказа",
                    "Отменить заказ");
                switch (choice)
                {
                    case 1: CreateOrder(); break;
                    case 2: ShowAllOrders(); break;
                    case 3: FindOrderByNumber(); break;
                    case 4: ShowOrdersByStatus(); break;
                    case 5: ShowScheduledOrders(); break;
                    case 6: ChangeOrderStatus(); break;
                    case 7: CancelOrder(); break;
                    case 0: return;
                }
                if (choice != 0) _ui.WaitForKey();
            }
        }

        private void CreateOrder()
        {
            _ui.Clear();
            _ui.ShowHeader("СОЗДАНИЕ НОВОГО ЗАКАЗА");
            string orderNumber = _orderRepo.GenerateOrderNumber();
            _ui.PrintMessage($"Номер заказа: {orderNumber}");
            var order = new Order(orderNumber);

            int guestCount = _ui.GetInt("Сколько гостей в заказе? ", 1, 10);
            for (int i = 1; i <= guestCount; i++)
            {
                string name = _ui.GetString($"Введите имя гостя {i}: ");
                order.AddGuest(new Guest(name));
            }

            bool addingItems = true;
            while (addingItems)
            {
                _ui.Clear();
                _ui.ShowHeader($"ЗАКАЗ #{orderNumber} - ДОБАВЛЕНИЕ ПОЗИЦИЙ");
                _ui.PrintMessage($"Текущая сумма заказа: {order.TotalPrice}\n");

                int choice = _ui.ShowMenu("Выберите тип пиццы для добавления",
                    "Готовая пицца из меню",
                    "Собрать свою пиццу",
                    "Комбинированная пицца (половинки)",
                    "Собрать покусочную пиццу",
                    "Завершить формирование заказа");

                switch (choice)
                {
                    case 1: AddExistingPizzaToOrder(order); break;
                    case 2: AddCustomPizzaToOrder(order); break;
                    case 3: AddCombinedPizzaToOrder(order); break;
                    case 4: AddSlicedPizzaToOrder(order); break;
                    case 5: addingItems = false; break;
                    case 0: return;
                }
            }

            int scheduleChoice = _ui.ShowMenu("Тип заказа", "Обычный (сейчас)", "Отложенный (указать время)");
            if (scheduleChoice == 2)
            {
                DateTime scheduledTime = _ui.GetFutureDateTime();
                try { order.Schedule(scheduledTime); }
                catch (Exception ex) { _ui.PrintError(ex.Message); }
            }

            _orderRepo.Add(order);
            _ui.PrintSuccess($"Заказ #{orderNumber} создан! Итоговая сумма: {order.TotalPrice}");
            _ui.PrintMessage("Состав заказа:");
            foreach (var item in order.Items)
                _ui.PrintMessage($"  {item.Pizza}");
        }

        private void AddExistingPizzaToOrder(Order order)
        {
            _ui.Clear();
            _ui.ShowHeader("ДОБАВЛЕНИЕ ГОТОВОЙ ПИЦЦЫ");
            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                _ui.PrintMessage("Нет готовых пицц в меню");
                _ui.WaitForKey();
                return;
            }
            _ui.PrintMessage("Доступные пиццы:");
            foreach (var pizza in pizzas)
            {
                _ui.PrintEntity(pizza, pizza.ToString());
                _ui.PrintMessage($"   Ингредиенты: {string.Join(", ", pizza.Ingredients.Select(ing => ing.Name))}");
            }
            Guid pizzaId = _ui.GetGuid("\nВведите ID пиццы: ");
            var selectedPizza = _pizzaRepo.GetById(pizzaId);
            if (selectedPizza == null)
            {
                _ui.PrintError("Пицца не найдена");
                return;
            }

            _ui.PrintMessage("\nВыберите размер пиццы:");
            foreach (PizzaSize size in Enum.GetValues(typeof(PizzaSize)))
                _ui.PrintMessage($"{(int)size}. {size.GetName()} (x{size.GetPriceMultiplier():F1})");
            int sizeChoice = _ui.GetInt("Размер: ", 1, 3);
            PizzaSize selectedSize = (PizzaSize)sizeChoice;

            var doubledIngredients = new List<Ingredient>();
            foreach (var ingredient in selectedPizza.Ingredients)
            {
                doubledIngredients.Add(ingredient);
                doubledIngredients.Add(ingredient);
            }

            var pizzaForOrder = new CustomPizza(selectedPizza.Name, selectedPizza.Base, selectedSize, doubledIngredients);
            _ui.PrintMessage($"\nБазовая цена пиццы: {selectedPizza.Price}");
            _ui.PrintMessage($"Цена с учетом размера {selectedSize.GetName()}: {pizzaForOrder.Price}");

            var edges = _edgeRepo.GetAll().ToList();
            if (edges.Any())
            {
                int edgeChoice = _ui.ShowMenu("Добавить бортик?", "Да", "Нет");
                if (edgeChoice == 1)
                {
                    _ui.PrintMessage("\nДоступные бортики:");
                    foreach (var edge in edges)
                    {
                        string compatible = edge.CanBeUsedWithPizza(selectedPizza) ? "можно" : "нельзя";
                        string ingredients = edge.Ingredients.Any()
                            ? $" (ингредиенты: {string.Join(", ", edge.Ingredients.Select(i => i.Name))})"
                            : "";
                        _ui.PrintEntity(edge, $"{edge.Name} - {edge.Price}{ingredients} {compatible}");
                    }
                    Guid edgeId = _ui.GetGuid("Выберите ID бортика: ");
                    var selectedEdge = _edgeRepo.GetById(edgeId);
                    if (selectedEdge != null)
                    {
                        if (selectedEdge.CanBeUsedWithPizza(selectedPizza))
                        {
                            pizzaForOrder.Edge = selectedEdge;
                            _ui.PrintMessage($"Цена с бортиком: {pizzaForOrder.Price}");
                            _ui.PrintMessage($"Состав бортика: {string.Join(", ", selectedEdge.Ingredients.Select(i => i.Name))}");
                        }
                        else
                            _ui.PrintMessage("Этот бортик нельзя использовать с данной пиццей!");
                    }
                }
            }

            var guests = order.Guests.ToList();
            List<Guest> selectedGuests;
            if (guests.Count == 1)
                selectedGuests = guests;
            else
                selectedGuests = _ui.ChooseMultipleGuests(guests, "Кому предназначена эта пицца? (номера через запятую или all) ");

            var orderItem = new OrderItem { Pizza = pizzaForOrder };
            if (selectedGuests.Count == 0) selectedGuests = guests;
            if (selectedGuests.Count == 1)
                orderItem.Allocations.Add(new OrderItemAllocation { Guest = selectedGuests[0], Amount = pizzaForOrder.Price });
            else
            {
                decimal total = pizzaForOrder.Price;
                decimal share = Math.Round(total / selectedGuests.Count, 2);
                decimal allocated = 0;
                for (int i = 0; i < selectedGuests.Count; i++)
                {
                    decimal amount = (i == selectedGuests.Count - 1) ? total - allocated : share;
                    orderItem.Allocations.Add(new OrderItemAllocation { Guest = selectedGuests[i], Amount = amount });
                    allocated += amount;
                }
            }
            order.AddItem(orderItem);
            _ui.PrintSuccess($"Пицца добавлена в заказ!");
            _ui.PrintMessage($"  {pizzaForOrder}");
        }

        private void AddCustomPizzaToOrder(Order order)
        {
            _ui.Clear();
            _ui.ShowHeader("СОЗДАНИЕ СВОЕЙ ПИЦЦЫ");
            string name = _ui.GetString("Введите название пиццы: ");
            var bases = _baseRepo.GetAll().ToList();
            if (!bases.Any())
            {
                _ui.PrintError("Сначала добавьте основы для пиццы!");
                return;
            }
            _ui.PrintMessage("\nДоступные основы:");
            foreach (var b in bases)
                _ui.PrintEntity(b, b.ToString());
            Guid baseId = _ui.GetGuid("Выберите ID основы: ");
            var selectedBase = _baseRepo.GetById(baseId);
            if (selectedBase == null)
            {
                _ui.PrintError("Основа не найдена");
                return;
            }

            _ui.PrintMessage("\nВыберите размер пиццы:");
            foreach (PizzaSize size in Enum.GetValues(typeof(PizzaSize)))
                _ui.PrintMessage($"{(int)size}. {size.GetName()} (x{size.GetPriceMultiplier():F1})");
            int sizeChoice = _ui.GetInt("Размер: ", 1, 3);
            PizzaSize selectedSize = (PizzaSize)sizeChoice;

            var pizza = new CustomPizza(name, selectedBase, selectedSize, new List<Ingredient>());
            _ui.PrintMessage($"\nПицца создана! Базовая цена основы: {selectedBase.Price}");
            _ui.PrintMessage($"  Цена с учетом размера {selectedSize.GetName()}: {pizza.Price}");

            var ingredients = _ingredientRepo.GetAll().ToList();
            if (ingredients.Any())
            {
                int addIngredientsChoice = _ui.ShowMenu("Добавить ингредиенты?",
                    "Да, добавить ингредиенты",
                    "Нет, оставить только основу");
                if (addIngredientsChoice == 1)
                {
                    _ui.PrintMessage("\nДоступные ингредиенты (вводите ID для добавления, 0 для завершения):");
                    foreach (var ing in ingredients)
                        _ui.PrintEntity(ing, ing.ToString());

                    bool addingIngredients = true;
                    while (addingIngredients)
                    {
                        _ui.PrintMessage($"\nТекущие ингредиенты: {string.Join(", ", pizza.Ingredients.Select(i => i.Name))}");
                        _ui.PrintMessage($"Текущая цена: {pizza.Price}");
                        string input = _ui.GetString("Введите ID ингредиента для добавления (или 0 для завершения): ");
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
                                    _ui.PrintMessage($"{ingredient.Name} добавлен. Цена ингредиента с учетом размера: {ingredient.Price * selectedSize.GetPriceMultiplier()}");
                                    _ui.PrintMessage($"  Новая цена пиццы: {pizza.Price}");
                                }
                                else
                                    _ui.PrintMessage("Этот ингредиент уже добавлен");
                            }
                            else
                                _ui.PrintError("Ингредиент не найден");
                        }
                        else
                            _ui.PrintError("Некорректный ID");
                    }
                }
            }
            else
                _ui.PrintMessage("\nВ системе нет ингредиентов. Пицца будет только с основой.");

            var edges = _edgeRepo.GetAll().ToList();
            if (edges.Any())
            {
                int edgeChoice = _ui.ShowMenu("Добавить бортик?", "Да", "Нет");
                if (edgeChoice == 1)
                {
                    _ui.PrintMessage("\nДоступные бортики:");
                    var compatibleEdges = new List<PizzaEdge>();
                    foreach (var edge in edges)
                    {
                        if (edge.CanBeUsedWithPizza(ConvertToPizza(pizza)))
                        {
                            compatibleEdges.Add(edge);
                            _ui.PrintEntity(edge, $"можно {edge}");
                        }
                        else
                            _ui.PrintEntity(edge, $"нельзя {edge} (несовместим)");
                    }
                    if (!compatibleEdges.Any())
                    {
                        _ui.PrintMessage("\nНет совместимых бортиков для этой пиццы!");
                        return;
                    }
                    Guid edgeId = _ui.GetGuid("Выберите ID бортика: ");
                    var selectedEdge = _edgeRepo.GetById(edgeId);
                    if (selectedEdge != null && selectedEdge.CanBeUsedWithPizza(ConvertToPizza(pizza)))
                    {
                        pizza.Edge = selectedEdge;
                        _ui.PrintMessage($"Бортик добавлен. Цена бортика с учетом размера: {selectedEdge.Price * selectedSize.GetPriceMultiplier()}");
                        _ui.PrintMessage($"  Новая цена пиццы: {pizza.Price}");
                    }
                    else if (selectedEdge != null)
                        _ui.PrintMessage("Этот бортик нельзя использовать с данной пиццей!");
                }
            }

            var guests = order.Guests.ToList();
            List<Guest> selectedGuests;
            if (guests.Count == 1)
                selectedGuests = guests;
            else
                selectedGuests = _ui.ChooseMultipleGuests(guests, "Кому предназначена эта пицца? (номера через запятую или all) ");

            var orderItem = new OrderItem { Pizza = pizza };
            if (selectedGuests.Count == 0) selectedGuests = guests;
            if (selectedGuests.Count == 1)
                orderItem.Allocations.Add(new OrderItemAllocation { Guest = selectedGuests[0], Amount = pizza.Price });
            else
            {
                decimal total = pizza.Price;
                decimal share = Math.Round(total / selectedGuests.Count, 2);
                decimal allocated = 0;
                for (int i = 0; i < selectedGuests.Count; i++)
                {
                    decimal amount = (i == selectedGuests.Count - 1) ? total - allocated : share;
                    orderItem.Allocations.Add(new OrderItemAllocation { Guest = selectedGuests[i], Amount = amount });
                    allocated += amount;
                }
            }
            order.AddItem(orderItem);
            _ui.PrintSuccess($"Своя пицца добавлена в заказ!");
            _ui.PrintMessage($"  {pizza}");
        }

        private Pizza ConvertToPizza(CustomPizza customPizza)
        {
            return new Pizza(customPizza.Name, customPizza.Base, customPizza.Ingredients);
        }

        private void AddCombinedPizzaToOrder(Order order)
        {
            _ui.Clear();
            _ui.ShowHeader("СОЗДАНИЕ КОМБИНИРОВАННОЙ ПИЦЦЫ");
            string name = _ui.GetString("Введите название комбинированной пиццы: ");
            var bases = _baseRepo.GetAll().ToList();
            if (!bases.Any())
            {
                _ui.PrintError("Сначала добавьте основы для пиццы!");
                return;
            }
            _ui.PrintMessage("\nДоступные основы:");
            foreach (var b in bases)
                _ui.PrintEntity(b, b.ToString());
            Guid baseId = _ui.GetGuid("Выберите ID основы: ");
            var selectedBase = _baseRepo.GetById(baseId);
            if (selectedBase == null)
            {
                _ui.PrintError("Основа не найдена");
                return;
            }

            _ui.PrintMessage("\nВыберите размер пиццы:");
            foreach (PizzaSize size in Enum.GetValues(typeof(PizzaSize)))
                _ui.PrintMessage($"{(int)size}. {size.GetName()} (x{size.GetPriceMultiplier():F1})");
            int sizeChoice = _ui.GetInt("Размер: ", 1, 3);
            PizzaSize selectedSize = (PizzaSize)sizeChoice;

            var combinedPizza = new CombinedPizza(name, selectedBase, selectedSize);
            var pizzas = _pizzaRepo.GetAll().ToList();
            if (pizzas.Count < 2)
            {
                _ui.PrintError("Нужно минимум 2 пиццы для комбинации!");
                return;
            }
            _ui.PrintMessage("\nДоступные пиццы:");
            foreach (var pizza in pizzas)
                _ui.PrintEntity(pizza, $"{pizza.Name} - {pizza.Price}");

            double totalPercentage = 0;
            while (totalPercentage < 100)
            {
                _ui.PrintMessage($"\nОсталось распределить: {100 - totalPercentage}%");
                Guid pizzaId = _ui.GetGuid("Введите ID пиццы (или 0 для завершения): ");
                if (pizzaId == Guid.Empty) break;
                var selectedPizza = _pizzaRepo.GetById(pizzaId);
                if (selectedPizza == null)
                {
                    _ui.PrintError("Пицца не найдена");
                    continue;
                }
                double maxPercentage = 100 - totalPercentage;
                double percentage = _ui.GetDouble($"Введите процент для {selectedPizza.Name} (макс. {maxPercentage}%): ", 1, maxPercentage);
                try
                {
                    combinedPizza.AddPizzaPart(selectedPizza, percentage);
                    totalPercentage += percentage;
                    _ui.PrintMessage($"Добавлено! Текущая сумма: {totalPercentage}%");
                    _ui.PrintMessage($"Текущая цена с учетом размера: {combinedPizza.Price}");
                }
                catch (Exception ex) { _ui.PrintError(ex.Message); }
            }

            if (totalPercentage != 100)
            {
                _ui.PrintMessage($"\nСумма процентов ({totalPercentage}%) не равна 100%");
                int confirm = _ui.ShowMenu("Продолжить?", "Да, создать с текущими процентами", "Нет, изменить состав");
                if (confirm == 2) return;
            }

            var edges = _edgeRepo.GetAll().ToList();
            if (edges.Any())
            {
                int edgeChoice = _ui.ShowMenu("Добавить бортик?", "Да", "Нет");
                if (edgeChoice == 1)
                {
                    _ui.PrintMessage("\nДоступные бортики:");
                    foreach (var edge in edges)
                        _ui.PrintEntity(edge, edge.ToString());
                    Guid edgeId = _ui.GetGuid("Выберите ID бортика: ");
                    var selectedEdge = _edgeRepo.GetById(edgeId);
                    if (selectedEdge != null)
                        combinedPizza.Edge = selectedEdge;
                }
            }

            var guests = order.Guests.ToList();
            List<Guest> selectedGuests;
            if (guests.Count == 1)
                selectedGuests = guests;
            else
                selectedGuests = _ui.ChooseMultipleGuests(guests, "Кому предназначена эта пицца? (номера через запятую или all) ");

            var orderItem = new OrderItem { Pizza = combinedPizza };
            if (selectedGuests.Count == 0) selectedGuests = guests;
            if (selectedGuests.Count == 1)
                orderItem.Allocations.Add(new OrderItemAllocation { Guest = selectedGuests[0], Amount = combinedPizza.Price });
            else
            {
                decimal total = combinedPizza.Price;
                decimal share = Math.Round(total / selectedGuests.Count, 2);
                decimal allocated = 0;
                for (int i = 0; i < selectedGuests.Count; i++)
                {
                    decimal amount = (i == selectedGuests.Count - 1) ? total - allocated : share;
                    orderItem.Allocations.Add(new OrderItemAllocation { Guest = selectedGuests[i], Amount = amount });
                    allocated += amount;
                }
            }
            order.AddItem(orderItem);
            _ui.PrintSuccess($"Комбинированная пицца добавлена в заказ!");
            _ui.PrintMessage($"  {combinedPizza}");
        }

        private void AddSlicedPizzaToOrder(Order order)
        {
            _ui.Clear();
            _ui.ShowHeader("СОЗДАНИЕ ПОКУСОЧНОЙ ПИЦЦЫ");
            string name = _ui.GetString("Введите название пиццы: ");
            var bases = _baseRepo.GetAll().ToList();
            if (!bases.Any())
            {
                _ui.PrintError("Сначала добавьте основы для пиццы!");
                return;
            }
            var selectedBase = _ui.ChooseEntity(bases, "Выберите ID основы: ");
            if (selectedBase == null) return;

            _ui.PrintMessage("\nВыберите размер:");
            foreach (PizzaSize size in Enum.GetValues(typeof(PizzaSize)))
                _ui.PrintMessage($"{(int)size}. {size.GetName()} (x{size.GetPriceMultiplier():F1})");
            int sizeChoice = _ui.GetInt("Размер: ", 1, 3);
            PizzaSize selectedSize = (PizzaSize)sizeChoice;

            var pizza = new SlicedPizza(name, selectedBase, selectedSize);
            EditSlices(pizza);

            var edges = _edgeRepo.GetAll().ToList();
            if (edges.Any())
            {
                int edgeChoice = _ui.ShowMenu("Добавить бортик?", "Да", "Нет");
                if (edgeChoice == 1)
                {
                    var selectedEdge = _ui.ChooseEntity(edges, "Выберите ID бортика: ");
                    if (selectedEdge != null)
                        pizza.Edge = selectedEdge;
                }
            }

            var guests = order.Guests.ToList();
            List<Guest> selectedGuests;
            if (guests.Count == 1)
                selectedGuests = guests;
            else
                selectedGuests = _ui.ChooseMultipleGuests(guests, "Кому предназначена эта пицца? (номера через запятую или all) ");

            var orderItem = new OrderItem { Pizza = pizza };
            if (selectedGuests.Count == 0) selectedGuests = guests;
            if (selectedGuests.Count == 1)
                orderItem.Allocations.Add(new OrderItemAllocation { Guest = selectedGuests[0], Amount = pizza.Price });
            else
            {
                decimal total = pizza.Price;
                decimal share = Math.Round(total / selectedGuests.Count, 2);
                decimal allocated = 0;
                for (int i = 0; i < selectedGuests.Count; i++)
                {
                    decimal amount = (i == selectedGuests.Count - 1) ? total - allocated : share;
                    orderItem.Allocations.Add(new OrderItemAllocation { Guest = selectedGuests[i], Amount = amount });
                    allocated += amount;
                }
            }
            order.AddItem(orderItem);
            _ui.PrintSuccess($"Покусочная пицца '{name}' добавлена в заказ!");
        }

        private void EditSlices(SlicedPizza pizza)
        {
            bool editing = true;
            while (editing)
            {
                _ui.Clear();
                _ui.ShowHeader($"РЕДАКТИРОВАНИЕ КУСКОВ: {pizza.Name}");
                _ui.PrintMessage($"Всего кусков: {pizza.Slices.Count}\n");

                for (int i = 0; i < pizza.Slices.Count; i++)
                {
                    var slice = pizza.Slices[i];
                    string ingredients = slice.Ingredients.Any()
                        ? string.Join(", ", slice.Ingredients.Select(ing => ing.Name))
                        : "без ингредиентов";
                    _ui.PrintMessage($"Кусок {i + 1}: {ingredients}");
                }

                int choice = _ui.ShowMenu("Действия",
                    "Редактировать отдельный кусок",
                    "Редактировать диапазон кусков",
                    "Завершить редактирование кусков");

                switch (choice)
                {
                    case 1:
                        EditSingleSlice(pizza);
                        break;
                    case 2:
                        EditSliceRange(pizza);
                        break;
                    case 3:
                        editing = false;
                        break;
                }
            }
        }

        private void EditSingleSlice(SlicedPizza pizza)
        {
            int sliceNum = _ui.GetInt($"Введите номер куска (1-{pizza.Slices.Count}): ", 1, pizza.Slices.Count);
            var slice = pizza.Slices[sliceNum - 1];

            bool editing = true;
            while (editing)
            {
                _ui.Clear();
                _ui.ShowHeader($"КУСОК {sliceNum}");
                _ui.PrintMessage($"Текущие ингредиенты: {string.Join(", ", slice.Ingredients.Select(i => i.Name))}");

                int choice = _ui.ShowMenu("Действия",
                    "Добавить ингредиент",
                    "Удалить ингредиент",
                    "Завершить");

                switch (choice)
                {
                    case 1:
                        var available = _ingredientRepo.GetAll()
                            .Where(i => !slice.Ingredients.Any(si => si.Id == i.Id))
                            .ToList();
                        if (available.Any())
                        {
                            var ing = _ui.ChooseEntity(available, "Выберите ID ингредиента для добавления: ");
                            if (ing != null)
                            {
                                slice.Ingredients.Add(ing);
                                _ui.PrintSuccess($"{ing.Name} добавлен в кусок {sliceNum}");
                            }
                        }
                        else
                            _ui.PrintMessage("Нет доступных ингредиентов");
                        break;

                    case 2:
                        if (slice.Ingredients.Any())
                        {
                            var ing = _ui.ChooseEntity(slice.Ingredients, "Выберите ID ингредиента для удаления: ");
                            if (ing != null)
                            {
                                slice.Ingredients.Remove(ing);
                                _ui.PrintSuccess($"{ing.Name} удален из куска {sliceNum}");
                            }
                        }
                        else
                            _ui.PrintMessage("Нет ингредиентов для удаления");
                        break;

                    case 3:
                        editing = false;
                        break;
                }

                if (choice != 3) _ui.WaitForKey();
            }
        }

        private void EditSliceRange(SlicedPizza pizza)
        {
            int from = _ui.GetInt("Начальный номер куска: ", 1, pizza.Slices.Count);
            int to = _ui.GetInt("Конечный номер куска: ", from, pizza.Slices.Count);

            var rangeSlices = pizza.Slices.Skip(from - 1).Take(to - from + 1).ToList();

            var commonIngredients = new List<Ingredient>();
            if (rangeSlices.Any())
            {
                commonIngredients = rangeSlices
                    .Select(s => s.Ingredients.Select(i => i.Id).ToHashSet())
                    .Aggregate((prev, next) => new HashSet<Guid>(prev.Intersect(next)))
                    .Select(id => rangeSlices[0].Ingredients.First(i => i.Id == id))
                    .ToList();
            }

            _ui.PrintMessage($"\nРедактирование кусков с {from} по {to}");
            _ui.PrintMessage($"Всего кусков в диапазоне: {rangeSlices.Count}");

            if (commonIngredients.Any())
                _ui.PrintMessage($"Общие ингредиенты: {string.Join(", ", commonIngredients.Select(i => i.Name))}");
            else
                _ui.PrintMessage("Общих ингредиентов нет");

            for (int i = 0; i < rangeSlices.Count; i++)
            {
                var slice = rangeSlices[i];
                var uniqueIngredients = slice.Ingredients
                    .Where(ing => !commonIngredients.Any(ci => ci.Id == ing.Id))
                    .ToList();

                if (uniqueIngredients.Any())
                    _ui.PrintMessage($"  Кусок {from + i} (уникальные): {string.Join(", ", uniqueIngredients.Select(u => u.Name))}");
            }

            int choice = _ui.ShowMenu("Выберите действие с общими ингредиентами",
                "Добавить ингредиент ко всем кускам диапазона",
                "Удалить ингредиент из всех кусков диапазона",
                "Пропустить");

            if (choice == 1) 
            {
                var availableIngredients = _ingredientRepo.GetAll()
                    .Where(i => !commonIngredients.Any(ci => ci.Id == i.Id))
                    .ToList();

                if (availableIngredients.Any())
                {
                    _ui.PrintMessage("\nДоступные ингредиенты для добавления ко всем кускам:");
                    foreach (var ing in availableIngredients)
                        _ui.PrintEntity(ing, ing.ToString());

                    var selectedIng = _ui.ChooseEntity(availableIngredients, "Выберите ID ингредиента: ");
                    if (selectedIng != null)
                    {
                        foreach (var slice in rangeSlices)
                        {
                            if (!slice.Ingredients.Any(i => i.Id == selectedIng.Id))
                                slice.Ingredients.Add(selectedIng);
                        }
                        _ui.PrintSuccess($"Ингредиент '{selectedIng.Name}' добавлен ко всем кускам {from}-{to}");
                    }
                }
                else
                    _ui.PrintMessage("Нет доступных ингредиентов для добавления");
            }
            else if (choice == 2)
            {
                if (commonIngredients.Any())
                {
                    _ui.PrintMessage("\nОбщие ингредиенты для удаления:");
                    foreach (var ing in commonIngredients)
                        _ui.PrintEntity(ing, ing.ToString());

                    var selectedIng = _ui.ChooseEntity(commonIngredients, "Выберите ID ингредиента для удаления: ");
                    if (selectedIng != null)
                    {
                        foreach (var slice in rangeSlices)
                            slice.Ingredients.RemoveAll(i => i.Id == selectedIng.Id);
                        _ui.PrintSuccess($"Ингредиент '{selectedIng.Name}' удален из всех кусков {from}-{to}");
                    }
                }
                else
                    _ui.PrintMessage("Нет общих ингредиентов для удаления");
            }
        }

        private void ShowAllOrders()
        {
            _ui.Clear();
            _ui.ShowHeader("ВСЕ ЗАКАЗЫ");
            var orders = _orderRepo.GetAll().OrderByDescending(o => o.OrderTime).ToList();
            _ui.ShowOrders(orders, true);
        }

        private void FindOrderByNumber()
        {
            _ui.Clear();
            _ui.ShowHeader("ПОИСК ЗАКАЗА");
            var allOrders = _orderRepo.GetAll().OrderByDescending(o => o.OrderTime).ToList();
            if (!allOrders.Any())
            {
                _ui.PrintMessage("Заказов пока нет");
                return;
            }
            _ui.PrintMessage("ДОСТУПНЫЕ ЗАКАЗЫ\n");
            foreach (var orderPizza in allOrders)
                _ui.PrintMessage($"{orderPizza.OrderNumber} - {orderPizza.OrderTime:g} - {orderPizza.Status.GetName()} - {orderPizza.TotalPrice}");
            string orderNumber = _ui.GetString("Введите номер заказа (например, ORD-1001): ");
            var order = _orderRepo.GetAll().FirstOrDefault(o => o.OrderNumber.Equals(orderNumber, StringComparison.OrdinalIgnoreCase));
            if (order == null)
            {
                _ui.PrintError($"Заказ с номером {orderNumber} не найден");
                return;
            }
            _ui.PrintMessage($"\n{order}");
            _ui.PrintMessage("\nСостав заказа:");
            foreach (var item in order.Items)
                _ui.PrintMessage($"{item.Pizza}");
        }

        private void ShowOrdersByStatus()
        {
            _ui.Clear();
            _ui.ShowHeader("ЗАКАЗЫ ПО СТАТУСУ");
            _ui.PrintMessage("Выберите статус:");
            foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
                _ui.PrintMessage($"{(int)status}. {status.GetName()}");
            int statusChoice = _ui.GetInt("Статус: ", 1, 4);
            OrderStatus selectedStatus = (OrderStatus)statusChoice;
            var orders = _orderRepo.GetOrdersByStatus(selectedStatus).ToList();
            if (!orders.Any())
            {
                _ui.PrintMessage($"\nНет заказов со статусом '{selectedStatus.GetName()}'");
                return;
            }
            _ui.PrintMessage($"\nЗАКАЗЫ СО СТАТУСОМ '{selectedStatus.GetName()}'\n");
            foreach (var order in orders)
                _ui.PrintMessage($"{order.OrderNumber} от {order.OrderTime:g} - {order.TotalPrice}");
        }

        private void ShowScheduledOrders()
        {
            _ui.Clear();
            _ui.ShowHeader("ОТЛОЖЕННЫЕ ЗАКАЗЫ");
            var orders = _orderRepo.GetScheduledOrders().OrderBy(o => o.ScheduledTime).ToList();
            if (!orders.Any())
            {
                _ui.PrintMessage("Нет отложенных заказов");
                return;
            }
            _ui.PrintMessage("Будущие отложенные заказы:\n");
            foreach (var order in orders)
            {
                _ui.PrintMessage($"{order.OrderNumber} - {order.ScheduledTime:g}");
                _ui.PrintMessage($"  Сумма: {order.TotalPrice}");
            }
        }

        private void ChangeOrderStatus()
        {
            _ui.Clear();
            _ui.ShowHeader("ИЗМЕНЕНИЕ СТАТУСА ЗАКАЗА");
            var allOrders = _orderRepo.GetAll().OrderByDescending(o => o.OrderTime).ToList();
            if (!allOrders.Any())
            {
                _ui.PrintMessage("Заказов пока нет");
                return;
            }
            _ui.PrintMessage("ТЕКУЩИЕ ЗАКАЗЫ\n");
            foreach (var orderPizza in allOrders)
            {
                _ui.PrintMessage($"{orderPizza.OrderNumber} от {orderPizza.OrderTime:g}");
                _ui.PrintMessage($"  Статус: {orderPizza.Status.GetName()}");
                _ui.PrintMessage($"  Сумма: {orderPizza.TotalPrice}");
                _ui.PrintMessage($"  Позиций: {orderPizza.Items.Count}");
                _ui.PrintMessage($"  ID: {orderPizza.Id}");
                _ui.PrintMessage("");
            }
            string orderNumber = _ui.GetString("Введите номер заказа для изменения статуса: ");
            var order = _orderRepo.GetAll().FirstOrDefault(o => o.OrderNumber.Equals(orderNumber, StringComparison.OrdinalIgnoreCase));
            if (order == null)
            {
                _ui.PrintError($"Заказ с номером {orderNumber} не найден");
                return;
            }
            _ui.PrintMessage($"\nТекущий статус: {order.Status.GetName()}");
            _ui.PrintMessage($"Детали заказа:");
            _ui.PrintMessage(order.ToString());
            _ui.PrintMessage("\nВыберите новый статус:");
            var availableStatuses = Enum.GetValues(typeof(OrderStatus))
                .Cast<OrderStatus>()
                .Where(s => s != order.Status)
                .ToList();
            for (int i = 0; i < availableStatuses.Count; i++)
                _ui.PrintMessage($"{i + 1}. {availableStatuses[i].GetName()}");
            int statusChoice = _ui.GetInt("Новый статус: ", 1, availableStatuses.Count);
            OrderStatus newStatus = availableStatuses[statusChoice - 1];
            switch (newStatus)
            {
                case OrderStatus.Completed: order.Complete(); break;
                case OrderStatus.Cancelled: order.Cancel(); break;
                default:
                    var field = typeof(Order).GetField("_status", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    field?.SetValue(order, newStatus);
                    _ui.PrintMessage($"\nСТАТУС ЗАКАЗА #{order.OrderNumber} ИЗМЕНЕН");
                    _ui.PrintMessage(order.ToString());
                    _ui.PrintMessage("Состав заказа:");
                    foreach (var item in order.Items)
                        _ui.PrintMessage($"  • {item.Pizza}");
                    break;
            }
            _orderRepo.Update(order);
        }

        private void CancelOrder()
        {
            _ui.Clear();
            _ui.ShowHeader("ОТМЕНА ЗАКАЗА");
            var allOrders = _orderRepo.GetAll().OrderByDescending(o => o.OrderTime).ToList();
            if (!allOrders.Any())
            {
                _ui.PrintMessage("Заказов пока нет");
                return;
            }
            _ui.PrintMessage("ТЕКУЩИЕ ЗАКАЗЫ\n");
            foreach (var orderPizza in allOrders)
            {
                _ui.PrintMessage($"{orderPizza.OrderNumber} от {orderPizza.OrderTime:g}");
                _ui.PrintMessage($"  Статус: {orderPizza.Status.GetName()}");
                _ui.PrintMessage($"  Сумма: {orderPizza.TotalPrice}");
                _ui.PrintMessage($"  Позиций: {orderPizza.Items.Count}");
                _ui.PrintMessage($"  ID: {orderPizza.Id}");
                _ui.PrintMessage("");
            }
            string orderNumber = _ui.GetString("Введите номер заказа для отмены: ");
            var order = _orderRepo.GetAll().FirstOrDefault(o => o.OrderNumber.Equals(orderNumber, StringComparison.OrdinalIgnoreCase));
            if (order == null)
            {
                _ui.PrintError($"Заказ с номером {orderNumber} не найден");
                return;
            }
            _ui.PrintMessage($"\n{order}");
            int confirm = _ui.ShowMenu("Подтвердите отмену заказа", "Да, отменить заказ", "Нет, оставить");
            if (confirm == 1)
            {
                order.Cancel();
                _orderRepo.Update(order);
            }
        }
    }
}