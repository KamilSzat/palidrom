using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palidrom.Testy
{
    internal class test
    {
        public static void UruchomTest() 
        {
            Console.WriteLine("Test palidromu");

            Test("ala", true);
            Test("kajak", true);
            Test("abba", true);
            Test("pies", false);
            Test("test", false);
        }
        public static void Test(string slowo, bool oczekiwany)
        {
            bool wynik = PalidromChecker.CzyliPalidrom(slowo);

            Console.WriteLine($"Test: {slowo} | Oczekiwano: {oczekiwany} | Wynik: {wynik} | {(wynik==oczekiwany ? "Ok" : "Błąd")}");
        }
    }
}
