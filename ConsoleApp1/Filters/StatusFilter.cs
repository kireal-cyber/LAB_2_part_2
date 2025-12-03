using PatternsApp.Domain;

namespace PatternsApp.Filters;

public class StatusFilter : IEntityFilter
{
    private readonly EntityStatus _status;

    public StatusFilter(EntityStatus status)
    {
        _status = status;
    }

    public bool IsMatch(SomeEntity e) => e.Status == _status;
}
