using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ödevler
{
    internal class terstenyazma
    {
        static void Main()
        {
            Console.Write("Kelime giriniz: ");
            string girilenKelime = Console.ReadLine();
            for (int i = 0; i < girilenKelime.Length; i++)
            {
                int baslangic = i;
                while (i < girilenKelime.Length && girilenKelime[i] != ' ')
                {
                    i++;
                }
                int uzunluk = i - baslangic;
                if (uzunluk > 1)
                {
                    for (int j = baslangic + 1; j < i; j++)
                    {
                        Console.Write(girilenKelime[j]);
                    }
                    Console.Write(girilenKelime[baslangic]);
                }
                else if (uzunluk == 1)
                {
                    Console.Write(girilenKelime[baslangic]);
                }
                if (i < girilenKelime.Length)
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }
    }
}
