using PatternsApp.Domain;

namespace PatternsApp.Filters;

public class AndFilter : IEntityFilter
{
    private readonly IEntityFilter _left;
    private readonly IEntityFilter _right;

    public AndFilter(IEntityFilter left, IEntityFilter right)
    {
        _left = left;
        _right = right;
    }

    public bool IsMatch(SomeEntity e)
        => _left.IsMatch(e) && _right.IsMatch(e);
}
