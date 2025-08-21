using BookReviewApi.Domain;
using System.Threading.Tasks;

namespace BookReviewApi.Application
{
    public interface IAuthService
    {
        Task<string> SignupAsync(string email, string password, string name);
        Task<string> LoginAsync(string email, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtProvider _jwtProvider;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(IUserRepository userRepository, IJwtProvider jwtProvider, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _jwtProvider = jwtProvider;
            _passwordHasher = passwordHasher;
        }

        public async Task<string> SignupAsync(string email, string password, string name)
        {
            var existing = await _userRepository.GetByEmailAsync(email);
            if (existing != null) throw new Exception("User already exists");
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = _passwordHasher.Hash(password),
                Name = name,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _userRepository.AddAsync(user);
            return _jwtProvider.GenerateToken(user);
        }

        public async Task<string> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null || !_passwordHasher.Verify(password, user.PasswordHash))
                throw new Exception("Invalid credentials");
            return _jwtProvider.GenerateToken(user);
        }
    }
}
