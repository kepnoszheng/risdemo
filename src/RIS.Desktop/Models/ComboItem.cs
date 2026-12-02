namespace RIS.Desktop.Models;

public sealed record ComboItem<T>(T Value, string Text)
{
    public override string ToString() => Text;
}
