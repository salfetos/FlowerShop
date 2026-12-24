using Xunit;
using FlowerShop.Models;
using FlowerShop;

namespace FlowersShop.Tests
{
    public class ShopTests
    {
        [Fact]
        public void Cart_AddAndTotal_Works()
        {
            var cart = new Cart();
            var flower = new Flower { FlowerID = 1, Name = "Роза", Price = 150, Stock = 10 };

            cart.Add(flower, 2);
            cart.Add(flower, 3);

            Assert.Single(cart.Items);
            Assert.Equal(5, cart.Items[0].Quantity);
            Assert.Equal(750, cart.GetTotal());
        }

        [Fact]
        public void Cart_Remove_Works()
        {
            var cart = new Cart();
            var flower = new Flower { FlowerID = 1, Name = "Роза", Price = 150, Stock = 10 };
            cart.Add(flower, 2);

            cart.Remove(1);

            Assert.True(cart.IsEmpty);
            Assert.Equal(0, cart.GetTotal());
        }

        [Fact]
        public void Database_LoginCustomer_WrongPassword_ReturnsNull()
        {
            var db = new Database();
            db.CreateDatabase();
            db.SeedData();

            var result = db.LoginCustomer("ivan", "wrong_pass");
            Assert.Null(result);
        }
    }
}