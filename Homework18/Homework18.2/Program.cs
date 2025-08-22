using System.Text;
using Task1;
class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.Unicode;
        Console.InputEncoding = Encoding.Unicode;

        MyDictionary<string, string> keyValuePairs = new MyDictionary<string, string>();

        keyValuePairs.MethodForTask2();
    }
}