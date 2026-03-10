using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ECommerceSystem.Models;

class Program
{
    static void Main()
    {
        using var context = new ECommerceContext(
            new DbContextOptionsBuilder<ECommerceContext>()
                .UseSqlServer("Server=.;Database=ECommerceDB;Trusted_Connection=True;")
                .Options);

        var order = new Order
        {
            OrderDate = DateTime.Now,
            CustomerId = 1, 
            OrderDetails = new List<OrderDetail>
            {
                new OrderDetail { ProductId = 1, Quantity = 1 }, 
                new OrderDetail { ProductId = 3, Quantity = 2 }  
            }
        };

        context.Orders.Add(order);
        context.SaveChanges();

        Console.WriteLine("Order added successfully!");

        var orders = context.Orders
            .Include(o => o.OrderDetails)
            .ThenInclude(od => od.Product)
            .Include(o => o.Customer)
            .ToList();

        foreach (var o in orders)
        {
            Console.WriteLine($"Order {o.Id} by {o.Customer.Name} on {o.OrderDate}");
            foreach (var od in o.OrderDetails)
            {
                Console.WriteLine($" - {od.Product.Name}: {od.Quantity}");
            }
        }
    }
}