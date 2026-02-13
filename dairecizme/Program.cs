using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ödevler
{
    class Program
    {
        static void Main(string[] args)
        {
            int yaricap = 0;
            while (true)
            {
                try
                {
                    Console.Write("Lütfen dairenin yarıçapını giriniz: ");
                    yaricap = Convert.ToInt32(Console.ReadLine());

                    if (yaricap > 0)
                    {
                        Console.WriteLine("Lütfen 0'dan büyük bir değer giriniz.");
                        break;
                    }
                }
                catch
                {
                    Console.WriteLine("Geçersiz giriş! Bir tam sayı girmelisiniz.");
                }
            }
            DaireCizme cizici = new DaireCizme();
            cizici.DaireyiOlustur(yaricap);
            Console.WriteLine("Çıkmak için entera basın.");
            Console.ReadLine();
        }
    }

    public class DaireCizme
    {
        public void DaireyiOlustur(int yaricap)
        {
            double icSinir = yaricap - 0.4;
            double disSinir = yaricap + 0.4;

            for (double y = yaricap; y >= -yaricap; --y)
            {
                for (double x = -yaricap; x <= yaricap; x += 0.5)
                {
                    double uzaklik = (x * x) + (y * y);
                    if (uzaklik >= icSinir * icSinir && uzaklik <= disSinir * disSinir)
                    {
                        Console.Write("*");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}

