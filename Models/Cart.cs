using System.Collections.Generic;
using System.Linq;

namespace FlowerShop.Models
{
    public class Cart
    {
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public void Add(Flower flower, int quantity)
        {
            var existing = Items.FirstOrDefault(i => i.FlowerID == flower.FlowerID);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                Items.Add(new OrderItem
                {
                    FlowerID = flower.FlowerID,
                    FlowerName = flower.Name,
                    Quantity = quantity,
                    UnitPrice = flower.Price
                });
            }
        }

        public void Remove(int flowerId)
        {
            Items.RemoveAll(i => i.FlowerID == flowerId);
        }

        public void Clear()
        {
            Items.Clear();
        }

        public double GetTotal()
        {
            return Items.Sum(i => i.Total);
        }

        public bool IsEmpty => Items.Count == 0;
    }
}