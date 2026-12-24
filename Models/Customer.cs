namespace FlowerShop.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";

        public override string ToString()
        {
            return $"{FirstName} {LastName} ({Login})";
        }
    }
}