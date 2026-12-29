using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ödevler
{
    class üçgençizme
    {
        static void Main(string[] args)
        {
            int boyut = KullanicidanSayiAl();
            UcgenCizme(boyut);
            Console.ReadKey();
        }
        static int KullanicidanSayiAl()
        {
            Console.Write("Üçgenin boyutunu giriniz: ");
            int sayi = Convert.ToInt32(Console.ReadLine());
            while (sayi <= 0)
            {
                Console.Write("Lütfen pozitif bir tam sayı girin: ");
                sayi = Convert.ToInt32(Console.ReadLine());
            }
            return sayi;
        }

        static void UcgenCizme(int boyut)
        {
            for (int i = 1; i <= boyut; i++)
            {
                Console.WriteLine(new string('*', i));
            }
        }
    }
}
