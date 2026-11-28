using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the OnlineOrdering Project.");

        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Jordan Smith", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Notebook", "NB100", 3.50, 4));
        order1.AddProduct(new Product("Desk Lamp", "DL200", 24.99, 1));
        order1.AddProduct(new Product("Pen Pack", "PP300", 6.25, 2));

        Address address2 = new Address("45 Maple Avenue", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Amara Okafor", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Backpack", "BP400", 39.00, 1));
        order2.AddProduct(new Product("Water Bottle", "WB500", 12.50, 3));

        DisplayOrder(order1);
        DisplayOrder(order2);
    }
    static void DisplayOrder(Order order)
    {
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine($"\nTotal Price: ${order.GetTotalCost():F2}");
        Console.WriteLine("------------------------------\n");
    }
}
 