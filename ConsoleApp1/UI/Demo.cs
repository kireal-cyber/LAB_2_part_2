using PatternsApp.Clients;
using PatternsApp.Controllers;
using PatternsApp.Domain;
using PatternsApp.Filters;
using PatternsApp.ImageApi;

namespace PatternsApp.UI;

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("===== DEMO START =====");
        Console.WriteLine();

        RunCrudDemo();       // A) CRUD-клиент (Facade)
        Console.WriteLine();

        RunFlexibleDemo();   // B) Гибкий клиент (Composite)
        Console.WriteLine();

        RunImageApiDemo();   // C) Image API (Adapter)
        Console.WriteLine();

        Console.WriteLine("===== DEMO END =====");
    }

    /// <summary>
    /// A) API-клиент, выполняющий CRUD-операции (паттерн Facade).
    /// </summary>
    private static void RunCrudDemo()
    {
        Console.WriteLine("=== A) CRUD CLIENT (Facade) ===");

        var controller = new SomeEntityController();
        var crud = new CrudClientFacade(controller);

        // CREATE
        var e1 = crud.Create("Car A", "First car");
        var e2 = crud.Create("Car B", "Second car");

        Console.WriteLine("После создания:");
        Console.WriteLine(controller.Print(e1.Id));
        Console.WriteLine(controller.Print(e2.Id));

        // READ
        Console.WriteLine();
        Console.WriteLine("Чтение e1 через CRUD-клиент:");
        var read = crud.Read(e1.Id);
        Console.WriteLine(read);

        // UPDATE
        Console.WriteLine();
        Console.WriteLine("Обновление имени e1 через CRUD-клиент:");
        crud.UpdateName(e1.Id, "Car A (updated)");
        Console.WriteLine(controller.Print(e1.Id));

        // DELETE
        Console.WriteLine();
        Console.WriteLine("Удаление e2 через CRUD-клиент:");
        crud.Delete(e2.Id);
        Console.WriteLine("e2 после Delete: " + controller.Print(e2.Id)); 
    }

    /// <summary>
    /// B) API-клиент с гибкой логикой получения данных (Composite-фильтры).
    /// </summary>
    private static void RunFlexibleDemo()
    {
        Console.WriteLine("=== B) FLEXIBLE CLIENT (Composite filters) ===");

        var controller = new SomeEntityController();
        var crud = new CrudClientFacade(controller);
        var flex = new FlexibleClient(controller);

       
        crud.Create("Car Alpha", "First car");
        crud.Create("Car Beta",  "Second car");
        crud.Create("Truck C",   "Big truck");

        
        controller.SetStatus(3, EntityStatus.Inactive);

        Console.WriteLine("Все сущности:");
        foreach (var s in controller.PrintMany(new[] { 1, 2, 3 }))
            Console.WriteLine(s);

        
        IEntityFilter filter = new AndFilter(
            new StatusFilter(EntityStatus.Active),
            new NameContainsFilter("Car")
        );

        var result = flex.GetByFilter(filter);

        Console.WriteLine();
        Console.WriteLine("Результат фильтра (Active AND Name contains 'Car'):");
        foreach (var e in result)
        {
            Console.WriteLine(e);
        }
    }

    /// <summary>
    /// C) Новое Image API для SomeImageEntity (Adapter к ISomeEntityController).
    /// </summary>
    private static void RunImageApiDemo()
    {
        Console.WriteLine("=== C) IMAGE API (Adapter) ===");

        var controller = new SomeEntityController();
        var crud = new CrudClientFacade(controller);
        var imageApi = new ImageEntityApiAdapter(controller);

        
        var e1 = crud.Create("Car X", "Fast car");
        var e2 = crud.Create("Truck Y", "Heavy truck");
        var e3 = crud.Create("Car Z", "Electric car");

        
        imageApi.SetImage(e1.Id, "https://site.com/carX.png");
        imageApi.SetImage(e2.Id, "https://site.com/truckY.png");

        Console.WriteLine("URL картинок по Id:");
        Console.WriteLine($"Image for {e1.Id}: {imageApi.GetImage(e1.Id)}");
        Console.WriteLine($"Image for {e2.Id}: {imageApi.GetImage(e2.Id)}");
        Console.WriteLine($"Image for {e3.Id}: {imageApi.GetImage(e3.Id)}"); // тут будет null/пусто

        
        IEntityFilter filter = new NameContainsFilter("Car");

        var imageEntities = imageApi.GetEntitiesByFilter(filter);

        Console.WriteLine();
        Console.WriteLine("Entities with images by filter (Name contains 'Car'):");
        foreach (var x in imageEntities)
        {
            Console.WriteLine(x); 
        }
    }
}
