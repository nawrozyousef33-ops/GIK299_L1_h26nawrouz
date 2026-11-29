using System;
using System. Globalization;

namespace GIK299_L1_h26nawrouz
{
    internal class Program
    {
           // Reflektion över debuggern:
           // När jag använde debuggern kunde jag se värdena på olika variabler. temperaturen var 
           // -10 grader och jag såg att vindhastigheten hade omvandlats från 10 m/s till 36 km/h.
           // När jag gick vidare till nästa rad såg jag att wct blev ungefär -20,3 grader.
        
           // Debuggern hjälper mig att hitta fel eftersom jag kan följa koden steg för steg och se hur 
           // variablernas värden ändras. Om resultatet blir fel kan jag lättare förstå var felet  
           // uppstår, till exempel vid omvandlingen av vindhastigheten eller vid beräkningen av WCT.
        static void Main(string[] args)
        {
            // running styr huvudloopen: programmet körs tills användaren 
            // väljer Avsluta, då sätts running till false.
            bool running = true;

            while (running)
            {
                // Skriv ut menyn så att användaren vet vilka val som finns.
                Console.WriteLine();
                Console.WriteLine("=== Wind chill-kalkylator ===");
                Console.WriteLine("  1. Beräkna Wind chill-faktor");
                Console.WriteLine("  2. Avsluta");
                Console.Write("Ditt val: ");
                string choice = Console.ReadLine();

                // switch-sats för menyvalet (krav)
                switch (choice)
                {
                    case "1":
                        CalculateWct();
                        break;
                    case "2":
                        Console.WriteLine();
                        Console.WriteLine("Tack för att du använde programmet. Hej då!");
                        running = false;
                        break;
                    default:
                        // Ogiltigt menyval: tala om det och låt användaren försöka igen
                        Console.WriteLine("Ogiltigt val. Skriv 1 eller 2 och försök igen.");
                        break;
                }
            }
        }

        static void CalculateWct()
        {
            // double används eftersom värdena kan ha decimaler.
            double temperatur;
            double vindhastighet;
            double wct;

            Console.WriteLine();

            // Läs in temperatur. Loopen upprepas tills användaren skriver ett giltigt tal.
            while (true)
            {
                Console.Write("    Ange utetemperatur i Celsius (t.ex. -10): ");
                if (TryParseDouble(Console.ReadLine(), out temperatur))
                    break;
                Console.WriteLine("    Fel: Du måste ange ett tal. Försök igen.");
            }

            // Fråga vilken enhet vindhastighet har, eftersom formeln kräver km/h.
            bool isMs = false;
            while (true)
            {
                Console.Write("    Är vindhastigheten i km/h eller m/s? (skriv 'km/h' eller 'm/s'): ");
                string unit = (Console.ReadLine() ?? "").Trim().ToLower();
                if (unit == "km/h") { isMs = false; break; }
                if (unit == "m/s") { isMs = true; break; }
                Console.WriteLine("    Fel: Skriv antingen km/h eller m/s.");
            }

            // Läs in vindhastighet. Negativ hastighet är inte giltig.
            while (true)
            {
                Console.Write("    Ange vindhastighet i " + (isMs ? "m/s" : "km/h") + ": ");
                if (TryParseDouble(Console.ReadLine(), out vindhastighet) && vindhastighet >= 0)
                    break;
                Console.WriteLine("    Fel: Du måste ange ett tal som är 0 eller större. Försök igen.");
            }

            // Formeln kräver km/h, så m/s räknas om (m/s * 3,6 = km/h).
            if (isMs)
            {
                vindhastighet = vindhastighet * 3.6;
            }

            // C# har ingen ^-operator, därför används Math.Pow för vindhastighet upphöjt till 0,16.
            double vPow = Math.Pow(vindhastighet, 0.16);
            wct = 13.12 + 0.6215 * temperatur - 11.37 * vPow + 0.3965 * temperatur * vPow;
           // Jag använde debuggern och såg att vindhastigheten
           // omvandlades från 10 m/s till 36 km/h.
           // Jag kontrollerade också att WCT blev cirka -20,3 grader.
            // Skriv ut resultatet med en decimal ("F1")
            Console.WriteLine();
            Console.WriteLine("    Wind chill-faktorn är " + wct.ToString("F1") + " grader.");

            // Klassificering med if-else-kedja. Ordningen är viktig: vi testar från varmast
            // till kallast, så varje else if körs bara om villkoren före var falska.
            string klass;
            if (wct > -25)
            {
                // strikt störe än: exakt -25 räknas som "mycket kallt".
                klass = "Kallt";
            }
            else if (wct >= -35)
            {
                // Från och med -25 till och med -35.
                klass = "Mycket kallt";
            }
            else if (wct >= -60)
            {
                // Kallare än -35, ner till och med -60.
                klass = "Risk för frostskada";
            }
            else
            {
                // Kallare än -60.
                klass = "Stor risk för frostskada";
            }

            Console.WriteLine("    Klassificering: " + klass);
        }

        // Hjälpmetod som försöker tolka text som decimaltal.
        // Både 3.5 och 3,5 accepteras. Returnerar false om texten inte är ett tal.
        static bool TryParseDouble(string input, out double result)
        {
            if (input == null)
            {
                result = 0;
                return false;
            }
            input = input.Trim().Replace(',', '.');
            return double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }
    }
}