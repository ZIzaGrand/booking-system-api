using BookingSystem.Domain.Enums;
using BookingSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests.Helpers
{
    public static class TestUserHelper
    {
        public static async Task PromoteToAdminAsync(
            IServiceProvider services,
            string email)
        {
            using var scope = services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = await dbContext.Users.FirstAsync(x => x.Email == email.ToLowerInvariant());
            user.Role = UserRole.Admin;

            await dbContext.SaveChangesAsync();
        }
    }
}
