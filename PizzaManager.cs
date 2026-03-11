namespace PizzaConstructor
{
    public class PizzaManager
    {
        private readonly Repository<Pizza> _pizzaRepo;
        private readonly Repository<PizzaBase> _baseRepo;
        private readonly Repository<Ingredient> _ingredientRepo;
        private readonly Repository<PizzaEdge> _edgeRepo;
        private readonly UserInterface _ui;

        public PizzaManager(
            Repository<Pizza> pizzaRepo,
            Repository<PizzaBase> baseRepo,
            Repository<Ingredient> ingredientRepo,
            Repository<PizzaEdge> edgeRepo,
            UserInterface ui)
        {
            _pizzaRepo = pizzaRepo;
            _baseRepo = baseRepo;
            _ingredientRepo = ingredientRepo;
            _edgeRepo = edgeRepo;
            _ui = ui;
        }

        public void ManagePizzas()
        {
            while (true)
            {
                _ui.Clear();
                _ui.ShowHeader("УПРАВЛЕНИЕ ПИЦЦАМИ");
                int choice = _ui.ShowMenu("Пиццы",
                    "Создать пиццу",
                    "Удалить пиццу",
                    "Редактировать пиццу",
                    "Показать все пиццы",
                    "Добавить ингредиент в пиццу",
                    "Удалить ингредиент из пиццы",
                    "Добавить бортик к пицце");
                switch (choice)
                {
                    case 1: CreatePizza(); break;
                    case 2: RemovePizza(); break;
                    case 3: EditPizza(); break;
                    case 4: ShowAllPizzas(); break;
                    case 5: AddIngredientToPizza(); break;
                    case 6: RemoveIngredientFromPizza(); break;
                    case 7: AddEdgeToPizza(); break;
                    case 0: return;
                }
                if (choice != 0) _ui.WaitForKey();
            }
        }

        private void CreatePizza()
        {
            _ui.Clear();
            _ui.ShowHeader("СОЗДАНИЕ ПИЦЦЫ");
            try
            {
                string name = _ui.GetString("Введите название пиццы: ");
                if (_pizzaRepo.GetAll().Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    _ui.PrintError($"Пицца с названием '{name}' уже существует!");
                    return;
                }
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
                var pizza = new Pizza(name, selectedBase);
                _ui.PrintMessage($"\nПицца с основой создана! Текущая цена: {pizza.Price}");
                int addIngredients = _ui.ShowMenu("Добавить ингредиенты?",
                    "Да, добавить ингредиенты",
                    "Нет, оставить только основу");
                if (addIngredients == 1)
                {
                    var ingredients = _ingredientRepo.GetAll().ToList();
                    if (!ingredients.Any())
                        _ui.PrintMessage("\nНет ингредиентов для добавления");
                    else
                    {
                        _ui.PrintMessage("\nДоступные ингредиенты (вводите ID для добавления, 0 для завершения):");
                        foreach (var ing in ingredients)
                            _ui.PrintEntity(ing, ing.ToString());
                        bool addingIngredients = true;
                        while (addingIngredients)
                        {
                            _ui.PrintMessage($"\nТекущие ингредиенты: {string.Join(", ", pizza.Ingredients.Select(i => i.Name))}");
                            string input = _ui.GetString("Введите ID ингредиента для добавления (или 0 для завершения): ");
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
                                    _ui.PrintMessage($"{ingredient.Name} добавлен");
                                }
                                else if (ingredient == null)
                                    _ui.PrintError("Ингредиент не найден");
                                else
                                    _ui.PrintMessage("Ингредиент уже добавлен");
                            }
                            else
                                _ui.PrintError("Некорректный ID");
                        }
                    }
                }
                var edges = _edgeRepo.GetAll().ToList();
                if (edges.Any())
                {
                    int edgeChoice = _ui.ShowMenu("Добавить бортик?", "Да", "Нет");
                    if (edgeChoice == 1)
                    {
                        _ui.PrintMessage("\nДоступные бортики:");
                        foreach (var edge in edges)
                        {
                            string compatible = edge.CanBeUsedWithPizza(pizza) ? "Можно" : "Нельзя";
                            _ui.PrintEntity(edge, $"{edge} {compatible}");
                        }
                        Guid edgeId = _ui.GetGuid("Выберите ID бортика: ");
                        var selectedEdge = _edgeRepo.GetById(edgeId);
                        if (selectedEdge != null && selectedEdge.CanBeUsedWithPizza(pizza))
                            pizza.Edge = selectedEdge;
                        else if (selectedEdge != null)
                            _ui.PrintMessage("\nЭтот бортик нельзя использовать с данной пиццей!");
                    }
                }
                _pizzaRepo.Add(pizza);
                _ui.PrintEntity(pizza, pizza.ToString());
                _ui.PrintSuccess("Пицца успешно создана!");
            }
            catch (Exception ex) { _ui.PrintError(ex.Message); }
        }

        private void RemovePizza()
        {
            _ui.Clear();
            _ui.ShowHeader("УДАЛЕНИЕ ПИЦЦЫ");
            ShowAllPizzas(false);
            if (!_pizzaRepo.GetAll().Any())
            {
                _ui.PrintMessage("Нет пицц для удаления");
                return;
            }
            Guid id = _ui.GetGuid("Введите ID пиццы для удаления: ");
            try
            {
                var pizza = _pizzaRepo.GetById(id);
                if (pizza == null)
                {
                    _ui.PrintError("Пицца не найдена");
                    return;
                }
                _pizzaRepo.Delete(id);
                _ui.PrintSuccess($"Пицца '{pizza.Name}' удалена");
            }
            catch (Exception ex) { _ui.PrintError(ex.Message); }
        }

        private void EditPizza()
        {
            _ui.Clear();
            _ui.ShowHeader("РЕДАКТИРОВАНИЕ ПИЦЦЫ");
            ShowAllPizzas(false);
            if (!_pizzaRepo.GetAll().Any())
            {
                _ui.PrintMessage("Нет пицц для редактирования");
                return;
            }
            Guid id = _ui.GetGuid("Введите ID пиццы для редактирования: ");
            var pizza = _pizzaRepo.GetById(id);
            if (pizza == null)
            {
                _ui.PrintError("Пицца не найдена");
                return;
            }
            _ui.PrintMessage($"\nТекущие данные: {pizza}");
            _ui.PrintMessage("(Оставьте поле пустым, чтобы оставить без изменений)\n");
            string newName = _ui.GetString("Новое название: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_pizzaRepo.GetAll().Any(p => p.Id != id && p.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    _ui.PrintError($"Пицца с названием '{newName}' уже существует!");
                    int choice = _ui.ShowMenu("Продолжить редактирование?",
                        "Да, оставить старое название",
                        "Нет, отменить редактирование");
                    if (choice == 2) return;
                }
                else
                {
                    try { pizza.Name = newName; }
                    catch (Exception ex) { _ui.PrintError(ex.Message); return; }
                }
            }
            _pizzaRepo.Update(pizza);
            _ui.PrintSuccess($"Пицца обновлена: {pizza}");
        }

        public void ShowAllPizzas(bool showHeader = true)
        {
            _ui.ShowPizzas(_pizzaRepo.GetAll(), showHeader);
        }

        private void AddIngredientToPizza()
        {
            _ui.Clear();
            _ui.ShowHeader("ДОБАВЛЕНИЕ ИНГРЕДИЕНТА В ПИЦЦУ");
            ShowAllPizzas(false);
            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                _ui.PrintMessage("Нет пицц для редактирования");
                return;
            }
            Guid pizzaId = _ui.GetGuid("Введите ID пиццы: ");
            var pizza = _pizzaRepo.GetById(pizzaId);
            if (pizza == null)
            {
                _ui.PrintError("Пицца не найдена");
                return;
            }
            var ingredients = _ingredientRepo.GetAll().ToList();
            if (!ingredients.Any())
            {
                _ui.PrintMessage("Нет ингредиентов для добавления");
                return;
            }
            _ui.PrintMessage("\nДоступные ингредиенты:");
            foreach (var ingredientPizza in ingredients)
                _ui.PrintEntity(ingredientPizza, ingredientPizza.ToString());
            Guid ingId = _ui.GetGuid("Введите ID ингредиента для добавления: ");
            var ingredient = _ingredientRepo.GetById(ingId);
            if (ingredient == null)
            {
                _ui.PrintError("Ингредиент не найден");
                return;
            }
            pizza.AddIngredient(ingredient);
            _pizzaRepo.Update(pizza);
            _ui.PrintSuccess($"Ингредиент '{ingredient.Name}' добавлен в пиццу '{pizza.Name}'");
            _ui.PrintMessage($"Новая цена пиццы: {pizza.Price}");
        }

        private void RemoveIngredientFromPizza()
        {
            _ui.Clear();
            _ui.ShowHeader("УДАЛЕНИЕ ИНГРЕДИЕНТА ИЗ ПИЦЦЫ");
            ShowAllPizzas(false);
            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                _ui.PrintMessage("Нет пицц для редактирования");
                return;
            }
            Guid pizzaId = _ui.GetGuid("Введите ID пиццы: ");
            var pizza = _pizzaRepo.GetById(pizzaId);
            if (pizza == null)
            {
                _ui.PrintError("Пицца не найдена");
                return;
            }
            if (!pizza.Ingredients.Any())
            {
                _ui.PrintMessage("В этой пицце нет ингредиентов");
                return;
            }
            _ui.PrintMessage($"\nИнгредиенты пиццы '{pizza.Name}':");
            foreach (var ingredientPizza in pizza.Ingredients)
                _ui.PrintEntity(ingredientPizza, ingredientPizza.ToString());
            Guid ingId = _ui.GetGuid("Введите ID ингредиента для удаления: ");
            var ingredient = pizza.Ingredients.FirstOrDefault(i => i.Id == ingId);
            if (ingredient == null)
            {
                _ui.PrintError("Ингредиент не найден в пицце");
                return;
            }
            pizza.RemoveIngredient(ingredient);
            _pizzaRepo.Update(pizza);
            _ui.PrintSuccess($"Ингредиент '{ingredient.Name}' удален из пиццы '{pizza.Name}'");
            _ui.PrintMessage($"Новая цена пиццы: {pizza.Price}");
        }

        private void AddEdgeToPizza()
        {
            _ui.Clear();
            _ui.ShowHeader("ДОБАВЛЕНИЕ БОРТИКА К ПИЦЦЕ");
            ShowAllPizzas(false);
            var pizzas = _pizzaRepo.GetAll().ToList();
            if (!pizzas.Any())
            {
                _ui.PrintMessage("Нет пицц для редактирования");
                return;
            }
            Guid pizzaId = _ui.GetGuid("Введите ID пиццы: ");
            var pizza = _pizzaRepo.GetById(pizzaId);
            if (pizza == null)
            {
                _ui.PrintError("Пицца не найдена");
                return;
            }
            var edges = _edgeRepo.GetAll().ToList();
            if (!edges.Any())
            {
                _ui.PrintMessage("Нет бортиков для добавления");
                return;
            }
            _ui.PrintMessage("\nДоступные бортики:");
            foreach (var edgePizza in edges)
            {
                string compatible = edgePizza.CanBeUsedWithPizza(pizza) ? "Можно" : "Нельзя";
                _ui.PrintEntity(edgePizza, $"{edgePizza} {compatible}");
            }
            Guid edgeId = _ui.GetGuid("Выберите ID бортика: ");
            var edge = _edgeRepo.GetById(edgeId);
            if (edge == null)
            {
                _ui.PrintError("Бортик не найден");
                return;
            }
            try
            {
                pizza.Edge = edge;
                _pizzaRepo.Update(pizza);
                _ui.PrintSuccess($"Бортик '{edge.Name}' добавлен к пицце '{pizza.Name}'");
                _ui.PrintMessage($"Новая цена пиццы: {pizza.Price}");
            }
            catch (Exception ex) { _ui.PrintError(ex.Message); }
        }
    }
}