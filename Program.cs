using PizzeriaSystem.Users;
using PizzeriaSystem.Menu;
using PizzeriaSystem.Orders;

namespace PizzeriaSystem;

// Статичний репозиторій меню, що відокремлює дані від логіки
public static class PizzeriaMenu
{
    public static readonly List<MenuItem> StandardItems =
    [
        new Pizza(1, "Маргарита", 170.0, "Мала", "Тонке", 
            ["Томати", "Моцарела"]),
        new Pizza(2, "Пепероні", 190.0, "Мала", "Традиційне", 
            ["Моцарела", "Пепероні"]),
        new MenuItem(3, "Кока-Кола", 65.0)
    ];
}

// Універсальний інструмент для чистої взаємодії з консоллю
public static class ConsoleIO
{
    public static void PrintDivider(char symbol = '=', int count = 57) => 
        Console.WriteLine(new string(symbol, count));

    public static void PrintHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        PrintDivider('-', 57);
        Console.WriteLine($"   {title.ToUpper()}");
        PrintDivider('-', 57);
        Console.ResetColor();
    }

    public static int PromptChoice(string title, List<string> options)
    {
        Console.WriteLine($"\n{title}");
        for (int i = 0; i < options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {options[i]}");
        }
        while (true)
        {
            Console.Write($"Вибір (1-{options.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int choice) 
                && choice >= 1 && choice <= options.Count)
            {
                return choice;
            }
            Console.WriteLine("Некоректно. Спробуйте ще раз.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        if (args.Length > 0 && args[0] == "--demo")
        {
            RunDemoScenario();
            return;
        }

        ConsoleIO.PrintHeader("Автоматизована система піцерії");
        int mode = ConsoleIO.PromptChoice("Оберіть режим роботи:", 
            [
                "Демонстрація сценаріїв (Рекомендовано)", 
                "Інтерактивне замовлення", 
                "Вихід"
            ]);

        if (mode == 1) RunDemoScenario();
        else if (mode == 2) RunInteractiveMode();
    }

    private static void RunInteractiveMode()
    {
        ConsoleIO.PrintHeader("Конструктор замовлення");
        Customer customer = new(
            101, "Гість", "+380000000000", "вул. Хрещатик, 1");
        Order order = new(new Random().Next(1000, 9999));

        List<string> options = PizzeriaMenu.StandardItems
            .Select(item => $"{item.Name} ({item.Price} грн)").ToList();
        
        int itemChoice = ConsoleIO.PromptChoice(
            "Оберіть товар з меню:", options);
        MenuItem template = PizzeriaMenu.StandardItems[itemChoice - 1];

        if (template is Pizza templatePizza)
        {
            int sizeChoice = ConsoleIO.PromptChoice("Розмір піци:", 
                ["Мала", "Середня (+40 грн)", "Велика (+80 грн)"]);
            string size = sizeChoice switch 
            { 
                2 => "Середня", 
                3 => "Велика", 
                _ => "Мала" 
            };

            Pizza pizza = new(
                100, templatePizza.Name, templatePizza.Price, 
                size, "Тонке", templatePizza.Toppings);
            
            int topChoice = ConsoleIO.PromptChoice(
                "Бажаєте додатково гриби?", ["Так", "Ні"]);
            if (topChoice == 1)
            {
                pizza.AddTopping("Гриби");
            }

            order.AddItem(pizza);
        }
        else
        {
            order.AddItem(new MenuItem(
                template.ItemId, template.Name, template.Price));
        }

        ConsoleIO.PrintHeader("Оформлення та доставка");
        customer.PlaceOrder(order);
        SimulateOrderLifecycle(order, customer);
    }

    private static void RunDemoScenario()
    {
        ConsoleIO.PrintHeader("Сценарій 1: Оформлення та Скасування");
        Customer ivan = new(
            15, "Іван", "+380501112233", "вул. Хрещатик, 10");

        Order order1 = new(1042);
        Pizza pizza = new(
            1, "Маргарита", 170.0, "Велика", "Тонке", 
            ["Томати", "Моцарела"]);
        pizza.AddTopping("Гриби");
        order1.AddItem(pizza);
        
        ivan.PlaceOrder(order1);

        // Демонстрація скасування замовлення
        Employee manager = new(
            10, "Дмитро", "+380675554433", "Менеджер");
        manager.UpdateOrderStatus(order1, "cancel");

        ConsoleIO.PrintHeader("Сценарій 2: Успішна Обробка та Доставка");
        Order order2 = new(1043);
        MenuItem cola = new(3, "Кока-Кола", 65.0);
        order2.AddItem(cola);
        ivan.PlaceOrder(order2);
        
        SimulateOrderLifecycle(order2, ivan);
    }

    private static void SimulateOrderLifecycle(
        Order order, Customer customer)
    {
        Employee manager = new(
            10, "Дмитро", "+380675554433", "Менеджер");
        Employee chef = new(
            42, "Петро", "+380671112233", "Кухар");
        Employee courier = new(
            88, "Олег", "+380679998877", "Кур'єр");

        manager.UpdateOrderStatus(order, "confirm");
        chef.UpdateOrderStatus(order, "prepare");
        chef.UpdateOrderStatus(order, "ready");
        courier.UpdateOrderStatus(order, "ship");
        courier.UpdateOrderStatus(order, "deliver");

        Console.WriteLine(
            $"\n[Чек] Клієнт: {customer.Name} (ID: {customer.Id}, " +
            $"Тел: {customer.Phone}, Адреса: {customer.Address}) | " +
            $"Бонуси: {customer.LoyaltyPoints} балів");
        
        foreach (var ord in customer.History)
        {
            Console.WriteLine(
                $"  * Замовлення №{ord.OrderId} від " +
                $"{ord.OrderDate:dd.MM.yyyy HH:mm} | " +
                $"Сума: {ord.TotalPrice:F2} грн | " +
                $"Статус: {ord.Status}");
            
            foreach (var item in ord.Items)
            {
                string details = item is Pizza p 
                    ? $" (Розмір: {p.Size}, Тісто: {p.CrustType}, " +
                      $"Начинки: {string.Join(", ", p.Toppings)})" 
                    : "";
                
                Console.WriteLine(
                    $"    - [{item.ItemId}] {item.Name} " +
                    $"- {item.Price:F2} грн{details}");
            }
        }
    }
}
