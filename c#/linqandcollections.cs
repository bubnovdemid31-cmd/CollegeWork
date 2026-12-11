using System;
using System.Collections.Generic;
using System.Linq;

namespace LInq
{
    class Program
    {
        static void Main()
        {
            var products = new List<Product>
            {
                new() { Id = 1, Name = "Laptop", Category = "Electro", Price = 1200 },
                new() { Id = 2, Name = "Muse", Category = "Electro", Price = 30 },
                new() { Id = 3, Name = "Chair", Category = "furniture", Price = 150 },
                new() { Id = 4, Name = "Table", Category = "furniture", Price = 300 },
                new() { Id = 5, Name = "Keyboard", Category = "Electro", Price = 80 },
                new() { Id = 6, Name = "Monitor", Category = "Electro", Price = 400 },
            };
            var orders = new List<Order>
            {
                new() { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
                new() { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 3 },
                new() { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 2 },
                new() { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
                new() { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 2 },
                new() { Id = 6, CustomerName = "John", ProductId = 2, Quantity = 5 },
                new() { Id = 7, CustomerName = "Alex", ProductId = 5, Quantity = 1 }
            };

            var result = products.Where(p => p.Price > 100).OrderByDescending(p => p.Price).ToList();

            Console.WriteLine("Товары дороже 100, по убыванию цены:");
            foreach (var p in result)
            {
                Console.WriteLine($"{p.Name} — {p.Price}");
            }

            var names = products.OrderBy(p => p.Name).Select(p => p.Name).ToList();
            Console.WriteLine("Товары В алфавитном порядке");

            foreach (var name in names)
            {
                Console.WriteLine(name);
            }

            var uniqueCustomers = orders.Select(o => o.CustomerName).Distinct().ToList();
            Console.WriteLine("Уникальные покупатели");
            foreach (var name in uniqueCustomers)
            {
                Console.WriteLine(name);
            }

            var categoryStats = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(p => p.Price)
                })
                .ToList();

            Console.WriteLine("Товары по категориям:");
            foreach (var item in categoryStats)
            {
                Console.WriteLine($"{item.Category}: {item.Count} шт., средняя цена {item.AveragePrice:F2}");
            }

            var orderDetails = orders
                .Join(
                    products,
                    o => o.ProductId,
                    p => p.Id,
                    (o, p) => new
                    {
                        o.CustomerName,
                        p.Name,
                        o.Quantity,
                        Total = p.Price * o.Quantity
                    })
                .ToList();

            Console.WriteLine("Заказы:");
            foreach (var item in orderDetails)
            {
                Console.WriteLine($"{item.CustomerName} — {item.Name}, кол-во {item.Quantity}, стоимость {item.Total}");
            }
        }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
    }
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}

namespace lecture
{
    class Program
    {
        static void Main()
        {
            var books = new List<Book>
            {
                new() { Id = 1, Title = "Война и мир", Author = "Толстой" },
                new() { Id = 2, Title = "Преступление и наказание", Author = "Достоевский" },
                new() { Id = 3, Title = "Мастер и Маргарита", Author = "Булгаков" },
                new() { Id = 4, Title = "Отцы и дети", Author = "Тургенев" }
            };

            var issuedBooks = new Dictionary<int, string>
            {
                { 1, "Alex" },
                { 2, "Maria" },
                { 3, "John" }
            };

            var readers = new HashSet<string>
            {
                "Alex",
                "Maria",
                "John",
                "Alex"
            };

            Console.WriteLine("Каталог книг:");
            foreach (var book in books)
            {
                Console.WriteLine($"{book.Id} — {book.Title}, {book.Author}");
            }

            Console.WriteLine("Выданные книги:");
            foreach (var pair in issuedBooks)
            {
                var book = books.Find(b => b.Id == pair.Key);
                Console.WriteLine($"{book.Title} — {pair.Value}");
            }

            Console.WriteLine("Читатели:");
            foreach (var reader in readers)
            {
                Console.WriteLine(reader);
            }
        }
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
    }
}