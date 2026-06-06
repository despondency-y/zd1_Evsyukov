using zd1_Evsyukov;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите количество котов: ");
        try
        {
            int count = int.Parse(Console.ReadLine());
            for (int i = 0; i < count; i++)
            {
                Console.Write("Имя кота:");
                string name = Console.ReadLine();
                Console.Write("Вес кота: ");
                double ves = double.Parse(Console.ReadLine());
                Cat cat = new Cat(name, ves);
                cat.Meow();
            }
        }
        catch(Exception ex) { Console.WriteLine($"Ошибка: {ex}"); }
    }
}