namespace FlowerShop.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Position { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = ""; // Admin или Manager

        public override string ToString()
        {
            return $"{FirstName} {LastName} ({Position})";
        }
    }
}