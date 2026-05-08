using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace karakterdegistirme
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kelimeleri giriniz:");
            string input = Console.ReadLine();

            string[] kelimeler = input.Split(' ');

            foreach (string kelime in kelimeler)
            {
                if (kelime.Length == 1)
                {
                    Console.Write(kelime + " ");
                }
                else
                {
                    char ilk = kelime[0];
                    char son = kelime[kelime.Length - 1];

                    string orta = kelime.Substring(1, kelime.Length - 2);

                    string yeniKelime = son + orta + ilk;

                    Console.Write(yeniKelime + " ");
                }
            }
        }
    }
}
