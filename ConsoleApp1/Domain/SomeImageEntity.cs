namespace PatternsApp.Domain;

public class SomeImageEntity : SomeEntity
{
    public string ImageUrl { get; set; } = "";

    public override string ToString()
        => base.ToString() + $", ImageUrl={ImageUrl}";
}
