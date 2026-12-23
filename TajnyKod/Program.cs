string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("=== TAJNÝ KÓD – LOGIK ===");

    // 1. vygenerovat tajný kód
    int[] secret = new int[4];
    Random rnd = new Random();

    for (int i = 0; i < 4; i++)
    {
        secret[i] = rnd.Next(0, 10);
    }



    // 2. vypsat ho (zatím na zkoušku)
    Console.Write("Tajný kód: ");
    for (int i = 0; i < 4; i++)
    {
        Console.Write(secret[i]);
    }
    Console.WriteLine();
    

    Console.Write("Chcete hrát znovu? (a = ano): ");
    again = Console.ReadLine() ?? "";
}