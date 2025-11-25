using Palidrom.Testy;
using System;
namespace Palidrom
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Podaj słowo: ");
            string input = Console.ReadLine();
            bool wynik = PalidromChecker.CzyliPalidrom(input);

            if (wynik)
                Console.WriteLine("Tak - to jest palidrom");
            else
                Console.WriteLine("Nie-to nie palidrom");
            test.UruchomTest();
            Console.ReadKey();
        }
    }
    public static class PalidromChecker
    {
        public static bool CzyliPalidrom(string tekst)
        {
            if(string.IsNullOrWhiteSpace(tekst))
                return false;
            tekst = tekst.Trim().ToLower();
            int left = 0;
            int right = tekst.Length - 1; ;

            while (left < right)
            {
                if (tekst[left] != tekst[right]) return false;
                left++;
                right--;
            }
            return true;

        }
    }
}