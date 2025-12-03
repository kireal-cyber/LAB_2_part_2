using PatternsApp.Controllers;
using PatternsApp.Domain;
using PatternsApp.Filters;

namespace PatternsApp.Clients;

public class FlexibleClient : IFlexibleClient
{
    private readonly ISomeEntityController _controller;

    public FlexibleClient(ISomeEntityController controller)
    {
        _controller = controller;
    }

    public IReadOnlyList<SomeEntity> GetByFilter(IEntityFilter filter)
    {
        
        return _controller.GetByFilter(e => filter.IsMatch(e));
    }
}
