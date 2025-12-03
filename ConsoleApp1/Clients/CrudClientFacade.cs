using PatternsApp.Controllers;
using PatternsApp.Domain;

namespace PatternsApp.Clients;

public class CrudClientFacade : ICrudClient
{
    private readonly ISomeEntityController _controller;

    public CrudClientFacade(ISomeEntityController controller)
    {
        _controller = controller;
    }

    public SomeEntity Create(string name, string description)
    {
        var entity = new SomeEntity
        {
            Name = name,
            Description = description,
            Status = EntityStatus.Active
        };
        return _controller.Create(entity);
    }

    public SomeEntity? Read(int id)
    {
        return _controller.GetOne(id);
    }

    public SomeEntity? UpdateName(int id, string newName)
    {
        var existing = _controller.GetOne(id);
        if (existing == null) return null;

        existing.Name = newName;
        return _controller.Update(existing);
    }

    public bool Delete(int id)
    {
        return _controller.Delete(id);
    }
}
