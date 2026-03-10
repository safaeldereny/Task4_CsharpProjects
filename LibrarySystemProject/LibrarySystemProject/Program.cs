using System;

namespace LibrarySystemProject
{
    class Program
    {
        static void Main(string[] args)
        {
            using var context = new LibraryContext();

            var author = new Author { Name = "George Orwell", BirthDate = new DateTime(1903, 6, 25) };
            context.Authors.Add(author);
            context.SaveChanges();

            Console.WriteLine("Author added successfully!");
        }
    }
}
