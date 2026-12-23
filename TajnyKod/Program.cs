string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("=== TAJNÝ KÓD - LOGIK ===");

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
    // Console.Write("Tajný kód: ");
    // for (int i = 0; i < 4; i++)
    // {
    //     Console.Write(secret[i]);
    // }
    // Console.WriteLine();

    // 3.-5. hra: opakované hádání
    // výběr obtížnosti: hráč zadá počet pokusů (5 až 15)
    int maxAttempts;
    Console.Write("Zadej počet pokusů (5 až 15): ");
    while (!int.TryParse(Console.ReadLine(), out maxAttempts) || maxAttempts < 5 || maxAttempts > 15)
    {
        Console.Write("Neplatné číslo. Zadej počet pokusů (5 až 15): ");
    }

    int[,] history = new int[maxAttempts, 6];

    int attempt = 0;
    bool won = false;

    while (attempt < maxAttempts && !won)
    {
        attempt++;
        Console.WriteLine();
        Console.WriteLine("Pokus " + attempt + " z " + maxAttempts);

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

        // 4. první nápověda: číslice na správném místě
        int correctPlace = 0;

        for (int i = 0; i < 4; i++)
        {
            if (secret[i] == guess[i])
            {
                correctPlace++;
            }
        }



        // 5. druhá nápověda: číslice ve kódu, ale na jiném místě
        int common = 0;

        for (int d = 0; d <= 9; d++)
        {
            bool inSecret = false;
            bool inGuess = false;

            for (int i = 0; i < 4; i++)
            {
                if (secret[i] == d)
                {
                    inSecret = true;
                }

                if (guess[i] == d)
                {
                    inGuess = true;
                }
            }

            if (inSecret && inGuess)
            {
                common++;
            }
        }

        int wrongPlace = common - correctPlace;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Na správném místě: " + correctPlace);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Na jiném místě: " + wrongPlace);
        Console.ResetColor();

        // uložit pokus do historie
        for (int i = 0; i < 4; i++)
        {
            history[attempt - 1, i] = guess[i];
        }
        history[attempt - 1, 4] = correctPlace;
        history[attempt - 1, 5] = wrongPlace;

        // vypsat tabulku dosavadních pokusů
        Console.WriteLine();
        Console.WriteLine("Dosavadní pokusy:");
        Console.WriteLine("Pokus\tTip\tSprávně\tJinde");

        for (int row = 0; row < attempt; row++)
        {
            Console.Write((row + 1) + "\t");

            for (int col = 0; col < 4; col++)
            {
                Console.Write(history[row, col]);
            }

            Console.WriteLine("\t" + history[row, 4] + "\t" + history[row, 5]);
        }

        // 6. kontrola výhry
        if (correctPlace == 4)
        {
            won = true;
        }
    }

    // 7. vyhodnocení hry
    if (won)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Gratuluji, uhodla jsi kód na pokus " + attempt + "!");
        Console.ResetColor();
    }
    else
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Prohrála jsi. Tajný kód byl: ");
        for (int i = 0; i < 4; i++)
        {
            Console.Write(secret[i]);
        }
        Console.WriteLine();
        Console.ResetColor();
    }

    Console.WriteLine();
    Console.Write("Chcete hrát znovu? (a = ano): ");
    again = Console.ReadLine() ?? "";
}