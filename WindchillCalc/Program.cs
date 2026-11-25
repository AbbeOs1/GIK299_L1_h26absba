namespace WindchillCalc;

class Program
{
    static void Main(string[] args)
    {
        // Deklarera variabler 
        double temperatur;
        double vindhastighet;
        double wct;
        
        // 1. Läs in temperatur säkert med TryParse (ersätter din gamla double.Parse)
        Console.Write("Ange utetemperatur i Celsius: ");
        while (!double.TryParse(Console.ReadLine(), out temperatur))
        {
            Console.Write("Ogiltigt värde! Ange ett tal för temperatur: ");
        }
        
        // 2. Fråga om vindhastighetens enhet
        Console.WriteLine("Vilken enhet vill du ange vindhastigheten i?");
        Console.WriteLine("1. km/h");
        Console.WriteLine("2. m/s");
        Console.Write("Ditt val (1 eller 2): ");
        string enhetVal = Console.ReadLine();

        // Kontrollera att användaren faktiskt skrev 1 eller 2
        while (enhetVal != "1" && enhetVal != "2")
        {
            Console.Write("Ogiltigt val! Skriv 1 för km/h eller 2 för m/s: ");
            enhetVal = Console.ReadLine();
        }
        
        // 3. Läs in vindhastighet säkert med TryParse (och kräv att talet inte är negativt)
        Console.Write("Ange vindhastighet: ");
        while (!double.TryParse(Console.ReadLine(), out vindhastighet) || vindhastighet < 0)
        {
            Console.Write("Ogiltigt värde! Ange ett positivt tal för vindhastighet: ");
        }
        
        // 4. Omvandla m/s till km/h om valet var 2
        if (enhetVal == "2")
        {
            vindhastighet = vindhastighet * 3.6;
        }
        
        // 5. Beräkning av WCT med formeln
        wct = 13.12 + 0.6215 * temperatur - 11.37 * Math.Pow(vindhastighet, 0.16) + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);

        // 6. Skriv ut resultatet med 1 decimal (LÄGGS TILL HÄR LÄNGST NER)
        Console.WriteLine($"Wind chill-faktorn är {wct.ToString("F1")} grader.");
    }
}