using Microsoft.EntityFrameworkCore;

public static class DbInitializer
{
    public static void Initialize(ApplicationDBContext context)
    {
        context.Database.Migrate();

        if (!context.Clients.Any())
        {
            context.Clients.AddRange(
                new Client { Name = "John Doe", Email = "john@example.com" },
                new Client { Name = "Jane Smith", Email = "jane@example.com" },
                new Client { Name = "Bob Wilson", Email = "bob@example.com" }
            );
            context.SaveChanges();
        }

        if (!context.Books.Any())
        {
            context.Books.AddRange(
                new Book { Title = "Clean Code", Author = "R. Martin", Description = "Software craftsmanship guide" },
                new Book { Title = "Design Patterns", Author = "GoF", Description = "Classic patterns book" },
                new Book { Title = "The Pragmatic Pro", Author = "D. Thomas", Description = "Developer best practices" },
                new Book { Title = "Code Complete", Author = "McConnell", Description = "Software construction" },
                new Book { Title = "Refactoring", Author = "M. Fowler", Description = "Improving existing code" }
            );
            context.SaveChanges();
        }
    }
}
