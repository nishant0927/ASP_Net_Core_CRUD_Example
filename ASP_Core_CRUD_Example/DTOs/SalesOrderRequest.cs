namespace ASP_Core_CRUD_Example.DTOs
{
    public class SalesOrderRequest
    {
        public string CustomerName { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public List<SalesOrderDetailRequest> OrderDetails { get; set; }
            = new();
    }
    public class SalesOrderDetailRequest
    {
        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Price { get; set; }
    }
}
