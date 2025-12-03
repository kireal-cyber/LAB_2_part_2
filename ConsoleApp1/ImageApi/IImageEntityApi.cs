using PatternsApp.Domain;
using PatternsApp.Filters;

namespace PatternsApp.ImageApi;

public interface IImageEntityApi
{
    string? GetImage(int id);
    bool SetImage(int id, string imageUrl);
    IReadOnlyList<SomeImageEntity> GetEntitiesByFilter(IEntityFilter filter);
}
