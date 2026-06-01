namespace PizzeriaSystem.Menu;

/// <summary>
/// Базовий клас для всіх позицій у меню піцерії.
/// </summary>
public class MenuItem(int itemId, string name, double price)
{
    public int ItemId { get; } = itemId;
    public string Name { get; } = name;
    public double Price { get; protected set; } = price;
}
