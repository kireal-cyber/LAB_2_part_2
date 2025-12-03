using PatternsApp.Controllers;
using PatternsApp.Domain;
using PatternsApp.Filters;

namespace PatternsApp.ImageApi;

public class ImageEntityApiAdapter : IImageEntityApi
{
    private readonly ISomeEntityController _controller;

    
    private readonly Dictionary<int, string> _imageStore = new();

    public ImageEntityApiAdapter(ISomeEntityController controller)
    {
        _controller = controller;
    }

    public string? GetImage(int id)
    {
        var entity = _controller.GetOne(id);
        if (entity == null) return null;

        return _imageStore.TryGetValue(id, out var url) ? url : null;
    }

    public bool SetImage(int id, string imageUrl)
    {
        var entity = _controller.GetOne(id);
        if (entity == null) return false;

        _imageStore[id] = imageUrl;
        return true;
    }

    public IReadOnlyList<SomeImageEntity> GetEntitiesByFilter(IEntityFilter filter)
    {
        var baseEntities = _controller.GetByFilter(e => filter.IsMatch(e));

        var result = new List<SomeImageEntity>();

        foreach (var e in baseEntities)
        {
            _imageStore.TryGetValue(e.Id, out var url);

            var imgEntity = new SomeImageEntity
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Status = e.Status,
                ImageUrl = url ?? ""
            };

            result.Add(imgEntity);
        }

        return result;
    }
}
