namespace ASP_Core_CRUD_Example.Models
{
    public class SalesOrderHeader
    {
        public int Id { get; private set; }

        public string CustomerName { get; private set; } = string.Empty;

        public DateTime OrderDate { get; private set; }

        public decimal TotalAmount { get; private set; }

       
        private readonly List<SalesOrderDetail> _orderDetails = new();
      public  IReadOnlyCollection<SalesOrderDetail> OrderDetails => _orderDetails.AsReadOnly();

        private SalesOrderHeader() { }

        public SalesOrderHeader(string customerName, DateTime orderDate)
        {
            Validate(customerName);
            CustomerName = customerName;
            OrderDate = orderDate;
           
        }
        public void UpdateSalesOrderHeader(string customerName, DateTime orderDate)
        {
            Validate(customerName);
            CustomerName = customerName;
            OrderDate = orderDate;
        }

        private static void Validate(string customerName)
        {
            if(string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("Customer name cannot be empty.");
            if(customerName.Trim().Length >150)
                throw new ArgumentException("Customer name cannot exceed 150 characters.");
        }

        public void AddDetail(SalesOrderDetail detail)
        {
            if (detail == null)
                throw new ArgumentNullException(nameof(detail));
            _orderDetails.Add(detail);
            CalculateTotal();
        }


        // Update Details
        public void UpdateDetails(List<SalesOrderDetail> details)
        {
            if (details == null || details.Count == 0)
                throw new ArgumentException("At least one order detail is required.");
            _orderDetails.Clear();
            foreach (var detail in details)
            {
                _orderDetails.Add(detail);
            }

            CalculateTotal();
        }
        private void CalculateTotal()
        {
            TotalAmount = _orderDetails.Sum(x => x.Amount);
        }
    }
}
