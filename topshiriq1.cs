using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Ism kiriting: ");
        string ism = Console.ReadLine();

        Console.Write("Familiya kiriting: ");
        string familiya = Console.ReadLine();

        Console.Write("Otasining ismi kiriting: ");
        string otaningIsmi = Console.ReadLine();

        Console.Write("Guruh kiriting: ");
        string guruh = Console.ReadLine();

        Console.Write("Yoshingizni kiriting: ");
        int yosh = int.Parse(Console.ReadLine());

        Console.Write("Qo'shimcha izoh kiriting: ");
        string izoh = Console.ReadLine();

        // Kiritilgan ma'lumotlarni ekranga chiqarish (ixtiyoriy)
        Console.WriteLine("\n--- Ma'lumotlar ---");
        Console.WriteLine($"F.I.O: {familiya} {ism} {otaningIsmi}");
        Console.WriteLine($"Guruh: {guruh}");
        Console.WriteLine($"Yosh: {yosh}");
        Console.WriteLine($"Izoh: {izoh}");
    }
}
