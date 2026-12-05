namespace TableTap.Models
{
    public class Order
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public int TableId { get; set; }

        public int TableNumber { get; set; }

        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending";

        public string PaymentStatus { get; set; } = "Unpaid";
    }
}