namespace FlowerShop.Models
{
    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int FlowerID { get; set; }
        public string FlowerName { get; set; } = "";
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }

        public double Total => Quantity * UnitPrice;
    }
}