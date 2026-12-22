
using System;

namespace FlowerShop
{
    class Program
    {
        static void Main(string[] args)
        {
            Database database = new Database();

            database.CreateDatabase();

            Console.WriteLine("База данных FlowerShop успешно создана!");
            Console.ReadKey();
        }
    }
}
