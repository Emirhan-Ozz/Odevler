using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algoritma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kelimeleri ve sayıları giriniz: ");            
            string kelimeGiris = Console.ReadLine();            
            string[] splitSonuc = kelimeGiris.Split(' ');
            for(int i = 0;  i < splitSonuc.Length; i++)
            {                
                string kelimeSayiCifti = splitSonuc[i];                
                string[] ayrilmisKelimeSayiCifti = kelimeSayiCifti.Split(',');
                string kelime = ayrilmisKelimeSayiCifti[0];
                int sayi = Convert.ToInt32(ayrilmisKelimeSayiCifti[1]);
                Console.WriteLine(RemoveIndex(kelime , sayi));
            }
        }
        static string RemoveIndex(string input, int index)
        {
            string output = "";
            for(int i = 0;i < input.Length; i++)
            {
                if (i != index)
                {
                    output += input[i];
                }
                else
                {
                    continue;
                }
            }
            return output;
        }
    }
}
