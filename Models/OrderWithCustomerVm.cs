namespace CRUDMongo.Models
{
    public class OrderWithCustomerVm
    {
        public string? Id { get; set; }
        public string? Product { get; set; }
        public decimal Amount { get; set; }

        public string? CustomerName { get; set; }
    }

    public class OrderJoinResult : Order
    {
        public Customer CustomerData { get; set; }
    }
}
