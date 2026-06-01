using PizzeriaSystem.Orders;

namespace PizzeriaSystem.Users;

/// <summary>
/// Клас клієнта піцерії з лояльністю та історією замовлень.
/// </summary>
public class Customer(int id, string name, string phone, string address) 
    : User(id, name, phone)
{
    public string Address { get; } = address;
    public int LoyaltyPoints { get; private set; }
    public List<Order> History { get; } = [];

    public void PlaceOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        order.CalculateTotal();
        order.Place();
        History.Add(order);
        LoyaltyPoints += (int)(order.TotalPrice * 0.1);
        DomainLogger.Log?.Invoke(
            $"[Клієнт] {Name} оформив замовлення №{order.OrderId} " +
            $"на суму {order.TotalPrice:F2} грн.");
    }
}
