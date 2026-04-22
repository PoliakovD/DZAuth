using DZAuth.Models;

namespace DZAuth.Services;

public interface IUserStore
{
    User? FindByUsername(string username);
    User Create(string username, string password, string role);
    bool VerifyPassword(User user, string password);
}
