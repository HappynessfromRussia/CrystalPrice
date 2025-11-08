class Program
{
    static void Main()
    {
        const int crystalPrice = 10;
        int gold;
        int crystalsToBuy;

        Console.WriteLine("Добро пожаловать в магазин кристаллов!");
        Console.Write("Сколько у вас золота? ");
        gold = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Цена одного кристалла — {crystalPrice} золота.");
        Console.Write("Сколько кристаллов вы хотите купить? ");
        crystalsToBuy = Convert.ToInt32(Console.ReadLine());

        int totalCost = crystalsToBuy * crystalPrice;

        if (totalCost > gold)
        {
            Console.WriteLine("\nУ вас недостаточно золота для такой покупки!");
        }
        else
        {
            gold -= totalCost;
            Console.WriteLine($"\nВы купили {crystalsToBuy} кристаллов!");
            Console.WriteLine($"Теперь у вас {gold} золота и {crystalsToBuy} кристаллов.");
        }

        Console.WriteLine("\nСпасибо за покупку!");
        Console.ReadLine();
    }
}
