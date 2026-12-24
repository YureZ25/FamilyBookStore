using Data.Context;
using Data.Entities;
using Data.Extensions;
using Data.Repos.Contracts;
using Microsoft.AspNetCore.Identity;
using System.Data;
using System.Data.Common;

namespace Data.Repos
{
    internal class UserRepo : IUserRepo
    {
        private const string SelectUsers = """
            SELECT
                Users.Id,
                Users.UserName,
                Users.NormalizedUserName,
                Users.Email,
                Users.NormalizedEmail,
                Users.PasswordHash,
                Users.SecurityStamp,
                Users.BkspId
            FROM Users
            """;

        private readonly AdoNetDbContext _dbContext;

        public UserRepo(AdoNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<User>> GetAll(CancellationToken cancellationToken)
        {
            var cmd = _dbContext.CreateQuery(Map)
                .WithText(SelectUsers)
                .Build();

            return await cmd.ToList(cancellationToken);
        }

        public Task<User> FindByIdAsync(string userId, CancellationToken cancellationToken)
        {
            return FindByIdAsync(Convert.ToInt32(userId), cancellationToken);
        }

        public async Task<User> FindByIdAsync(int userId, CancellationToken cancellationToken)
        {
            var cmd = _dbContext.CreateQuery(Map)
                .WithText($"{SelectUsers} WHERE Users.Id = @id")
                .WithParameter(e => e.Id, userId)
                .Build();

            return await cmd.FirstOrDefault(cancellationToken);
        }

        public async Task<User> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
        {
            var cmd = _dbContext.CreateQuery(Map)
                .WithText($"{SelectUsers} WHERE Users.NormalizedUserName = @normalizedUserName")
                .WithParameter(e => e.NormalizedUserName, normalizedUserName)
                .Build();

            return await cmd.FirstOrDefault(cancellationToken);
        }

        public async Task<User> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            var cmd = _dbContext.CreateQuery(Map)
                .WithText($"{SelectUsers} WHERE Users.NormalizedEmail = @normalizedEmail")
                .WithParameter(e => e.NormalizedEmail, normalizedEmail)
                .Build();

            return await cmd.FirstOrDefault(cancellationToken);
        }

        public async Task<User> FindByBkspId(string bkspId, CancellationToken cancellationToken)
        {
            var cmd = _dbContext.CreateQuery(Map)
                .WithText($"{SelectUsers} WHERE Users.BkspId = @bkspId")
                .WithParameter(e => e.BkspId, bkspId)
                .Build();

            return await cmd.FirstOrDefault(cancellationToken);
        }

        public async Task<bool> HasPasswordAsync(User user, CancellationToken cancellationToken)
        {
            var cmd = _dbContext.CreateScalarQuery<bool>()
                .WithText("SELECT IIF(PasswordHash IS NOT NULL, 1, 0) FROM Users WHERE Id = @id")
                .WithParameter("id", user.Id)
                .Build();

            return await cmd.Execute(cancellationToken);
        }

        public Task<string> GetUserIdAsync(User user, CancellationToken cancellationToken)
        {
            return Task.FromResult(Convert.ToString(user.Id));
        }

        public Task<string> GetUserNameAsync(User user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.UserName);
        }

