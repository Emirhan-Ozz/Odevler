using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace integerikililerintoplami
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sayıları giriniz:");
            string input = Console.ReadLine();

            string[] sayilar = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (sayilar.Length % 2 != 0)
            {
                Console.WriteLine("Lütfen çift sayıda değer giriniz.");
                return;
            }

            for (int i = 0; i < sayilar.Length; i += 2)
            {
                int sayi1 = Convert.ToInt32(sayilar[i]);
                int sayi2 = Convert.ToInt32(sayilar[i + 1]);

                int toplam = sayi1 + sayi2;

                if (sayi1 == sayi2)
                {
                    Console.Write(toplam * toplam + " ");
                }
                else
                {
                    Console.Write(toplam + " ");
                }
            }
        }
    }
}
