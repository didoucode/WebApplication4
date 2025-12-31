namespace WebApplication4.Models
{
    public class CartSessionItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }


        //  AJOUTER ImageUrl pour Redis
        public string? ImageUrl { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
