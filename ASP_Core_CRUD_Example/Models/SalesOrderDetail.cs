namespace ASP_Core_CRUD_Example.Models
{
    public class SalesOrderDetail
    {
        public int Id { get; private set; }

        public int OrderHeaderId { get; private set; }

        public string ProductName { get; private set; } = string.Empty;

        public int Quantity { get; private set; }

        public decimal Price { get; private set; }

        public decimal Amount { get; private set; }

        public SalesOrderHeader? OrderHeader { get; private set; }
       
        private SalesOrderDetail()
        {
        }
        public SalesOrderDetail(string productName,int quantity,decimal price)
        {
            SetProductDetails(productName, quantity, price);
        }

        public void SetProductDetails(string productName,int quantity,decimal price)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name is required.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero.");

            ProductName = productName;
            Quantity = quantity;
            Price = price;
            Amount = quantity * price;
        }
    }
}
