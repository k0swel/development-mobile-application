using libPasswordGenerator;
using System.Runtime.InteropServices;

namespace password_generator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Генератор паролей===");
            while (true) {
                Console.WriteLine("Главное меню:");
                Console.WriteLine("1 - Создать одиночный пароль");
                Console.WriteLine("2 - Создать несколько паролей");
                Console.WriteLine("0 - Выход");

                Console.Write("Выберите опцию: ");
                var input = Console.ReadLine();
                if (input == "1")
                {
                    Console.WriteLine(CreatePasswordOne());
                }
                else if (input == "2") {
                    Console.WriteLine(CreatePasswordMany());
                }
                else if (input == "0")
                {
                    Console.WriteLine(CreatePasswordMany());
                }
            }
        }

        private static string CreatePasswordOne()
        {
            Console.WriteLine("Настройка генератора пароля");
            int length = ReadNumber("Длина пароля", DefaultParameter: 12, minValue: 5,  maxValue: 50);
            bool isLower = ReadYesNo("Использовать строчные буквы", DefaultParameter: true);
            bool isUpper = ReadYesNo("Использовать заглавные буквы", DefaultParameter: true);
            bool isDigits = ReadYesNo("Использовать цифры", DefaultParameter: true);
            bool isSpecial = ReadYesNo("Использовать специальные символы", DefaultParameter: true);

            var password = PasswordGenerator.Generator(length: length, isLower: isLower, isUpper: isUpper, isDigits: isDigits, isSpecial: isSpecial);
            return password;
        }

        private static bool ReadYesNo(string v, bool DefaultParameter)
        {
            while (true) {
                var hint = DefaultParameter ? "Y/n" : "y/N";
                Console.Write($"{v} [{hint}]: ");
                var input = Console.ReadLine()?.Trim().ToUpper();
                if (string.IsNullOrEmpty(input)) {
                    return DefaultParameter;
                }
                if (input == "Y") {
                    return true;
                }
                if (input == "N") {
                    return false;
                }
                Console.WriteLine($"Ошибка. Введите Y или N или просто нажать на Enter.");
            }
        }

        private static int ReadNumber(string v, int DefaultParameter, int minValue = 1, int maxValue = 100)
        {
            while (true)
            {
                Console.Write($"{v} ({minValue}..{maxValue}) [{DefaultParameter}]");
                var number = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(number)) {
                    return DefaultParameter;
                }
                if (int.TryParse(number, out int numberInt) && numberInt >= minValue && numberInt <= maxValue) {
                    return numberInt;
                }
                Console.WriteLine($"Ошибка. Введите целое число в диапазоне от {minValue} до {maxValue}.");
            }
        }

        private static string CreatePasswordMany()
        {
            Console.WriteLine("Настройка генератора пароля");
            int count = ReadNumber("Количество паролей", DefaultParameter: 5);
            int length = ReadNumber("Длина пароля", DefaultParameter: 12, minValue: 5, maxValue: 50);
            bool isLower = ReadYesNo("Использовать строчные буквы", DefaultParameter: true);
            bool isUpper = ReadYesNo("Использовать заглавные буквы", DefaultParameter: true);
            bool isDigits = ReadYesNo("Использовать цифры", DefaultParameter: true);
            bool isSpecial = ReadYesNo("Использовать специальные символы", DefaultParameter: true);

            var password = PasswordGenerator.GeneratorMany(count: count, length: length, isLower: isLower, isUpper: isUpper, isDigits: isDigits, isSpecial: isSpecial);
            return string.Join(Environment.NewLine, password);
        }
    }
}
