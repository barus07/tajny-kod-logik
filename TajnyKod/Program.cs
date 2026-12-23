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

    // 3. načíst tip od hráče
    string input;
    bool valid;

    do
    {
        Console.Write("Zadej tip (4 číslice): ");
        input = Console.ReadLine() ?? "";

        valid = true;

        // 1) kontrola délky
        if (input.Length != 4)
        {
            valid = false;
        }

        // 2) kontrola, že jsou všechny znaky číslice
        for (int i = 0; i < input.Length; i++)
        {
            if (!char.IsDigit(input[i]))
            {
                valid = false;
            }
        }

        if (!valid)
        {
            Console.WriteLine("Neplatný vstup, zadej přesně 4 číslice.");
        }
    }
    while (!valid);

    int[] guess = new int[4];
    for (int i = 0; i < 4; i++)
    {
        guess[i] = input[i] - '0';
    }

    Console.WriteLine("Tvůj tip: " + input);

    Console.Write("Chcete hrát znovu? (a = ano): ");
    again = Console.ReadLine() ?? "";
}