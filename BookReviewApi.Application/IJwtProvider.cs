using BookReviewApi.Domain;

namespace BookReviewApi.Application
{
    public interface IJwtProvider
    {
        string GenerateToken(User user);
    }
}
