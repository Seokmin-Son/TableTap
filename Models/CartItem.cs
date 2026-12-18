namespace TableTap.Models
{
    public class CartItem
    {
        public string MenuItemId { get; set; } = "";

        public string Name { get; set; } = "";

        public decimal Price { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal TotalPrice
        {
            get { return Price * Quantity; }
        }
    }
}