using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sessizharf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kelimeleri giriniz:");
            string input = Console.ReadLine();

            string[] kelimeler = input.Split(' ');

            string sesliler = "aeıioöuüAEIİOÖUÜ";

            foreach (string kelime in kelimeler)
            {
                bool bulundu = false;

                for (int i = 0; i < kelime.Length - 1; i++)
                {
                    if (!sesliler.Contains(kelime[i]) &&
                        !sesliler.Contains(kelime[i + 1]))
                    {
                        bulundu = true;
                        break;
                    }
                }

                Console.Write(bulundu + " ");
            }
        }
    }
}
