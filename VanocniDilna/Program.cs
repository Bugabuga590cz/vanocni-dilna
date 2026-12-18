namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        
        List<string> darky = new List<string>();
        List<double> ceny = new List<double>();
        
        Console.WriteLine("Napiš, co Ježíšek nadělí (pro ukončení zadej prázdný řádek):");
        
        while (true)
        {
            Console.Write("Zadej dárek: ");
            string darik = Console.ReadLine();
            
            // Pokud uživatel zadá prázdný řádek (nebo jen stiskne Enter), cyklus ukončíme
            if (string.IsNullOrWhiteSpace(darik))
            {
                break;
            }
            
            Console.Write($"Zadejte cenu pro dárek '{darik}' (Kč): ");
            if (double.TryParse(Console.ReadLine(), out double cena))
            {
                darky.Add(darik);
                ceny.Add(cena);
            }
            else
            {
                Console.WriteLine("Neplatná cena, zadejte prosím číslo. Zkuste tento dárek znovu.");
            }
        }
        
        // Výpis seznamu dárků
        Console.WriteLine("\nSeznam nadělených dárků:");
        if (darky.Count == 0)
        {
            Console.WriteLine("Zatím tu nejsou žádné dárky.");
        }
        else
        {
            foreach (var dar in darky)
            {
                Console.WriteLine($"- {dar}");
            }
        }
        
        Console.WriteLine($"Celkový počet dárků: {darky.Count}");

        // Zastavení konzole před zavřením okna
        Console.WriteLine();
        Console.WriteLine("Stisknutím klávesy Enter ukončíte program...");
        Console.ReadLine();
    }
}