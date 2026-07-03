using System;

namespace ShopStockTool.Models
{
    public sealed class Product
    {
        public Product(string productId, string productName, int stockQuantity, decimal unitPrice, int orderCount)
        {
            if (string.IsNullOrWhiteSpace(productId))
            {
                throw new ArgumentException("商品IDは必須です。", "productId");
            }

            if (string.IsNullOrWhiteSpace(productName))
            {
                throw new ArgumentException("商品名は必須です。", "productName");
            }

            if (stockQuantity < 0)
            {
                throw new ArgumentOutOfRangeException("stockQuantity", "在庫数は0以上で入力してください。");
            }

            if (unitPrice < 0)
            {
                throw new ArgumentOutOfRangeException("unitPrice", "単価は0以上で入力してください。");
            }

            if (orderCount < 0)
            {
                throw new ArgumentOutOfRangeException("orderCount", "発注点は0以上で入力してください。");
            }

            ProductId = productId.Trim();
            ProductName = productName.Trim();
            StockQuantity = stockQuantity;
            UnitPrice = unitPrice;
            OrderCount = orderCount;
        }

        public string ProductId { get; private set; }

        public string ProductName { get; private set; }

        public int StockQuantity { get; private set; }

        public decimal UnitPrice { get; private set; }

        public int OrderCount { get; private set; }

        public bool NeedsOrder
        {
            get { return StockQuantity < OrderCount; }
        }

        public decimal StockValue
        {
            get { return StockQuantity * UnitPrice; }
        }

        public void Receive(int quantity)
        {
            EnsurePositiveQuantity(quantity);
            checked
            {
                StockQuantity += quantity;
            }
        }

        public bool CanShip(int quantity)
        {
            EnsurePositiveQuantity(quantity);
            return StockQuantity >= quantity;
        }

        public void Ship(int quantity)
        {
            if (!CanShip(quantity))
            {
                throw new InvalidOperationException("在庫が不足しています。");
            }

            StockQuantity -= quantity;
        }

        private static void EnsurePositiveQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException("quantity", "数量は1以上で入力してください。");
            }
        }
    }
}
