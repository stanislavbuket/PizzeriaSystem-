namespace PizzeriaSystem.Users;

/// <summary>
/// Статична абстракція доменного логування для інверсії залежностей.
/// </summary>
public static class DomainLogger
{
    public static Action<string>? Log { get; set; } = Console.WriteLine;
}

/// <summary>
/// Абстрактний базовий клас користувача системи.
/// </summary>
public abstract class User(int id, string name, string phone)
{
    public int Id { get; } = id;
    public string Name { get; } = name;
    public string Phone { get; } = phone;
}
