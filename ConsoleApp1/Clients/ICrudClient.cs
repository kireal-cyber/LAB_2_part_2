using PatternsApp.Domain;

namespace PatternsApp.Clients;

public interface ICrudClient
{
    SomeEntity Create(string name, string description);
    SomeEntity? Read(int id);
    SomeEntity? UpdateName(int id, string newName);
    bool Delete(int id);
}
