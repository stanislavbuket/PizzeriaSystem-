namespace PizzeriaSystem.Menu;

/// <summary>
/// Клас піци з підтримкою кастомізації інгредієнтів.
/// </summary>
public class Pizza(
    int itemId, 
    string name, 
    double basePrice, 
    string size, 
    string crustType, 
    List<string> toppings) 
    : MenuItem(itemId, name, basePrice + 
        (size == "Середня" ? 40.0 : size == "Велика" ? 80.0 : 0.0))
{
    public string Size { get; } = size;
    public string CrustType { get; } = crustType;
    public List<string> Toppings { get; } = [..toppings];

    public void AddTopping(string topping, double price = 25.0)
    {
        Toppings.Add(topping);
        Price += price;
        Users.DomainLogger.Log?.Invoke(
            $"[Кастомізація] До піци «{Name}» додано: " +
            $"{topping} (+{price} грн).");
    }
}
