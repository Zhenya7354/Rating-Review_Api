using Rating.ReviewApi.Models;

namespace Rating.ReviewApi.Services
{
    public interface IAuthService
    {
        public Task<User?> RegisterAsync(UserDto request);
        public Task<string?> LoginAsync(UserDto request);
    }
}
