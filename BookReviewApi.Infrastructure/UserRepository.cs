using BookReviewApi.Domain;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace BookReviewApi.Infrastructure
{
    public class UserRepository : IUserRepository
    {
        private static readonly ConcurrentDictionary<string, User> _users = new();

        public Task<User> GetByEmailAsync(string email)
        {
            _users.TryGetValue(email, out var user);
            return Task.FromResult(user);
        }

        public Task<User> GetByIdAsync(Guid id)
        {
            var user = _users.Values.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(user);
        }

        public Task AddAsync(User user)
        {
            _users[user.Email] = user;
            return Task.CompletedTask;
        }
    }
}
