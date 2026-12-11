using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace RotTra.Models
{
    [Table("Drinks")]
    public class Drink
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        public int Price { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string Alt { get; set; }
        public string Position { get; set; }
        public bool Extra { get; set; }
    }

    [Table("Toppings")]
    public class Topping
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
    }

    [Table("Customers")]
    public class Customer
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public byte[] Salt { get; set; }
        public byte[] PasswordHash { get; set; }
    }

    [Table("Orders")]
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Guid RequestKey { get; set; }
        [Column(TypeName = "datetime2")]
        public DateTime CreatedUtc { get; set; }
        public int Total { get; set; }
        public ICollection<OrderLine> Lines { get; set; } = new List<OrderLine>();
    }

    [Table("OrderLines")]
    public class OrderLine
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int DrinkId { get; set; }
        public string Name { get; set; }
        public int UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string ToppingsJson { get; set; }
    }

    public sealed class Store : DbContext
    {
        static Store() => Database.SetInitializer<Store>(null);
        public Store() : base("name=RotTraStore") { }
        public DbSet<Drink> Drinks { get; set; }
        public DbSet<Topping> Toppings { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
    }

    public sealed class Storefront
    {
        public List<Drink> Drinks { get; set; }
        public List<Topping> Toppings { get; set; }
    }
}