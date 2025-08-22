using System.Text;
using Task1;
class Homework18Task1
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.Unicode;
        Console.InputEncoding = Encoding.Unicode;

        var myDictionary = new MyDictionary<int, string>();
        try
        {
            myDictionary.Add(1, "Один");
            myDictionary.Add(2, "Два");
            myDictionary.Add(3, "Три");
            myDictionary.Add(3, "Три");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }


        Console.WriteLine($"Кількість елементів: {myDictionary.Count}");
        try
        {
            Console.WriteLine("Отримання через індексатор:");
            Console.WriteLine(myDictionary[1]);
            Console.WriteLine(myDictionary[2]);
            Console.WriteLine(myDictionary[20]);
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("Перебір через foreach:");
        foreach (var pair in myDictionary)
        {
            Console.WriteLine($"Ключ: {pair.Key}, Значення: {pair.Value}");
        }
    }
}

