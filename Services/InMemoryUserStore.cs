using System.Collections.Concurrent;
using UserManagementApi.Models;

namespace UserManagementApi.Services;

public sealed class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<Guid, User> _users = new();

    public IReadOnlyCollection<User> GetAll() => _users.Values.OrderBy(u => u.Name).ToList();

    public User? GetById(Guid id) => _users.GetValueOrDefault(id);

    public User Create(CreateUserRequest request)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        _users[user.Id] = user;
        return user;
    }

    public User? Update(Guid id, UpdateUserRequest request)
    {
        if (!_users.TryGetValue(id, out var existing))
            return null;

        existing.Name = request.Name.Trim();
        existing.Email = request.Email.Trim();
        return existing;
    }

    public bool Delete(Guid id) => _users.TryRemove(id, out _);
}
