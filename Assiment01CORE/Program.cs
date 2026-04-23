using Microsoft.EntityFrameworkCore;
using System;

namespace Assiment01CORE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new DPCOntext())
            {
                
                context.Database.EnsureCreated();

                var category = new Category
                {
                    Name = "Programming",
                    Description = "Programming Books",
                    IsActive = true
                };

               
                var author = new Auther
                {
                    FirstName = "Ali",
                    LastName = "Ahmed",
                    Email = "ali@test.com",
                    bio = "Writer",
                    DateOfBirth = new DateTime(1990, 1, 1)
                };

                // 🟢 إنشاء Book
                var book = new Book
                {
                    Title = "C# Basics",
                    Ispn = "123456789",
                    price = 100,
                    page = 300,
                    yearpubliched = 2024,
                    IsInStock = true
                };

               
                context.Categories.Add(category);
                context.Books.Add(book);
                context.Authers.Add(author);


                context.SaveChanges();

                Console.WriteLine("Suiiiiiiiiiii");
            }

            Console.ReadKey();
        }
    }
}