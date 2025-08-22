using Homework18._4ClassLibrary;
using System.Text;
class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.Unicode;
        Console.InputEncoding = Encoding.Unicode;

        MyList<string> list = new MyList<string>();

        list.Add("Привіт мене звати Міша!");
        list.Add("Мені 19 років!");

        foreach (var item in list)
        {
            Console.WriteLine(item);
        }
    }
}