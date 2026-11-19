namespace WindchillCalc;

class Program
{
    static void Main(string[] args)
    
    {
        
        //Deklarera variabler 

        double temperatur;
        double vindhastighet;
        double wct;
        
        // Läs in temperatur
        
        Console.Write("Ange utetemperatur i Celsius: ");
        temperatur = double.Parse(Console.ReadLine());
        
        // Fråga om vindhastighet
        
        Console.WriteLine("Vilken enhet vill du ange vindhastigheten i? ");
        Console.WriteLine("1. km/h");
        Console.WriteLine("2. m/s");
        Console.Write("Ditt val ( 1 eller 2 ): ");
        string enhetVal = Console.ReadLine();
        
        // Läs in vindhastighet

        Console.Write("Ange vindhastighet: ");
        vindhastighet = double.Parse(Console.ReadLine());
        
        // if sats om vad väljaren tar och konvertera till rätt enhet "km/h"

        if (enhetVal == "2")
        {
            vindhastighet = vindhastighet * 3.6;
        }
        
        // Beräkning på WCT med formeln
        
        wct = 13.12 + 0.6215 * temperatur - 11.37 * Math.Pow(vindhastighet, 0.16) + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);


    }
}