using PatternsApp.Domain;

namespace PatternsApp.Filters;

public class NameContainsFilter : IEntityFilter
{
    private readonly string _substring;

    public NameContainsFilter(string substring)
    {
        _substring = substring;
    }

    public bool IsMatch(SomeEntity e)
        => e.Name.Contains(_substring, StringComparison.OrdinalIgnoreCase);
}
