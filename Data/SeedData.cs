using Microsoft.EntityFrameworkCore;
using Lab3.Models;

namespace Lab3.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            context.Database.Migrate();

            if (context.Rsvps.Any())
            {
                return;
            }

            context.Rsvps.AddRange(
                new Rsvp
                {
                    FullName = "John Smith",
                    WorkshopTitle = "ASP.NET Core MVC",
                    NeedsAccommodation = true
                },
                new Rsvp
                {
                    FullName = "Jane Doe",
                    WorkshopTitle = "Entity Framework Core",
                    NeedsAccommodation = false
                },
                new Rsvp
                {
                    FullName = "Bob Johnson",
                    WorkshopTitle = "Azure Deployment",
                    NeedsAccommodation = true
                }
            );

            context.SaveChanges();
        }
    }
}