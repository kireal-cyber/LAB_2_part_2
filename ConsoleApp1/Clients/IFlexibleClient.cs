using PatternsApp.Domain;
using PatternsApp.Filters;

namespace PatternsApp.Clients;

public interface IFlexibleClient
{
    IReadOnlyList<SomeEntity> GetByFilter(IEntityFilter filter);
}
