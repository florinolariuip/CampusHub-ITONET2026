namespace CampusHub.Common.Validation;

public sealed class ValidationErrors
{
    private readonly Dictionary<string, string[]> _errors = new();

    public bool HasErrors => _errors.Count > 0;

    public void Add(string field, string errorMessage)
    {
        // Convert to camelCase to match JSON property names (Title -> title)
        var key = char.ToLowerInvariant(field[0]) + field[1..];

        if (_errors.TryGetValue(key, out var existing))
            _errors[key] = [.. existing, errorMessage];
        else
            _errors[key] = [errorMessage];
    }

    public Dictionary<string, string[]> ToDictionary() => new(_errors);
}
