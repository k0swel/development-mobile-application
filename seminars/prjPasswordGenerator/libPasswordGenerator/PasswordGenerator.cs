using System.Dynamic;
using System.Numerics;
using System.Security.Cryptography;

namespace libPasswordGenerator
{
    public class PasswordGenerator
    {
        public const string CharLower = "abcdefghijklmnopqrstuvwxyz";
        public const string CharUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public const string CharDigits = "0123456789";
        public const string CharSpecial = "[]<>@#$%";
        /// <summary>
        /// Генерирует пароль из заданного набора символов с заданной длинной.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="chard"></param>
        /// <returns></returns>
        public static string Generator(int length, string chard) {
            var result = new char[length];
            for (int i = 0; i < length; ++i) { 
                int randomIndex = RandomNumberGenerator.GetInt32(0, chard.Length - 1);
                result[i] = chard[randomIndex];
            }
            return new string(result);
        }
        /// <summary>
        /// Генерирует пароль указанной длины из выбранных наборов символов.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="isLower"></param>
        /// <param name="isUpper"></param>
        /// <param name="isDigits"></param>
        /// <param name="isSpecial"></param>
        /// <returns></returns>
        public static string Generator(int length, bool isLower = true, bool isUpper = true, bool isDigits = true, bool isSpecial = false) {
            return Generator(length, BuildCharset(isLower, isUpper, isDigits, isSpecial));
        }
        /// <summary>
        /// Генерирует заданное количество паролей из заданного набора символов
        /// </summary>
        /// <param name="count"></param>
        /// <param name="length"></param>
        /// <param name="chars"></param>
        /// <returns></returns>
        public static string[] GeneratorMany(int count, int length, string chars) {
            var result = new string[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = Generator(length, chars);
            }
            return result;
        }
        public static string[] GeneratorMany(int count, int length, bool isLower = true, bool isUpper = true, bool isDigits = true, bool isSpecial = false)
        {
            return GeneratorMany(count, length, BuildCharset(isLower, isUpper, isDigits, isSpecial));
        }
        private static string BuildCharset(bool isLower, bool isUpper, bool isDigits, bool isSpecial)
        {
            // при помощи тернарных операторов создаём строку символов
            return (isLower ? CharLower : "") + (isUpper ? CharUpper : "") + (isDigits ? CharDigits : "") + (isSpecial ? CharSpecial : " ");
        }
    }
}
