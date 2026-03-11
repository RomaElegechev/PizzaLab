namespace PizzaConstructor
{
    public class PizzaEdgeManager
    {
        private readonly Repository<PizzaEdge> _edgeRepo;
        private readonly Repository<Ingredient> _ingredientRepo;
        private readonly Repository<Pizza> _pizzaRepo;
        private readonly UserInterface _ui;

        public PizzaEdgeManager(
            Repository<PizzaEdge> edgeRepo,
            Repository<Ingredient> ingredientRepo,
            Repository<Pizza> pizzaRepo,
            UserInterface ui)
        {
            _edgeRepo = edgeRepo;
            _ingredientRepo = ingredientRepo;
            _pizzaRepo = pizzaRepo;
            _ui = ui;
        }

        public void ManageEdges()
        {
            while (true)
            {
                _ui.Clear();
                _ui.ShowHeader("УПРАВЛЕНИЕ БОРТИКАМИ");
                int choice = _ui.ShowMenu("Бортики для пиццы",
                    "Добавить бортик",
                    "Удалить бортик",
                    "Редактировать бортик",
                    "Показать все бортики",
                    "Управление совместимостью",
                    "Фильтр бортиков");
                switch (choice)
                {
                    case 1: AddEdge(); break;
                    case 2: RemoveEdge(); break;
                    case 3: EditEdge(); break;
                    case 4: ShowAllEdges(); break;
                    case 5: ManageEdgeCompatibility(); break;
                    case 6: FilterEdges(); break;
                    case 0: return;
                }
                if (choice != 0) _ui.WaitForKey();
            }
        }

        private void AddEdge()
        {
            _ui.Clear();
            _ui.ShowHeader("ДОБАВЛЕНИЕ БОРТИКА");
            try
            {
                string name = _ui.GetString("Введите название бортика: ");
                if (_edgeRepo.GetAll().Any(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    _ui.PrintError($"Бортик с названием '{name}' уже существует!");
                    return;
                }

                var ingredients = _ingredientRepo.GetAll().ToList();
                var selectedIngredients = new List<Ingredient>();

                if (!ingredients.Any())
                    _ui.PrintMessage("\nВ системе нет ингредиентов! Бортик будет без ингредиентов.");
                else
                {
                    _ui.PrintMessage("\nДоступные ингредиенты для бортика (вводите ID для добавления, 0 для завершения):");
                    foreach (var ing in ingredients)
                        _ui.PrintEntity(ing, ing.ToString());

                    bool addingIngredients = true;
                    while (addingIngredients)
                    {
                        _ui.PrintMessage($"\nТекущие ингредиенты бортика: {string.Join(", ", selectedIngredients.Select(i => i.Name))}");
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
                                if (!selectedIngredients.Any(i => i.Id == ingId))
                                {
                                    selectedIngredients.Add(ingredient);
                                    _ui.PrintMessage($"{ingredient.Name} добавлен в бортик");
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

                if (!selectedIngredients.Any())
                    _ui.PrintMessage("\nБортик будет создан без ингредиентов (цена 0)");

                var edge = new PizzaEdge(name, selectedIngredients);

                var pizzas = _pizzaRepo.GetAll().ToList();
                if (pizzas.Any())
                {
                    int configureChoice = _ui.ShowMenu("Настроить совместимость бортика сейчас?",
                        "Да, настроить",
                        "Нет, настрою позже");
                    if (configureChoice == 1)
                    {
                        foreach (var pizza in pizzas)
                        {
                            _ui.PrintMessage($"\n{pizza.Name}");
                            int compatChoice = _ui.ShowMenu("Разрешить бортик для этой пиццы?",
                                "Да, разрешить",
                                "Нет, запретить",
                                "Не указывать");
                            if (compatChoice == 1)
                                edge.AllowForPizza(pizza);
                            else if (compatChoice == 2)
                                edge.ExcludeForPizza(pizza);
                        }
                    }
                }

                _edgeRepo.Add(edge);
                _ui.PrintEntity(edge, edge.ToString());
                _ui.PrintSuccess("Бортик успешно добавлен!");
                _ui.PrintMessage($"  Цена бортика (сумма ингредиентов): {edge.Price}");
            }
            catch (Exception ex) { _ui.PrintError(ex.Message); }
        }

        private void RemoveEdge()
        {
            _ui.Clear();
            _ui.ShowHeader("УДАЛЕНИЕ БОРТИКА");
            ShowAllEdges(false);
            if (!_edgeRepo.GetAll().Any())
            {
                _ui.PrintMessage("Нет бортиков для удаления");
                return;
            }
            Guid id = _ui.GetGuid("Введите ID бортика для удаления: ");
            try
            {
                var edge = _edgeRepo.GetById(id);
                if (edge == null)
                {
                    _ui.PrintError("Бортик не найден");
                    return;
                }
                _edgeRepo.Delete(id);
                _ui.PrintSuccess($"Бортик '{edge.Name}' успешно удален");
            }
            catch (Exception ex) { _ui.PrintError(ex.Message); }
        }

        private void EditEdge()
        {
            _ui.Clear();
            _ui.ShowHeader("РЕДАКТИРОВАНИЕ БОРТИКА");
            ShowAllEdges(false);
            if (!_edgeRepo.GetAll().Any())
            {
                _ui.PrintMessage("Нет бортиков для редактирования");
                return;
            }
            Guid id = _ui.GetGuid("Введите ID бортика для редактирования: ");
            var edge = _edgeRepo.GetById(id);
            if (edge == null)
            {
                _ui.PrintError("Бортик не найден");
                return;
            }
            _ui.PrintMessage($"\nТекущие данные: {edge}");
            _ui.PrintMessage("(Оставьте поле пустым, чтобы оставить без изменений)\n");
            string newName = _ui.GetString("Новое название: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_edgeRepo.GetAll().Any(e => e.Id != id && e.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    _ui.PrintError($"Бортик с названием '{newName}' уже существует!");
                    int choice = _ui.ShowMenu("Продолжить редактирование?", "Да, изменить только состав", "Нет, отменить редактирование");
                    if (choice == 2) return;
                }
                else
                    edge.Name = newName;
            }

            int ingredientsChoice = _ui.ShowMenu("Управление ингредиентами бортика",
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
                    _ui.PrintMessage("\nДоступные ингредиенты для добавления:");
                    foreach (var ing in availableIngredients)
                        _ui.PrintEntity(ing, ing.ToString());
                    bool addingIngredients = true;
                    while (addingIngredients)
                    {
                        _ui.PrintMessage($"\nТекущие ингредиенты бортика: {string.Join(", ", edge.Ingredients.Select(i => i.Name))}");
                        string input = _ui.GetString("Введите ID ингредиента для добавления (или 0 для завершения): ");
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
                                _ui.PrintMessage($"{ingredient.Name} добавлен. Новая цена бортика: {edge.Price}");
                            }
                            else
                                _ui.PrintMessage("Ингредиент не найден или уже добавлен");
                        }
                        else
                            _ui.PrintError("Некорректный ID");
                    }
                }
                else
                    _ui.PrintMessage("\nНет доступных ингредиентов для добавления");
            }
            else if (ingredientsChoice == 2)
            {
                if (edge.Ingredients.Any())
                {
                    _ui.PrintMessage("\nТекущие ингредиенты бортика:");
                    foreach (var ing in edge.Ingredients)
                        _ui.PrintEntity(ing, ing.ToString());
                    bool removingIngredients = true;
                    while (removingIngredients)
                    {
                        string input = _ui.GetString("Введите ID ингредиента для удаления (или 0 для завершения): ");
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
                                _ui.PrintMessage($"{ingredient.Name} удален. Новая цена бортика: {edge.Price}");
                            }
                            else
                                _ui.PrintMessage("Ингредиент не найден в бортике");
                        }
                        else
                            _ui.PrintError("Некорректный ID");
                    }
                }
                else
                    _ui.PrintMessage("\nВ бортике нет ингредиентов для удаления");
            }

            _edgeRepo.Update(edge);
            _ui.PrintSuccess($"Бортик обновлен: {edge}");
        }

        public void ShowAllEdges(bool showHeader = true)
        {
            _ui.ShowEdges(_edgeRepo.GetAll(), showHeader);
        }

        private void ManageEdgeCompatibility()
        {
            _ui.Clear();
            _ui.ShowHeader("УПРАВЛЕНИЕ СОВМЕСТИМОСТЬЮ БОРТИКОВ");
            ShowAllEdges(false);
            var edges = _edgeRepo.GetAll().ToList();
            if (!edges.Any())
            {
                _ui.PrintMessage("\nНет бортиков для настройки");
                return;
            }
            _ui.PrintMessage("\nВыберите бортик для настройки:");
            foreach (var edgePizza in edges)
                _ui.PrintEntity(edgePizza, edgePizza.ToString());
            Guid edgeId = _ui.GetGuid("Введите ID бортика: ");
            var edge = _edgeRepo.GetById(edgeId);
            if (edge == null)
            {
                _ui.PrintError("Бортик не найден");
                return;
            }
            bool continueEditing = true;
            while (continueEditing)
            {
                _ui.Clear();
                _ui.ShowHeader($"НАСТРОЙКА СОВМЕСТИМОСТИ: {edge.Name}");
                _ui.PrintMessage($"Текущие настройки бортика '{edge.Name}':\n");
                _ui.PrintMessage("Разрешён для пицц:");
                if (edge.AllowedPizzas.Any())
                {
                    foreach (var pizza in edge.AllowedPizzas)
                        _ui.PrintMessage($" {pizza.Name}");
                }
                else
                    _ui.PrintMessage("  (нет явных разрешений)");
                _ui.PrintMessage("\nЗапрещён для пицц:");
                if (edge.ExcludedPizzas.Any())
                {
                    foreach (var pizza in edge.ExcludedPizzas)
                    {
                        string used = edge.IsUsedInPizza(pizza) ? " [ИСПОЛЬЗУЕТСЯ СЕЙЧАС]" : "";
                        _ui.PrintMessage($"{pizza.Name}{used}");
                    }
                }
                else
                    _ui.PrintMessage("  (нет запретов)");
                int choice = _ui.ShowMenu("Выберите действие",
                    "Настроить для конкретной пиццы",
                    "Показать все пиццы и их статусы",
                    "Завершить настройку");
                switch (choice)
                {
                    case 1: ConfigureSinglePizza(edge); break;
                    case 2: ShowAllPizzasWithEdgeStatus(edge); break;
                    case 3: continueEditing = false; break;
                    case 0: continueEditing = false; break;
                }
            }
            _edgeRepo.Update(edge);
            _ui.PrintMessage("\nНастройки совместимости сохранены");
        }

        private void ConfigureSinglePizza(PizzaEdge edge)
        {
            _ui.Clear();
            _ui.ShowHeader($"НАСТРОЙКА ДЛЯ КОНКРЕТНОЙ ПИЦЦЫ");
            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                _ui.PrintMessage("Нет пицц для настройки");
                return;
            }
            _ui.PrintMessage("Доступные пиццы:");
            foreach (var pizza in pizzas)
            {
                string currentStatus = "не указано";
                if (edge.AllowedPizzas.Contains(pizza))
                    currentStatus = "разрешён";
                else if (edge.ExcludedPizzas.Contains(pizza))
                    currentStatus = "запрещён";
                string used = edge.IsUsedInPizza(pizza) ? " [ИСПОЛЬЗУЕТСЯ]" : "";
                _ui.PrintEntity(pizza, $"{pizza.Name} - текущий статус: {currentStatus}{used}");
            }
            Guid pizzaId = _ui.GetGuid("\nВведите ID пиццы для настройки: ");
            var selectedPizza = _pizzaRepo.GetById(pizzaId);
            if (selectedPizza == null)
            {
                _ui.PrintError("Пицца не найдена");
                return;
            }
            bool currentAllowed = edge.AllowedPizzas.Contains(selectedPizza);
            bool currentExcluded = edge.ExcludedPizzas.Contains(selectedPizza);
            bool isUsed = edge.IsUsedInPizza(selectedPizza);
            _ui.PrintMessage($"\nПицца: {selectedPizza.Name}");
            _ui.PrintMessage($"Текущий статус: {(currentAllowed ? "разрешён" : currentExcluded ? "запрещён" : "не указано")}");
            if (isUsed)
            {
                _ui.PrintWarning($"ВНИМАНИЕ: Этот бортик СЕЙЧАС ИСПОЛЬЗУЕТСЯ в пицце '{selectedPizza.Name}'!");
                _ui.PrintMessage("Если вы запретите бортик, он будет автоматически удалён из этой пиццы.");
            }
            int choice = _ui.ShowMenu("Выберите новое состояние",
                "Разрешить бортик",
                "Запретить бортик",
                "Сбросить (убрать явное указание)");
            switch (choice)
            {
                case 1:
                    if (isUsed)
                        _ui.PrintMessage("Бортик уже используется в этой пицце, оставляем как есть");
                    edge.AllowForPizza(selectedPizza);
                    _ui.PrintMessage($"Бортик разрешён для пиццы '{selectedPizza.Name}'");
                    break;
                case 2:
                    if (isUsed)
                    {
                        int confirm = _ui.ShowMenu("Бортик используется в этой пицце. Что делать?",
                            "Удалить бортик из пиццы и запретить",
                            "Отменить действие");
                        if (confirm == 1)
                        {
                            selectedPizza.Edge = null;
                            _pizzaRepo.Update(selectedPizza);
                            _ui.PrintMessage($"Бортик удалён из пиццы '{selectedPizza.Name}'");
                            edge.ExcludeForPizza(selectedPizza);
                            _ui.PrintMessage($"Бортик запрещён для пиццы '{selectedPizza.Name}'");
                        }
                    }
                    else
                    {
                        edge.ExcludeForPizza(selectedPizza);
                        _ui.PrintMessage($"Бортик запрещён для пиццы '{selectedPizza.Name}'");
                    }
                    break;
                case 3:
                    if (edge.AllowedPizzas.Contains(selectedPizza))
                    {
                        if (isUsed)
                            _ui.PrintMessage("Нельзя сбросить статус для используемого бортика");
                        else
                        {
                            if (edge.AllowedPizzas.Contains(selectedPizza))
                                edge.GetType().GetField("_allowedPizzas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                                    ?.SetValue(edge, new List<Pizza>(edge.AllowedPizzas.Where(p => p.Id != selectedPizza.Id)));
                            if (edge.ExcludedPizzas.Contains(selectedPizza))
                                edge.GetType().GetField("_excludedPizzas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                                    ?.SetValue(edge, new List<Pizza>(edge.ExcludedPizzas.Where(p => p.Id != selectedPizza.Id)));
                            _ui.PrintMessage($"Статус сброшен для пиццы '{selectedPizza.Name}'");
                        }
                    }
                    break;
            }
        }

        private void ShowAllPizzasWithEdgeStatus(PizzaEdge edge)
        {
            _ui.Clear();
            _ui.ShowHeader($"СТАТУСЫ ДЛЯ ВСЕХ ПИЦЦ");
            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                _ui.PrintMessage("Нет пицц в системе");
                return;
            }
            _ui.PrintMessage($"Статусы совместимости для бортика '{edge.Name}':\n");
            foreach (var pizza in pizzas)
            {
                string status = "";
                if (edge.AllowedPizzas.Contains(pizza))
                    status = "РАЗРЕШЁН";
                else if (edge.ExcludedPizzas.Contains(pizza))
                    status = "ЗАПРЕЩЁН";
                else
                    status = "НЕ ОПРЕДЕЛЕН";
                string used = edge.IsUsedInPizza(pizza) ? " [ИСПОЛЬЗУЕТСЯ СЕЙЧАС]" : "";
                _ui.PrintEntity(pizza, $"{pizza.Name}");
                _ui.PrintMessage($"  Статус: {status}{used}");
                _ui.PrintMessage("");
            }
        }

        private void FilterEdges()
        {
            _ui.Clear();
            _ui.ShowHeader("ФИЛЬТР БОРТИКОВ");
            _ui.PrintMessage("1. Показать бортики для конкретной пиццы");
            _ui.PrintMessage("2. Показать бортики, запрещенные для пиццы");
            _ui.PrintMessage("3. Показать все бортики");
            int choice = _ui.GetInt("Выберите действие: ", 1, 3);
            var edges = _edgeRepo.GetAll().ToList();
            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                _ui.PrintMessage("Нет пицц для фильтрации");
                return;
            }
            if (choice == 1 || choice == 2)
            {
                _ui.PrintMessage("\nДоступные пиццы:");
                foreach (var pizza in pizzas)
                    _ui.PrintEntity(pizza, pizza.ToString());
                Guid pizzaId = _ui.GetGuid("Введите ID пиццы: ");
                var selectedPizza = _pizzaRepo.GetById(pizzaId);
                if (selectedPizza == null)
                {
                    _ui.PrintError("Пицца не найдена");
                    return;
                }
                if (choice == 1)
                {
                    var allowedEdges = edges.Where(e => e.CanBeUsedWithPizza(selectedPizza)).ToList();
                    _ui.PrintMessage($"\nБортики, доступные для пиццы '{selectedPizza.Name}':");
                    foreach (var edge in allowedEdges)
                        _ui.PrintEntity(edge, edge.ToString());
                }
                else
                {
                    var excludedEdges = edges.Where(e => e.ExcludedPizzas.Contains(selectedPizza)).ToList();
                    _ui.PrintMessage($"\nБортики, запрещенные для пиццы '{selectedPizza.Name}':");
                    foreach (var edge in excludedEdges)
                        _ui.PrintEntity(edge, edge.ToString());
                }
            }
            else
                ShowAllEdges();
        }
    }
}