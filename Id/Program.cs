public record Product(int Id, string Name, decimal Price);// это можно сказать как для нового создания класса
public class Inventory// а здесь идет как основная часть кода
{
    private readonly List<Product> _products = new();

    public void Add(Product product) => _products.Add(product);

    public Product FindById(int id) => _products.FirstOrDefault(p => p.Id == id);
}

class Program //  здесь создаем новый класс
{
    static void Main()// и мы добовляем метод и все расписываем
    {
        var inventory = new Inventory();

        Console.WriteLine("------------- Управление инвентарем -------------");

        var milk = new Product(1, "Шоколадное молоко", 80.50m);
        inventory.Add(milk);
        Console.WriteLine($"Добавлен товар: {milk}");

        var bread = new Product(2, "Хлебушек", 40.00m);
        inventory.Add(bread);
        Console.WriteLine($"Добавлен товар: {bread}");

        var cheese = new Product(3, "Сырочек", 450.99m);
        inventory.Add(cheese);
        Console.WriteLine($"Добавлен товар: {cheese}");

        Console.WriteLine("\n --------- Поиск товара с ID №2 ---------");
        var found = inventory.FindById(2);
        Console.WriteLine(found != null ? $"Найден товар: {found}" : "Товар с ID 2 не найден.");

        Console.WriteLine("\n--------- Поиск товара с ID №99 ---------");
        var notFound = inventory.FindById(99);
        Console.WriteLine(notFound != null ? $"Найден товар: {notFound}" : "Товар с ID 99 не найден..");
    }
}
