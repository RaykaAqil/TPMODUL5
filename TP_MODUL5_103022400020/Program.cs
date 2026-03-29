using TP_MODUL5_103022400020;

<<<<<<< HEAD
class main
{
    static void Main(string[] args)
    {

        HaloGeneric halo = new HaloGeneric();

        string namaPraktikan = "Rayka";
        halo.SapaUser(namaPraktikan);
=======
class Program
{
    static void Main(string[] args)
    {
        string nimPraktikan = "13022400020";
        DataGeneric<string> data = new DataGeneric<string>(nimPraktikan);

        data.PrintData();
>>>>>>> generic-class

        Console.ReadLine();
    }
}
