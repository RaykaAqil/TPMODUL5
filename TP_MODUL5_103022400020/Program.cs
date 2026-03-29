using TP_MODUL5_103022400020;

class Program
{
    static void Main(string[] args)
    {
        string nimPraktikan = "13022400020";
        DataGeneric<string> data = new DataGeneric<string>(nimPraktikan);

        data.PrintData();

        Console.ReadLine();
    }
}
