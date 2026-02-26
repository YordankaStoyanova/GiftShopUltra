using BusinessLayer;
using DataLayer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
namespace Seeder
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                var options = new IdentityOptions();
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 5;

                var builder = new DbContextOptionsBuilder<GiftShopUltraDbContext>();
                builder.UseSqlite("DataSource=../../../../DataLayer/gift_shop_ultra.db3");

                var dbContext = new GiftShopUltraDbContext(builder.Options);
                var userManager = new UserManager<User>(
                    new UserStore<User>(dbContext), Options.Create(options),
                    new PasswordHasher<User>(), new List<IUserValidator<User>> { new UserValidator<User>() },
                    new List<IPasswordValidator<User>>(), new UpperInvariantLookupNormalizer(),
                    new IdentityErrorDescriber(), new ServiceCollection().BuildServiceProvider(),
                    new Logger<UserManager<User>>(new LoggerFactory())
                );

                var identityContext = new IdentityContext(dbContext, userManager);

                dbContext.Roles.Add(new IdentityRole("Administrator") { NormalizedName = "ADMINISTRATOR" });
                dbContext.Roles.Add(new IdentityRole("User") { NormalizedName = "USER" });
                await dbContext.SaveChangesAsync();
                Console.WriteLine("Roles added succssfully!");
                var user = new User("admin", "admincho@abv.bg");
                await identityContext.CreateUserAsync("admin", "admin", "admin@abv.bg", Role.Administrator);

                Console.WriteLine("Admin account added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
