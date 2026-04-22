using System.Collections.Concurrent;
using DZAuth.Models;

namespace DZAuth.Services;

public class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, User> _users = new(StringComparer.OrdinalIgnoreCase);

    public InMemoryUserStore()
    {
        Create("admin", "admin123", Roles.Admin);
    }

    public User? FindByUsername(string username) =>
        _users.TryGetValue(username, out var user) ? user : null;

    public User Create(string username, string password, string role)
    {
        var user = new User
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = role
        };

        if (!_users.TryAdd(username, user))
            throw new InvalidOperationException($"User '{username}' already exists.");

        return user;
    }

    public bool VerifyPassword(User user, string password) =>
        BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
}
