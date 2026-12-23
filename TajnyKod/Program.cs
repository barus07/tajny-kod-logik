string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("=== TAJNÝ KÓD – LOGIK ===");

    // 1. vygenerovat tajný kód
    // 2. vypsat ho (zatím na zkoušku)

    Console.Write("Chcete hrát znovu? (a = ano): ");
    again = Console.ReadLine() ?? "";
}