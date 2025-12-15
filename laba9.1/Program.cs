Console.Write("Введите калорийность 100 г продукта: ");
double cal100 = double.Parse(Console.ReadLine()!);
Console.Write("Введите вес продукта в граммах: ");
double weight = double.Parse(Console.ReadLine()!);
Product prod = new Product(cal100, weight);
prod.Print();
class Product
{
    private double caloriesPer100;
    private double weight;
    public Product(double caloriesPer100, double weight)
    {
        this.caloriesPer100 = caloriesPer100;
        this.weight = weight;
    }
    public double GetTotalCalories()
    {
        return caloriesPer100 * weight / 100.0;
    }
    public void Print()
    {
        Console.WriteLine($"Калорийность 100 г продукта: {caloriesPer100} ккал");
        Console.WriteLine($"Вес продукта: {weight} г");
        Console.WriteLine($"Общая калорийность продукта: {GetTotalCalories():F2} ккал");
    }
}
