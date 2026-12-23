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
        int number;
        bool exists;

        do
        {
            number = rnd.Next(0, 10);
            exists = false;

            // projdi už naplněné pozice (od 0 do i - 1)
            // a pokud se některá rovná číslu "number", nastav exists = true
            for (int j = 0; j < i; j++)
            {
                if (secret[j] == number)
                {
                    exists = true;
                }
            }
        }
        while (exists);

        secret[i] = number;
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