using Delivery.DAL.EF;
using Delivery.Model.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Delivery.DAL.Seed
{
    public static class Seed
    {
        private static readonly Random random = new Random();

        public static async Task Init(IServiceProvider serviceProvider)
        {
            var dbContext = serviceProvider.GetRequiredService<AppDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await ClearDatabaseAsync(dbContext);

            await EnsureRolesAsync(roleManager);
            await CreateUserWithPasswordAsync(userManager, roleManager, GetUsers());
            await AddOrdersWithUsers(dbContext);

            Console.WriteLine("Inicjalizacja zakończona.");
        }

        private static async Task ClearDatabaseAsync(AppDbContext dbContext)
        {
            dbContext.RemoveRange(dbContext.Set<AppUser>());
            dbContext.RemoveRange(dbContext.Set<Order>());

            await dbContext.SaveChangesAsync();
            Console.WriteLine("Wszystkie dane zostały usunięte z bazy danych.");
        }

        private static string GeneratePhoneNumber()
        {
            string phoneNumber = string.Empty;
            for (int i = 0; i < 9; i++)
                phoneNumber += random.Next(0, 10);

            return phoneNumber;
        }

        private static async Task CreateUserWithPasswordAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, List<AppUser> users)
        {
            foreach (var user in users)
            {
                var existingUser = await userManager.FindByEmailAsync(user.Email ?? "");
                if (existingUser == null)
                {
                    var result = await userManager.CreateAsync(user, "Haslo123!");
                    if (result.Succeeded)
                    {
                        string role = user.Email!.Contains("admin") ? "Admin" :
                            user.Email!.Contains("sender") ? "Sender" :
                            user.Email!.Contains("courier") ? "Courier" : "User";

                        await userManager.AddToRoleAsync(user, role);
                    }
                }
            }
        }

        private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "User", "Sender", "Courier" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        private static List<AppUser> GetUsers()
        {
            var users = new List<AppUser>
            {
                new AppUser
                {
                    UserName = "MateuszJanik",
                    FirstName = "Mateusz",
                    LastName = "Janik",
                    Email = "admin1@example.com",
                    PhoneNumber = GeneratePhoneNumber()
                },
                new AppUser
                {
                    UserName = "KamilCzudaj",
                    FirstName = "Kamil",
                    LastName = "Czudaj",
                    Email = "user1@example.com",
                    PhoneNumber = GeneratePhoneNumber()
                },
                new AppUser
                {
                    UserName = "ArturBula",
                    FirstName = "Artur",
                    LastName = "Buła",
                    Email = "user2@example.com",
                    PhoneNumber = GeneratePhoneNumber()
                }
            };

            return users;
        }
        private static async Task AddOrdersWithUsers(AppDbContext dbContext)
        {
            var usersFromDb = await dbContext.AppUsers.ToListAsync();

            var orders = new List<Order>
            {
                new Order {
                    AppUserId = usersFromDb[0].Id,
                    Number = "ORD-001",
                    Confirmed = false,
                    Details = "Order details for ORD-001",
                    Address = "123 Main St, Cityville"
                },
                new Order {
                    AppUserId = usersFromDb[0].Id,
                    Number = "ORD-002",
                    Confirmed = false,
                    Details = "Order details for ORD-002",
                    Address = "456 Oak St, Townsville"
                },
                new Order {
                    AppUserId = usersFromDb[0].Id,
                    Number = "ORD-003",
                    Confirmed = false,
                    Details = "Order details for ORD-003",
                    Address = "789 Pine St, Villageville"
                },
                new Order {
                    AppUserId = usersFromDb[1].Id,
                    Number = "ORD-004",
                    Confirmed = false,
                    Details = "Order details for ORD-004",
                    Address = "321 Elm St, Hamletville"
                },
                new Order {
                    AppUserId = usersFromDb[1].Id,
                    Number = "ORD-005",
                    Confirmed = false,
                    Details = "Order details for ORD-005",
                    Address = "654 Maple St, Boroughville"
                },
                new Order {
                    AppUserId = usersFromDb[1].Id,
                    Number = "ORD-006",
                    Confirmed = false,
                    Details = "Order details for ORD-006",
                    Address = "987 Cedar St, Metropolis"
                },
                new Order {
                    AppUserId = usersFromDb[2].Id,
                    Number = "ORD-007",
                    Confirmed = false,
                    Details = "Order details for ORD-007",
                    Address = "147 Spruce St, Capital City"
                },
                new Order {
                    AppUserId = usersFromDb[2].Id,
                    Number = "ORD-008",
                    Confirmed = false,
                    Details = "Order details for ORD-008",
                    Address = "258 Birch St, Smalltown"
                },
                new Order {
                    AppUserId = usersFromDb[2].Id,
                    Number = "ORD-009",
                    Confirmed = false,
                    Details = "Order details for ORD-009",
                    Address = "369 Walnut St, Bigcity"
                }
            };

            await dbContext.Order.AddRangeAsync(orders);
            await dbContext.SaveChangesAsync();
        }
    }
}