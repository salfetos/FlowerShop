namespace FlowerShop.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public int EmployeeID { get; set; }
        public string OrderDate { get; set; } = "";
        public string Status { get; set; } = "Новый";
        public double TotalAmount { get; set; }

        public override string ToString()
        {
            return $"Заказ #{OrderID} | {OrderDate} | статус: {Status} | сумма: {TotalAmount} руб.";
        }
    }
}