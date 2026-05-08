using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mutlakkarealma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sayıları giriniz:");
            string input = Console.ReadLine();

            string[] sayilar = input.Split(' ');

            int kucukToplam = 0;
            int buyukToplam = 0;

            foreach (string s in sayilar)
            {
                int sayi = Convert.ToInt32(s);

                if (sayi < 67)
                {
                    kucukToplam += (67 - sayi);
                }
                else if (sayi > 67)
                {
                    int fark = sayi - 67;
                    buyukToplam += fark * fark;
                }
            }

            Console.WriteLine(kucukToplam + " " + buyukToplam);
        }
    }
}
