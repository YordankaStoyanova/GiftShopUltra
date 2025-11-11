using BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public interface IAutentication
    {
        Task CreateUserAsync(string name, string password, string email, Role role);
        Task<User> LogInUserAsync(string email, string password);
        Task<Order> GetUserLastOrder(string userId);
        Task<User> ReadUserAsync(string key);
        Task<IEnumerable<User>> ReadAllUsersAsync();
        Task DeleteUserByNameAsync(string name);
        Task<User> FindUserByNEmailAsync(string name);
    }
}
