namespace PizzaConstructor
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var ui = new UserInterface();
            var ingredientRepo = new Repository<Ingredient>();
            var baseRepo = new Repository<PizzaBase>();
            var pizzaRepo = new Repository<Pizza>();
            var edgeRepo = new Repository<PizzaEdge>();
            var orderRepo = new OrderRepository();

            var ingredientManager = new IngredientManager(ingredientRepo, pizzaRepo, ui);
            var baseManager = new PizzaBaseManager(baseRepo, ui);
            var edgeManager = new PizzaEdgeManager(edgeRepo, ingredientRepo, pizzaRepo, ui);
            var pizzaManager = new PizzaManager(pizzaRepo, baseRepo, ingredientRepo, edgeRepo, ui);
            var orderManager = new OrderManager(orderRepo, pizzaRepo, baseRepo, ingredientRepo, edgeRepo, ui);

            while (true)
            {
                ui.Clear();
                ui.ShowHeader("ГЛАВНОЕ МЕНЮ");
                int choice = ui.ShowMenu("Список действий: ",
                    "Управление ингредиентами",
                    "Управление основами",
                    "Управление бортиками",
                    "Управление пиццами",
                    "Управление заказами");

                switch (choice)
                {
                    case 1: 
                        ingredientManager.ManageIngredients(); 
                        break;
                    case 2: 
                        baseManager.ManageBases(); 
                        break;
                    case 3: 
                        edgeManager.ManageEdges(); 
                        break;
                    case 4: 
                        pizzaManager.ManagePizzas(); 
                        break;
                    case 5: 
                        orderManager.ManageOrders(); 
                        break;
                    case 0:
                        Console.WriteLine("Программа успешно завершена!");
                        return;
                }
            }
        }
    }
}