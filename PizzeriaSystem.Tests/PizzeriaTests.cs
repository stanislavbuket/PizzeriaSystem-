using Xunit;
using PizzeriaSystem.Users;
using PizzeriaSystem.Menu;
using PizzeriaSystem.Orders;
using System;

namespace PizzeriaSystem.Tests;

public class PizzeriaTests
{
    [Fact]
    public void PlaceOrder_TransitionsToPlaced_WhenStateIsCreated()
    {
        // Arrange
        var customer = new Customer(1, "Іван", "+380501112233", "вул. Хрещатик, 10");
        var order = new Order(1042);
        var item = new MenuItem(1, "Маргарита", 170.0);
        order.AddItem(item);

        // Act
        customer.PlaceOrder(order);

        // Assert
        Assert.Equal(OrderState.Placed, order.State);
        Assert.Contains(order, customer.History);
    }

    [Fact]
    public void TransitionTo_ThrowsInvalidOperationException_OnInvalidStateSequence()
    {
        // Arrange
        var order = new Order(1043);

        // Act & Assert
        // Спроба доставити замовлення, яке знаходиться в стані Created (в обхід Placed, Confirmed тощо)
        var exception = Assert.Throws<InvalidOperationException>(() => order.Deliver());
        Assert.Contains("Некоректний перехід з Created до Delivered", exception.Message);
    }

    [Fact]
    public void CalculateTotal_AccumulatesItemAndToppingPricesCorrectly()
    {
        // Arrange
        var order = new Order(1044);
        var pizza = new Pizza(1, "Маргарита", 170.0, "Мала", "Тонке", new List<string> { "Томати", "Моцарела" });
        
        // Act
        pizza.AddTopping("Гриби"); // Додавання топінгу збільшує ціну на 25.0 грн
        order.AddItem(pizza);

        // Assert
        // Очікувана сума: 170.0 (піца) + 25.0 (гриби) = 195.0 грн
        Assert.Equal(195.0, order.TotalPrice);
    }

    [Fact]
    public void AddItem_ThrowsArgumentNullException_WhenItemIsNull()
    {
        // Arrange
        var order = new Order(1045);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => order.AddItem(null!));
    }
}
