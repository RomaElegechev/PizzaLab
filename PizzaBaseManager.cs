namespace PizzaConstructor
{
    public class PizzaBaseManager
    {
        private readonly Repository<PizzaBase> _baseRepo;
        private readonly UserInterface _ui;

        public PizzaBaseManager(Repository<PizzaBase> baseRepo, UserInterface ui)
        {
            _baseRepo = baseRepo;
            _ui = ui;
        }

        public void ManageBases()
        {
            while (true)
            {
                _ui.Clear();
                _ui.ShowHeader("УПРАВЛЕНИЕ ОСНОВАМИ");
                int choice = _ui.ShowMenu("Основы для пиццы",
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
                if (choice != 0) _ui.WaitForKey();
            }
        }

        private void AddBase()
        {
            _ui.Clear();
            _ui.ShowHeader("ДОБАВЛЕНИЕ ОСНОВЫ");
            try
            {
                string name = _ui.GetString("Введите название основы: ");
                if (_baseRepo.GetAll().Any(b => b.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    _ui.PrintError($"Основа с названием '{name}' уже существует!");
                    return;
                }
                decimal price = _ui.GetDecimal("Введите цену: ");
                var pizzaBase = new PizzaBase(name, price);
                _baseRepo.Add(pizzaBase);
                _ui.PrintEntity(pizzaBase, pizzaBase.ToString());
                _ui.PrintSuccess("Основа успешно добавлена!");
            }
            catch (Exception ex) { _ui.PrintError(ex.Message); }
        }

        private void RemoveBase()
        {
            _ui.Clear();
            _ui.ShowHeader("УДАЛЕНИЕ ОСНОВЫ");
            ShowAllBases(false);
            if (!_baseRepo.GetAll().Any())
            {
                _ui.PrintMessage("Нет основ для удаления");
                return;
            }
            Guid id = _ui.GetGuid("Введите ID основы для удаления: ");
            try
            {
                var pizzaBase = _baseRepo.GetById(id);
                if (pizzaBase == null)
                {
                    _ui.PrintError("Основа не найдена");
                    return;
                }
                _baseRepo.Delete(id);
                _ui.PrintSuccess($"Основа '{pizzaBase.Name}' удалена");
            }
            catch (Exception ex) { _ui.PrintError(ex.Message); }
        }

        private void EditBase()
        {
            _ui.Clear();
            _ui.ShowHeader("РЕДАКТИРОВАНИЕ ОСНОВЫ");
            ShowAllBases(false);
            if (!_baseRepo.GetAll().Any())
            {
                _ui.PrintMessage("Нет основ для редактирования");
                return;
            }
            Guid id = _ui.GetGuid("Введите ID основы для редактирования: ");
            var pizzaBase = _baseRepo.GetById(id);
            if (pizzaBase == null)
            {
                _ui.PrintError("Основа не найдена");
                return;
            }
            _ui.PrintMessage($"\nТекущие данные: {pizzaBase}");
            _ui.PrintMessage("(Оставьте поле пустым, чтобы оставить без изменений)\n");
            string newName = _ui.GetString("Новое название: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_baseRepo.GetAll().Any(b => b.Id != id && b.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    _ui.PrintError($"Основа с названием '{newName}' уже существует!");
                    int choice = _ui.ShowMenu("Продолжить редактирование?", "Да, изменить только цену", "Нет, отменить редактирование");
                    if (choice == 2) return;
                }
                else
                    pizzaBase.Name = newName;
            }
            string priceInput = _ui.GetString("Новая цена: ", true);
            if (!string.IsNullOrWhiteSpace(priceInput))
            {
                if (decimal.TryParse(priceInput, out decimal newPrice))
                {
                    try
                    {
                        bool wasClassic = pizzaBase.Name == "Классическое";
                        pizzaBase.Price = newPrice;
                        if (wasClassic || pizzaBase.Name == "Классическое")
                            CheckOtherBasesAfterClassicChange();
                    }
                    catch (Exception ex) { _ui.PrintError(ex.Message); return; }
                }
                else
                {
                    _ui.PrintError("Некорректный формат цены");
                    return;
                }
            }
            _baseRepo.Update(pizzaBase);
            _ui.PrintSuccess($"Основа обновлена: {pizzaBase}");
        }

        private void CheckOtherBasesAfterClassicChange()
        {
            var classicBase = _baseRepo.GetAll().FirstOrDefault(b => b.Name == "Классическое");
            if (classicBase == null) return;
            var otherBases = _baseRepo.GetAll().Where(b => b.Name != "Классическое").ToList();
            bool hasErrors = false;
            foreach (var otherBase in otherBases)
            {
                decimal maxPrice = classicBase.Price * 1.2m;
                if (otherBase.Price > maxPrice)
                {
                    _ui.PrintWarning($"Основа '{otherBase.Name}' (цена: {otherBase.Price}) превышает 20% от новой цены классической основы ({classicBase.Price})");
                    _ui.PrintMessage($"  Максимально допустимая цена: {maxPrice}");
                    hasErrors = true;
                }
            }
            if (hasErrors)
            {
                foreach (var otherBase in otherBases)
                {
                    decimal maxPrice = classicBase.Price * 1.2m;
                    if (otherBase.Price > maxPrice)
                    {
                        otherBase.Price = maxPrice;
                        _baseRepo.Update(otherBase);
                        _ui.PrintMessage($"Цена основы '{otherBase.Name}' снижена до {maxPrice}");
                    }
                }
            }
        }

        public void ShowAllBases(bool showHeader = true)
        {
            _ui.ShowBases(_baseRepo.GetAll(), showHeader);
        }

        private void FilterBases()
        {
            _ui.Clear();
            _ui.ShowHeader("ФИЛЬТР ОСНОВ");
            _ui.PrintMessage("1. Показать классическую основу");
            _ui.PrintMessage("2. Показать основы дороже указанной цены");
            _ui.PrintMessage("3. Показать основы дешевле указанной цены");
            _ui.PrintMessage("4. Показать все основы");
            int choice = _ui.GetInt("Выберите действие: ", 1, 4);
            var bases = _baseRepo.GetAll().ToList();
            switch (choice)
            {
                case 1:
                    var classic = bases.FirstOrDefault(b => b.Name == "Классическое");
                    if (classic != null) _ui.PrintEntity(classic, classic.ToString());
                    else _ui.PrintMessage("Классическая основа не найдена");
                    break;
                case 2:
                    decimal minPrice = _ui.GetDecimal("Введите минимальную цену: ");
                    foreach (var b in bases.Where(b => b.Price > minPrice))
                    {
                        _ui.PrintEntity(b, b.ToString());
                        _ui.PrintMessage("");
                    }
                    break;
                case 3:
                    decimal maxPrice = _ui.GetDecimal("Введите максимальную цену: ");
                    foreach (var b in bases.Where(b => b.Price < maxPrice))
                    {
                        _ui.PrintEntity(b, b.ToString());
                        _ui.PrintMessage("");
                    }
                    break;
                case 4: ShowAllBases(); break;
            }
        }
    }
}