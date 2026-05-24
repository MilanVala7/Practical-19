namespace Practical19.Services.Interfaces
{
    public interface IUserService
    {
        /// <summary>Returns all registered users.</summary>
        Task<IList<User>> GetAllUsersAsync();

        /// <summary>Finds a user by email address.</summary>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>Returns the roles assigned to a user.</summary>
        Task<IList<string>> GetUserRolesAsync(User user);
    }
}
