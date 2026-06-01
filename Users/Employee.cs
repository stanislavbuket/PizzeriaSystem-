using PizzeriaSystem.Orders;

namespace PizzeriaSystem.Users;

/// <summary>
/// Клас співробітника піцерії (кухаря, кур'єра або менеджера).
/// </summary>
public class Employee(int id, string name, string phone, string role) 
    : User(id, name, phone)
{
    public string Role { get; } = role;

    public void UpdateOrderStatus(Order order, string action)
    {
        ArgumentNullException.ThrowIfNull(order);
        
        switch (action.ToLower())
        {
            case "confirm": order.Confirm(); break;
            case "prepare": order.StartCooking(); break;
            case "ready": order.FinishCooking(); break;
            case "ship": order.Ship(); break;
            case "deliver": order.Deliver(); break;
            case "cancel": order.Cancel(); break;
            default: throw new ArgumentException("Невідома дія.");
        }

        DomainLogger.Log?.Invoke(
            $"[Співробітник] {Role} {Name} (ID: {Id}, Тел: {Phone}) " +
            $"виконав дію «{action}» для замовлення №{order.OrderId}.");
    }
}
