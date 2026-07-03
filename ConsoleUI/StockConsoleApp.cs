using System;
using System.Collections.Generic;
using ShopStockTool.Models;
using ShopStockTool.Services;

namespace ShopStockTool.ConsoleUI
{
    internal sealed class StockConsoleApp
    {
        private readonly InputReader _inputReader;
        private readonly StockService _stockService;

        public StockConsoleApp()
        {
            _inputReader = new InputReader();
            _stockService = new StockService();
        }

        public void Run()
        {
            while (true)
            {
                ShowMenu();
                int selectedNumber = _inputReader.ReadMenuNumber("番号を選択してください: ");
                Console.WriteLine();

                switch (selectedNumber)
                {
                    case 1:
                        AddProduct();
                        break;
                    case 2:
                        UpdateStock();
                        break;
                    case 3:
                        ShowProducts();
                        break;
                    case 4:
                        ShowTotalStockValue();
                        break;
                    case 5:
                        Console.WriteLine("終了します。");
                        return;
                    default:
                        WriteError("メニューにある番号を入力してください。");
                        break;
                }

                Console.WriteLine();
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("===== 在庫管理システム =====");
            Console.WriteLine("1. 商品登録");
            Console.WriteLine("2. 在庫更新(入荷/出荷)");
            Console.WriteLine("3. 商品一覧表示");
            Console.WriteLine("4. 合計在庫金額の表示");
            Console.WriteLine("5. 終了");
        }

        private void AddProduct()
        {
            Console.WriteLine("--- 商品登録 ---");

            string productId = _inputReader.ReadRequiredText("商品ID: ");

            Product existingProduct;
            if (_stockService.TryFindProduct(productId, out existingProduct))
            {
                WriteError("同じ商品IDがすでに登録されています。");
                ShowProductDetail("登録済みの商品情報", existingProduct);
                return;
            }

            string productName = _inputReader.ReadRequiredText("商品名: ");
            int stockQuantity = _inputReader.ReadNonNegativeInt("在庫数: ");
            decimal unitPrice = _inputReader.ReadNonNegativeDecimal("単価: ");
            int orderCount = _inputReader.ReadNonNegativeInt("発注点: ");

            var product = new Product(productId, productName, stockQuantity, unitPrice, orderCount);

            string message;
            bool succeeded = _stockService.AddProduct(product, out message);
            WriteResult(succeeded, message);
        }

        private void UpdateStock()
        {
            Console.WriteLine("--- 在庫更新 ---");

            if (_stockService.GetProducts().Count == 0)
            {
                WriteError("商品が登録されていません。先に商品登録を行ってください。");
                return;
            }

            Console.WriteLine("1. 入荷(加算)");
            Console.WriteLine("2. 出荷(減算)");
            int updateType = _inputReader.ReadMenuNumber("番号を選択してください: ");

            if (updateType != 1 && updateType != 2)
            {
                WriteError("1 または 2 を入力してください。");
                return;
            }

            string productId = _inputReader.ReadRequiredText("商品ID: ");

            Product product;
            if (!_stockService.TryFindProduct(productId, out product))
            {
                WriteError("指定された商品IDの商品が見つかりません。");
                return;
            }

            Console.WriteLine("対象商品: {0} (現在在庫: {1})", product.ProductName, product.StockQuantity);
            int quantity = _inputReader.ReadNonNegativeInt("数量(0でキャンセル): ");
            if (quantity == 0)
            {
                Console.WriteLine("在庫更新をキャンセルしました。");
                return;
            }

            string message;
            bool succeeded = updateType == 1
                ? _stockService.ReceiveStock(productId, quantity, out message)
                : _stockService.ShipStock(productId, quantity, out message);

            WriteResult(succeeded, message);

            if (succeeded)
            {
                ShowProductDetail("更新後の商品情報", product);
            }
        }

        private void ShowProducts()
        {
            Console.WriteLine("--- 商品一覧 ---");

            IList<Product> products = _stockService.GetProducts();
            if (products.Count == 0)
            {
                Console.WriteLine("商品が登録されていません。");
                return;
            }

            Console.WriteLine("{0,-10} {1,-18} {2,8} {3,10} {4,8} {5,-8}",
                "ID",
                "商品名",
                "在庫数",
                "単価",
                "発注点",
                "状態");
            Console.WriteLine(new string('-', 72));

            foreach (Product product in products)
            {
                Console.Write("{0,-10} {1,-18} {2,8} {3,10} {4,8} ",
                    TrimForList(product.ProductId, 10),
                    TrimForList(product.ProductName, 18),
                    product.StockQuantity,
                    FormatMoney(product.UnitPrice),
                    product.OrderCount);

                if (product.NeedsOrder)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("*要発注*");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("OK");
                }
            }

            Console.WriteLine(new string('-', 72));
            Console.WriteLine("*要発注* は在庫数が発注点を下回っている商品です。");
        }

        private void ShowProductDetail(string title, Product product)
        {
            Console.WriteLine("--- {0} ---", title);
            Console.WriteLine("商品ID: {0}", product.ProductId);
            Console.WriteLine("商品名: {0}", product.ProductName);
            Console.WriteLine("在庫数: {0}", product.StockQuantity);
            Console.WriteLine("単価: {0} 円", FormatMoney(product.UnitPrice));
            Console.WriteLine("発注点: {0}", product.OrderCount);
            Console.WriteLine("状態: {0}", product.NeedsOrder ? "*要発注*" : "OK");
        }

        private void ShowTotalStockValue()
        {
            decimal totalValue = _stockService.GetTotalStockValue();
            Console.WriteLine("--- 合計在庫金額 ---");
            Console.WriteLine("合計在庫金額: {0} 円", FormatMoney(totalValue));
        }

        private static string TrimForList(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            {
                return value;
            }

            return value.Substring(0, maxLength - 1) + ".";
        }

        private static string FormatMoney(decimal value)
        {
            return value.ToString("#,0.##");
        }

        private static void WriteResult(bool succeeded, string message)
        {
            if (succeeded)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }

            Console.WriteLine(message);
            Console.ResetColor();
        }

        private static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
