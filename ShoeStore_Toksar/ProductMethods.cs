namespace ShoeStore_Toksar
{
    public partial class Products
    {
        /// <summary>
        /// Метод 1
        /// </summary>
        public bool IsBigDiscount()
        {
            return this.Discount > 15;
        }

        /// <summary>
        /// Метод 2
        /// </summary>
        public bool IsOnSale()
        {
            return this.Discount > 0;
        }

        /// <summary>
        /// Метод 3
        /// </summary>
        public decimal? GetDiscountedPrice()
        {
            if (this.Discount > 0)
            {
                return this.Price - (this.Price * this.Discount / 100);
            }
            return this.Price;
        }

        /// <summary>
        /// Метод 4
        /// </summary>
        public bool IsOutOfStock()
        {
            return this.StockQty == 0;
        }

        public bool IsBigDiscountProperty => this.Discount > 15;
        public bool IsOnSaleProperty => this.Discount > 0;
        public decimal? DiscountedPriceProperty => this.Discount > 0
            ? this.Price - (this.Price * this.Discount / 100)
            : this.Price;
        public bool IsOutOfStockProperty => this.StockQty == 0;
    }
}