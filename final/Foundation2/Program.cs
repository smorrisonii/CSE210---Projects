using System;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        Order order1 = new Order(
            new List<Product>()
            {
                new Product("Scouter", "9000", 29.99m, 2),
                new Product("Battle Armor", "619", 79.99m, 1)
            },
            new Customer(
                "John Dragonball",
                new Address(
                    "1800 NW Four-Star Lane",
                    "South City",
                    "South District",
                    "Namek"
                )
            )
        );

        Order order2 = new Order(
            new List<Product>()
            {
                new Product("Gi", "314", 34.99m, 2),
                new Product("Power Pole", "276", 69.99m, 1),
            },
            new Customer(
                "Jane Dragonball",
                new Address(
                    "1200 NW Salisbury Drive",
                    "Lehi",
                    "Utah",
                    "USA"
                )
            )
        );

        orders.Add(order1);
        orders.Add(order2);

        foreach (Order order in orders)
        {
            order.DisplayOrder();
        }
    }
}