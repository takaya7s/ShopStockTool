using System;
using System.Collections.Generic;
using System.Linq;
using ShopStockTool.Models;

namespace ShopStockTool.Services
{
    public sealed class StockService
    {
        private readonly Dictionary<string, Product> _products =
            new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);

        public bool AddProduct(Product product, out string message)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product");
            }

            if (_products.ContainsKey(product.ProductId))
            {
                message = "同じ商品IDがすでに登録されています。";
                return false;
            }

            _products.Add(product.ProductId, product);
            message = "商品を登録しました。";
            return true;
        }

        public bool TryFindProduct(string productId, out Product product)
        {
            if (string.IsNullOrWhiteSpace(productId))
            {
                product = null;
                return false;
            }

            return _products.TryGetValue(productId.Trim(), out product);
        }

        public IList<Product> GetProducts()
        {
            return _products.Values
                .OrderBy(product => product.ProductId)
                .ToList();
        }

        public bool ReceiveStock(string productId, int quantity, out string message)
        {
            Product product;
            if (!TryFindProduct(productId, out product))
            {
                message = "指定された商品IDの商品が見つかりません。";
                return false;
            }

            product.Receive(quantity);
            message = "入荷を登録しました。";
            return true;
        }

        public bool ShipStock(string productId, int quantity, out string message)
        {
            Product product;
            if (!TryFindProduct(productId, out product))
            {
                message = "指定された商品IDの商品が見つかりません。";
                return false;
            }

            if (!product.CanShip(quantity))
            {
                message = string.Format(
                    "在庫不足です。現在在庫: {0}, 出荷数: {1}。処理を中止しました。",
                    product.StockQuantity,
                    quantity);
                return false;
            }

            product.Ship(quantity);
            message = "出荷を登録しました。";
            return true;
        }

        public decimal GetTotalStockValue()
        {
            return _products.Values.Sum(product => product.StockValue);
        }
    }
}
