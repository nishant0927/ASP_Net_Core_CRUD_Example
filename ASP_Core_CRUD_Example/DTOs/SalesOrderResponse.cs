namespace ASP_Core_CRUD_Example.DTOs
{
    public class SalesOrderResponse
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public List<SalesOrderDetailResponse> OrderDetails { get; set; }
            = new();
    }

    public class SalesOrderDetailResponse
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal Amount { get; set; }
    }
}
