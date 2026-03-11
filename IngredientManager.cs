namespace PizzaConstructor
{
    public class IngredientManager
    {
        private readonly Repository<Ingredient> _ingredientRepo;
        private readonly Repository<Pizza> _pizzaRepo;
        private readonly UserInterface _ui;

        public IngredientManager(Repository<Ingredient> ingredientRepo, Repository<Pizza> pizzaRepo, UserInterface ui)
        {
            _ingredientRepo = ingredientRepo;
            _pizzaRepo = pizzaRepo;
            _ui = ui;
        }

        public void ManageIngredients()
        {
            while (true)
            {
                _ui.Clear();
                _ui.ShowHeader("УПРАВЛЕНИЕ ИНГРЕДИЕНТАМИ");
                int choice = _ui.ShowMenu("Ингредиенты:",
                    "Добавить ингредиент",
                    "Удалить ингредиент",
                    "Редактировать ингредиент",
                    "Показать все ингредиенты",
                    "Сортировать ингредиенты");
                switch (choice)
                {
                    case 1: AddIngredient(); break;
                    case 2: RemoveIngredient(); break;
                    case 3: EditIngredient(); break;
                    case 4: ShowAllIngredients(); break;
                    case 5: SortIngredients(); break;
                    case 0: return;
                }
                if (choice != 0) _ui.WaitForKey();
            }
        }

        private void AddIngredient()
        {
            _ui.Clear();
            _ui.ShowHeader("ДОБАВЛЕНИЕ ИНГРЕДИЕНТА");
            try
            {
                string name = _ui.GetString("Введите название ингредиента: ");
                if (_ingredientRepo.GetAll().Any(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    _ui.PrintError($"Ингредиент с названием '{name}' уже существует!");
                    return;
                }
                decimal price = _ui.GetDecimal("Введите цену: ");
                var ingredient = new Ingredient(name, price);
                _ingredientRepo.Add(ingredient);
                _ui.PrintEntity(ingredient, ingredient.ToString());
                _ui.PrintSuccess("Ингредиент добавлен!");
            }
            catch (Exception ex) { _ui.PrintError(ex.Message); }
        }

        private void RemoveIngredient()
        {
            bool continueRemoving = true;
            while (continueRemoving)
            {
                _ui.Clear();
                _ui.ShowHeader("УДАЛЕНИЕ ИНГРЕДИЕНТА");
                ShowAllIngredients(false);
                if (!_ingredientRepo.GetAll().Any())
                {
                    _ui.PrintMessage("Нет ингредиентов для удаления");
                    return;
                }
                _ui.PrintMessage("\nВведите ID ингредиента для удаления (или введите 0 для выхода):");
                string input = _ui.ReadLine();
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
                            _ui.PrintError("Ингредиент не найден");
                            _ui.WaitForKey();
                            continue;
                        }
                        foreach (var pizza in _pizzaRepo.GetAll())
                        {
                            pizza.RemoveIngredient(ingredient);
                        }
                        _ingredientRepo.Delete(id);
                        _ui.PrintSuccess($"Ингредиент '{ingredient.Name}' удален");
                        int choice = _ui.ShowMenu("Продолжить удаление?", "Да", "Нет");
                        if (choice == 2) continueRemoving = false;
                    }
                    catch (Exception ex)
                    {
                        _ui.PrintError(ex.Message);
                        _ui.WaitForKey();
                    }
                }
                else
                {
                    _ui.PrintError("Некорректный ID");
                    _ui.WaitForKey();
                }
            }
        }

        private void EditIngredient()
        {
            _ui.Clear();
            _ui.ShowHeader("РЕДАКТИРОВАНИЕ ИНГРЕДИЕНТА");
            ShowAllIngredients(false);
            if (!_ingredientRepo.GetAll().Any())
            {
                _ui.PrintMessage("Нет ингредиентов для редактирования");
                return;
            }
            Guid id = _ui.GetGuid("Введите ID ингредиента для редактирования: ");
            var ingredient = _ingredientRepo.GetById(id);
            if (ingredient == null)
            {
                _ui.PrintError("Ингредиент не найден");
                return;
            }
            _ui.PrintMessage($"\nТекущие данные: {ingredient}");
            _ui.PrintMessage("(Оставьте поле пустым, чтобы оставить без изменений)\n");
            string newName = _ui.GetString("Новое название: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_ingredientRepo.GetAll().Any(i => i.Id != id && i.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    _ui.PrintError($"Ингредиент с названием '{newName}' уже существует!");
                    int choice = _ui.ShowMenu("Продолжить редактирование?", "Да, изменить только цену", "Нет, отменить редактирование");
                    if (choice == 2) return;
                }
                else
                {
                    try { ingredient.Name = newName; }
                    catch (Exception ex) { _ui.PrintError(ex.Message); return; }
                }
            }
            string priceInput = _ui.GetString("Новая цена: ", true);
            if (!string.IsNullOrWhiteSpace(priceInput))
            {
                if (decimal.TryParse(priceInput, out decimal newPrice))
                {
                    try { ingredient.Price = newPrice; }
                    catch (Exception ex) { _ui.PrintError(ex.Message); return; }
                }
                else
                {
                    _ui.PrintError("Некорректный формат цены");
                    return;
                }
            }
            _ingredientRepo.Update(ingredient);
            _ui.PrintSuccess($"Ингредиент обновлен: {ingredient}");
        }

        private void ShowAllIngredients(bool showHeader = true)
        {
            _ui.ShowIngredients(_ingredientRepo.GetAll(), showHeader);
        }

        private void SortIngredients()
        {
            _ui.Clear();
            _ui.ShowHeader("СОРТИРОВКА ИНГРЕДИЕНТОВ");
            int choice = _ui.ShowMenu("Выберите тип сортировки",
                "По названию (А-Я)",
                "По названию (Я-А)",
                "По цене (возрастание)",
                "По цене (убывание)");
            IEnumerable<Ingredient> sorted = _ingredientRepo.GetAll();
            switch (choice)
            {
                case 1: sorted = sorted.OrderBy(i => i.Name); _ui.PrintMessage("\nСортировка по названию (А-Я)"); break;
                case 2: sorted = sorted.OrderByDescending(i => i.Name); _ui.PrintMessage("\nСортировка по названию (Я-А)"); break;
                case 3: sorted = sorted.OrderBy(i => i.Price); _ui.PrintMessage("\nСортировка по цене (возрастание)"); break;
                case 4: sorted = sorted.OrderByDescending(i => i.Price); _ui.PrintMessage("\nСортировка по цене (убывание)"); break;
                case 0: return;
            }
            foreach (var ingredient in sorted)
                _ui.PrintEntity(ingredient, ingredient.ToString());
        }
    }
}