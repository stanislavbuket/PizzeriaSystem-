using PizzeriaSystem.Menu;

namespace PizzeriaSystem.Orders;

/// <summary>
/// Строго типізовані стани життєвого циклу замовлення.
/// </summary>
public enum OrderState 
{ 
    Created, 
    Placed, 
    Confirmed, 
    Preparing, 
    Ready, 
    InTransit, 
    Delivered, 
    Cancelled 
}

/// <summary>
/// Клас замовлення піцерії, що реалізує скінченний автомат станів.
/// </summary>
public class Order(int orderId)
{
    public int OrderId { get; } = orderId;
    public OrderState State { get; private set; } = OrderState.Created;
    public string Status => State.ToString();
    public DateTime OrderDate { get; } = DateTime.Now;
    public List<MenuItem> Items { get; } = [];
    public double TotalPrice => CalculateTotal();

    public void AddItem(MenuItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Items.Add(item);
        Users.DomainLogger.Log?.Invoke(
            $"[Кошик] До №{OrderId} додано: " +
            $"«{item.Name}» ({item.Price:F2} грн).");
    }

    public double CalculateTotal() => Items.Sum(item => item.Price);

    public void Place() => 
        TransitionTo(OrderState.Placed, OrderState.Created);
    public void Confirm() => 
        TransitionTo(OrderState.Confirmed, OrderState.Placed);
    public void StartCooking() => 
        TransitionTo(OrderState.Preparing, OrderState.Confirmed);
    public void FinishCooking() => 
        TransitionTo(OrderState.Ready, OrderState.Preparing);
    public void Ship() => 
        TransitionTo(OrderState.InTransit, OrderState.Ready);
    public void Deliver() => 
        TransitionTo(OrderState.Delivered, OrderState.InTransit);
    public void Cancel() => 
        TransitionTo(OrderState.Cancelled, 
            OrderState.Placed, OrderState.Confirmed, OrderState.InTransit);

    private void TransitionTo(OrderState next, params OrderState[] expected)
    {
        if (expected.Length > 0 && !expected.Contains(State))
        {
            throw new InvalidOperationException(
                $"Некоректний перехід з {State} до {next}.");
        }
        State = next;
        Users.DomainLogger.Log?.Invoke(
            $"[Система] Замовлення №{OrderId} " +
            $"переведено в стан: {State}.");
    }
}
