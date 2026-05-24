namespace Practical19.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;

        public UserService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IList<User>> GetAllUsersAsync()
            => await _userManager.Users.ToListAsync();

        public async Task<User?> GetByEmailAsync(string email)
            => await _userManager.FindByEmailAsync(email);

        public async Task<IList<string>> GetUserRolesAsync(User user)
            => await _userManager.GetRolesAsync(user);
    }
}
