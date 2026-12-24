using Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace Data.Repos.Contracts
{
    public interface IUserRepo : IUserPasswordStore<User>, IUserEmailStore<User>, IUserSecurityStampStore<User>
    {
        Task<IEnumerable<User>> GetAll(CancellationToken cancellationToken);
        Task<User> FindByIdAsync(int userId, CancellationToken cancellationToken);
        Task<User> FindByBkspId(string bkspId, CancellationToken cancellationToken);
    }
}
