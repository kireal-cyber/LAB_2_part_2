using PatternsApp.Domain;

namespace PatternsApp.Controllers;

public interface ISomeEntityController
{
    SomeEntity Create(SomeEntity entity);
    SomeEntity? Update(SomeEntity entity);

    SomeEntity? GetOne(int id);
    IReadOnlyList<SomeEntity> GetMany(IEnumerable<int> ids);
    IReadOnlyList<SomeEntity> GetByFilter(Func<SomeEntity, bool> predicate);

    bool Delete(int id);
    int DeleteMany(IEnumerable<int> ids);

    string? Print(int id);
    IReadOnlyList<string> PrintMany(IEnumerable<int> ids);

    bool SetStatus(int id, EntityStatus newStatus);
    bool Activate(int id);
    bool Deactivate(int id);
}
