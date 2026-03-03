namespace PizzaConstructor
{
    public static class ConsoleHelper
    {
        public static int GetInt(string prompt, int minValue, int maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    if (result >= minValue && result <= maxValue)
                        return result;

                    Console.WriteLine($"Ошибка: введите число от {minValue} до {maxValue}");
                }
                else
                {
                    Console.WriteLine($"Ошибка: '{input}' не является числом");
                }
            }
        }

        public static float GetFloat(string prompt, float minValue = 0)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (float.TryParse(input, out float result))
                {
                    if (result >= minValue)
                        return result;

                    Console.WriteLine($"Ошибка: цена не может быть меньше {minValue}");
                }
                else
                {
                    Console.WriteLine($"Ошибка: '{input}' не является числом");
                }
            }
        }

        public static double GetDouble(string prompt, double minValue, double maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (double.TryParse(input, out double result))
                {
                    if (result >= minValue && result <= maxValue)
                        return result;

                    Console.WriteLine($"Ошибка: введите число от {minValue} до {maxValue}");
                }
                else
                {
                    Console.WriteLine($"Ошибка: '{input}' не является числом");
                }
            }
        }

        public static string GetString(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (allowEmpty || !string.IsNullOrWhiteSpace(input))
                    return input ?? "";

                Console.WriteLine("Ошибка: значение не может быть пустым");
            }
        }

        public static Guid GetGuid(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (Guid.TryParse(input, out Guid result))
                    return result;

                Console.WriteLine("Ошибка: некорректный формат ID");
            }
        }

        public static int ShowMenu(string title, params string[] options)
        {
            Console.WriteLine($"{title}");

            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {options[i]}");
            }
            Console.WriteLine("0. Назад");

            return GetInt("Выберите действие: ", 0, options.Length);
        }

        public static void WaitForKey(string message = "Нажмите любую клавишу для продолжения")
        {
            Console.WriteLine(message);
            Console.ReadKey(true);
        }

        public static void ClearWithHeader(string header)
        {
            Console.Clear();
            Console.WriteLine($"{header}\n");
        }

        public static void PrintEntity(Entity entity, string additionalInfo = "")
        {
            Console.WriteLine($"ID: {entity.Id}");
            if (!string.IsNullOrEmpty(additionalInfo))
                Console.WriteLine($"  {additionalInfo}");
        }
    }
}