using Data.Entities;
using Data.Repos.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Services
{
    public static class StartupTasks
    {
        /// <summary>
        /// Adds the first user, who sets a password through the email link and then adds the others
        /// </summary>
        public static async Task RunInitialUserStartupTask(this IHost host, IConfiguration configuration)
        {
            var userName = configuration["InitialUser:UserName"];
            var email = configuration["InitialUser:Email"];

            if (string.IsNullOrEmpty(email)) return;

            await using var scope = host.Services.CreateAsyncScope();

            // Checks for any user, so a deleted initial user doesn't come back on restart.
            var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepo>();
            var users = await userRepo.GetAll(CancellationToken.None);
            if (users.Any()) return;

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var result = await userManager.CreateAsync(new User { UserName = userName, Email = email });

            if (!result.Succeeded) throw new InvalidOperationException($"Can't add the initial user: {result}");
        }
    }
}
