using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alanhesaplama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hangi şekli seçmek istersiniz?: Daire, Ucgen, Kare, Dikdortgen, Kup ");
            string sekilAdi = Console.ReadLine();           
            if(sekilAdi == "Daire")
            {
                var kullaniciSekli = new Daire();
                Console.WriteLine("Lütfen yaricapi giriniz: ");
                kullaniciSekli._yaricap = float.Parse(Console.ReadLine());
                Console.WriteLine(ShapeDegerHesabi(kullaniciSekli));                
            }
            else if(sekilAdi == "Ucgen") 
            {
                var kullaniciSekli = new Ucgen();
                Console.WriteLine("Lütfen taban uzunluğunu giriniz: ");
                kullaniciSekli._taban = float.Parse(Console.ReadLine());
                Console.WriteLine("Lütfen yüksekliği giriniz ");
                kullaniciSekli._yukseklik = float.Parse(Console.ReadLine());
                Console.WriteLine("Lütfen sağ kenar uzunluğunu giriniz: ");
                kullaniciSekli._sagKenar = float.Parse(Console.ReadLine());
                Console.WriteLine("Lütfen sol kenar uzunluğunu giriniz: ");
                kullaniciSekli._solKenar = float.Parse(Console.ReadLine());
                Console.WriteLine(ShapeDegerHesabi(kullaniciSekli));
            }
            else if (sekilAdi == "Kare")
            {
                var kullaniciSekli = new Kare();
                Console.WriteLine("Lütfen kenar uzunluğunu giriniz: ");
                kullaniciSekli._kenar = float.Parse(Console.ReadLine());
                Console.WriteLine(ShapeDegerHesabi(kullaniciSekli));
            }
            else if(sekilAdi == "Dikdortgen")
            {
                var kullaniciSekli = new Dikdortgen();
                Console.WriteLine("Lütfen uzun kenarı giriniz: ");
                kullaniciSekli._uzunKenar = float.Parse(Console.ReadLine());
                Console.WriteLine("Lütfen kısa kenarı giriniz: ");
                kullaniciSekli._kisaKenar = float.Parse(Console.ReadLine());
                Console.WriteLine(ShapeDegerHesabi(kullaniciSekli));
            }
            else if (sekilAdi == "Kup")
            {
                var kullaniciSekli = new Kup();
                Console.WriteLine("Lütfen kenar uzunluğunu giriniz: ");
                kullaniciSekli._kenar = float.Parse(Console.ReadLine());
                Console.WriteLine(ShapeDegerHesabi(kullaniciSekli));
            }
            else
            {
                Console.Write("Geçerli bir şekil adı giriniz.");
            }
                       
        }
        static double ShapeDegerHesabi(Shape kullaniciSekli)
        {
            Console.WriteLine("Lütfen yapmak istediğiniz hesabı giriniz: Cevre, Alan, Hacim ");
            string islem = Console.ReadLine();
            if (islem == "Cevre")
            {
                return kullaniciSekli.CevreHesabi();
            }
            else if(islem == "Alan")
            {
                return kullaniciSekli.AlanHesabi();
            }
            else if(islem == "Hacim")
            {
                return kullaniciSekli.HacimHesabi();
            }
            else
            {
                Console.WriteLine("Geçerli bir işlem giriniz:");
            }
            return -1;
        }
    }
    
    class Shape
    {
        public virtual double AlanHesabi()
        {
            throw new NotImplementedException();
        }
        public virtual double CevreHesabi()
        {
            throw new NotImplementedException();
        }
        public virtual double HacimHesabi()
        {
            return 0f;
        }
    }
    class Daire : Shape
    {
        public float _yaricap;
        public override double AlanHesabi() 
        {
            double daireAlan = _yaricap * _yaricap * 3.14;
            return daireAlan;
        }
        public override double CevreHesabi()
        {
            return 2 * 3.14 * _yaricap;
        }
        
        
    }
    class Ucgen : Shape
    {
        public float _taban;
        public float _yukseklik;
        public float _sagKenar;
        public float _solKenar;        
        public override double AlanHesabi()
        {
            double ucgenAlan = _taban * _yukseklik / 2;
            return ucgenAlan;
        }
        public override double CevreHesabi()
        {
            return _taban + _sagKenar + _solKenar;
        }
    }
    class Kare : Shape
    {
        public float _kenar;
        public override double AlanHesabi()
        {
            double kareAlan = _kenar * _kenar;
            return kareAlan;
        }
        public override double CevreHesabi()
        {
            return 4 * _kenar;
        }
        
    }
    class Dikdortgen : Shape
    {
        public float _kisaKenar;
        public float _uzunKenar;
        public override double AlanHesabi()
        {
            double dikdortgenAlan = _kisaKenar * _uzunKenar;
            return dikdortgenAlan;
        }
        public override double CevreHesabi()
        {
            return 2*_kisaKenar + 2* _uzunKenar;
        }

    }
    class Kup : Shape
    {
        public float _kenar;
        public override double AlanHesabi()
        {
            return 6 * _kenar * _kenar;
        }
        public override double CevreHesabi()
        {
            return 12 * _kenar;
        }
        public override double HacimHesabi()
        {
            return _kenar * _kenar * _kenar;
        }
    }
}
