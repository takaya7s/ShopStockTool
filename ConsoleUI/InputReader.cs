using System;
using System.Globalization;

namespace ShopStockTool.ConsoleUI
{
    internal sealed class InputReader
    {
        public string ReadRequiredText(string label)
        {
            while (true)
            {
                Console.Write(label);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                WriteError("未入力です。もう一度入力してください。");
            }
        }

        public int ReadMenuNumber(string label)
        {
            while (true)
            {
                Console.Write(label);
                string input = Console.ReadLine();

                int value;
                if (int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                WriteError("番号は整数で入力してください。");
            }
        }

        public int ReadNonNegativeInt(string label)
        {
            while (true)
            {
                int value = ReadMenuNumber(label);
                if (value >= 0)
                {
                    return value;
                }

                WriteError("0以上の整数で入力してください。");
            }
        }

        public int ReadPositiveInt(string label)
        {
            while (true)
            {
                int value = ReadMenuNumber(label);
                if (value > 0)
                {
                    return value;
                }

                WriteError("1以上の整数で入力してください。");
            }
        }

        public decimal ReadNonNegativeDecimal(string label)
        {
            while (true)
            {
                Console.Write(label);
                string input = Console.ReadLine();

                decimal value;
                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value) && value >= 0)
                {
                    return value;
                }

                WriteError("0以上の数値で入力してください。");
            }
        }

        private static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
