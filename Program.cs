using System;
using System.Text;
using ShopStockTool.ConsoleUI;

namespace ShopStockTool
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var app = new StockConsoleApp();
            app.Run();
        }
    }
}
