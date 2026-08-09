using System.Collections.Concurrent;
using System.Security.Cryptography;

public interface IProfileStore
{
    Profile Create(string name, string headline, IReadOnlyList<string> skills);

    Profile? GetById(string id);
}

public sealed class InMemoryProfileStore : IProfileStore
{
    private readonly ConcurrentDictionary<string, Profile> _profiles = new();

    public Profile Create(string name, string headline, IReadOnlyList<string> skills)
    {
        while (true)
        {
            var id = GenerateUrlSafeId();
            var profile = new Profile(id, name, headline, skills);

            if (_profiles.TryAdd(id, profile))
            {
                return profile;
            }
        }
    }

    public Profile? GetById(string id) =>
        _profiles.TryGetValue(id, out var profile) ? profile : null;

    private static string GenerateUrlSafeId()
    {
        var bytes = RandomNumberGenerator.GetBytes(12);

        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}
