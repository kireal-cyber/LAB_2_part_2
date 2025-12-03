using PatternsApp.Domain;

namespace PatternsApp.Filters;

public interface IEntityFilter
{
    bool IsMatch(SomeEntity e);
}
