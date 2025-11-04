using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    /// <summary>
    /// In-memory data context.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tables ------------------------------------------
        public DbSet<User> Users               { get; set; }
        public DbSet<DynamicPage> DynamicPages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed a test user
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Seeded User" }
            );

            // Seed a dynamic page
            modelBuilder.Entity<DynamicPage>().HasData(
                new DynamicPage
                {
                    Id = 1,
                    Slug = "contact-form",
                    HtmlCode = @"
                    @model dynamic
                    <form method='post'>
                        <input name='Name' value='@Model.Name' />
                        <button type='submit'>Submit</button>
                    </form>
                    @if (Model.Result != null) {
                        <p>@Model.Result</p>
                    }
                ",
                    ControllerCode = @"
                    public class MyPageController {
                        public object Get(AppDbContext db) {
                            return new { Name = """", Result = (string)null };
                        }
                        public object Post(AppDbContext db, Dictionary<string, string> form) {
                            var name = form[""Name""];
                            db.Users.Add(new User { Name = name });
                            db.SaveChanges();
                            return new { Name = """", Result = $""Saved {name}"" };
                        }
                    }
                ",
                    CreatedAt = new DateTime(2025, 06, 26)
                }
            );
        }
    }
}
