using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ödevler
{
    class fibonacciorthesaplama
    {
        static void Main(string[] args)
        {
            Console.Write("Fibonacci derinliğini giriniz: ");
            try
            {
                int derinlik = Convert.ToInt32(Console.ReadLine());
                FibonacciSınır islem = new FibonacciSınır();
                double ortalama = islem.OrtalamaHesapla(derinlik);
                Console.WriteLine("Ortalama: " + ortalama);
            }
            catch
            {
                Console.WriteLine("Hatalı giriş yaptınız.");
            }
            Console.ReadKey();  
        }
    }


    class FibonacciSınır
    {
        public double OrtalamaHesapla(int sınır)
        {
            if (sınır <= 0) 
            return 0;

            double toplam = 0;
            int a = 0, b = 1;

            for (int i = 0; i < sınır; i++)
            {
                toplam += a;
                int gecici = a;
                a = b;
                b = gecici + b;
            }

            return toplam / sınır;
        }
    }
}