        public Task<string> GetNormalizedUserNameAsync(User user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.NormalizedUserName);
        }

        public Task<string> GetPasswordHashAsync(User user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.PasswordHash);
        }

        public Task SetUserNameAsync(User user, string userName, CancellationToken cancellationToken)
        {
            user.UserName = userName;
            return Task.CompletedTask;
        }

        public Task SetNormalizedUserNameAsync(User user, string normalizedName, CancellationToken cancellationToken)
        {
            user.NormalizedUserName = normalizedName;
            return Task.CompletedTask;
        }

        public Task SetPasswordHashAsync(User user, string passwordHash, CancellationToken cancellationToken)
        {
            user.PasswordHash = passwordHash;
            return Task.CompletedTask;
        }

        public Task<string> GetEmailAsync(User user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Email);
        }

        public Task SetEmailAsync(User user, string email, CancellationToken cancellationToken)
        {
            user.Email = email;
            return Task.CompletedTask;
        }

        public Task<string> GetNormalizedEmailAsync(User user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.NormalizedEmail);
        }

        public Task SetNormalizedEmailAsync(User user, string normalizedEmail, CancellationToken cancellationToken)
        {
            user.NormalizedEmail = normalizedEmail;
            return Task.CompletedTask;
        }

        // Not stored: a password can be set only through the link sent to the email, which confirms it.
        public Task<bool> GetEmailConfirmedAsync(User user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.EmailConfirmed);
        }

        public Task SetEmailConfirmedAsync(User user, bool confirmed, CancellationToken cancellationToken)
        {
            user.EmailConfirmed = confirmed;
            return Task.CompletedTask;
        }

        public Task<string> GetSecurityStampAsync(User user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.SecurityStamp);
        }

        public Task SetSecurityStampAsync(User user, string stamp, CancellationToken cancellationToken)
        {
            user.SecurityStamp = stamp;
            return Task.CompletedTask;
        }

        public async Task<IdentityResult> CreateAsync(User user, CancellationToken cancellationToken)
        {
            _dbContext.CreateCommand(user)
                .WithText("""
                INSERT INTO Users (UserName, NormalizedUserName, Email, NormalizedEmail, PasswordHash, SecurityStamp, BkspId)
                VALUES (@userName, @normalizedUserName, @email, @normalizedEmail, @passwordHash, @securityStamp, @bkspId);
                SET @id = SCOPE_IDENTITY();
                """)
                .WithParameter(e => e.Id, ParameterDirection.Output)
                .WithParameter(e => e.UserName)
                .WithParameter(e => e.NormalizedUserName)
                .WithParameter(e => e.Email)
                .WithParameter(e => e.NormalizedEmail)
                .WithParameter(e => e.PasswordHash)
                .WithParameter(e => e.SecurityStamp)
                .WithParameter(e => e.BkspId)
                .Build();

            await _dbContext.SaveChanges(cancellationToken);

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> UpdateAsync(User user, CancellationToken cancellationToken)
        {
            _dbContext.CreateCommand(user)
                .WithText("""
                UPDATE Users
                SET 
                    UserName = @userName, 
                    NormalizedUserName = @normalizedUserName, 
                    Email = @email,
                    NormalizedEmail = @normalizedEmail,
                    PasswordHash = @passwordHash,
                    SecurityStamp = @securityStamp,
                    BkspId = @bkspId
                WHERE Id = @id;
                """)
                .WithParameter(e => e.Id)
                .WithParameter(e => e.UserName)
                .WithParameter(e => e.NormalizedUserName)
                .WithParameter(e => e.Email)
                .WithParameter(e => e.NormalizedEmail)
                .WithParameter(e => e.PasswordHash)
                .WithParameter(e => e.SecurityStamp)
                .WithParameter(e => e.BkspId)
                .Build();

            await _dbContext.SaveChanges(cancellationToken);

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteAsync(User user, CancellationToken cancellationToken)
        {
            _dbContext.CreateCommand(user)
                .WithText("""
                DELETE Users2Stores WHERE UserId = @id;
                DELETE UsersBooksStatuses WHERE UserId = @id;
                DELETE Users WHERE Id = @id;
                """)
                .WithParameter(e => e.Id)
                .Build();

            await _dbContext.SaveChanges(cancellationToken);

            return IdentityResult.Success;
        }

        public void Dispose()
        {
            _dbContext.Dispose();
            GC.SuppressFinalize(this);
        }

        private static User Map(DbDataReader reader)
        {
            return new User
            {
                Id = reader.Map<int>(nameof(User.Id)),
                UserName = reader.Map<string>(nameof(User.UserName)),
                NormalizedUserName = reader.Map<string>(nameof(User.NormalizedUserName)),
                Email = reader.Map<string>(nameof(User.Email)),
                NormalizedEmail = reader.Map<string>(nameof(User.NormalizedEmail)),
                PasswordHash = reader.Map<string>(nameof(User.PasswordHash)),
                SecurityStamp = reader.Map<string>(nameof(User.SecurityStamp)),
                BkspId = reader.Map<string>(nameof(User.BkspId)),
            };
        }
    }
}
