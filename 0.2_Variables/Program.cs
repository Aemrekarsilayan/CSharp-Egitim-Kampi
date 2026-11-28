using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double Değişkenler
            //double number;
            //number = 4.85;
            //Console.WriteLine(number);
            //Console.Read();

            //Console.WriteLine("**** Fiyat Listesi****");
            //Console.WriteLine();
            //Console.WriteLine();

            //double applePrice, orangePrice, strawberryPrice, potatoPrice, tomatoPrice;

            //applePrice = 14.56;
            //orangePrice = 12.23;
            //strawberryPrice = 9.94;
            //potatoPrice = 5.23;
            //tomatoPrice = 4.56;

            //Console.WriteLine("Elma birim fiyatı: " + applePrice + " TL ");
            //Console.WriteLine("Portakal birim fiyatı: " + orangePrice + " TL ");
            //Console.WriteLine("Çilek birim fiyatı: " + strawberryPrice + " TL ");
            //Console.WriteLine("Patates birim fiyatı: " + potatoPrice + " TL ");
            //Console.WriteLine("Domates birim fiyatı: " + tomatoPrice + " TL ");


            //double appleGram, orangeGram, strawberryGram, potatoGram, tomatoGram;

            //appleGram = 1.234;
            //orangeGram = 2.545;
            //strawberryGram = 4.453;
            //potatoGram = 3.453;
            //tomatoGram = 3.210;

            //double appleTotalPrice = applePrice * appleGram;
            //double orangeTotalPrice = orangePrice * orangeGram;
            //double strawberryTotalPrice = strawberryGram * strawberryGram;
            //double potatoTotalPrice = potatoPrice * potatoGram;
            //double tomatoTotalPrice = tomatoPrice * tomatoGram;

            //Console.WriteLine();
            //Console.WriteLine();

            //Console.WriteLine("Alınan ürün: Elma -" + " " + "Birim Fiyatı:" + applePrice + " " + "Gramaj:" + " " + appleGram + " " + " - Toplam Tutar:" + " " + appleTotalPrice);
            //Console.WriteLine("Alınan ürün: Portakal -" + " " + "Birim Fiyatı:" + orangePrice + " " + "Gramaj:" + " " + appleGram + " " + " - Toplam Tutar:" + " " + appleTotalPrice);
            //Console.WriteLine("Alınan ürün: Çilek -" + " " + "Birim Fiyatı:" + strawberryPrice + " " + "Gramaj:" + " " + strawberryGram + " " + " - Toplam Tutar:" + " " + strawberryTotalPrice);
            //Console.WriteLine("Alınan ürün: Patates -" + " " + "Birim Fiyatı:" + potatoPrice + " " + "Gramaj:" + " " + potatoGram + " " + " - Toplam Tutar:" + " " + tomatoTotalPrice);
            //Console.WriteLine("Alınan ürün: Domates -" + " " + "Birim Fiyatı:" + tomatoPrice + " " + "Gramaj:" + " " + tomatoGram + " " + " - Toplam Tutar:" + " " + tomatoTotalPrice);


            //double shoppingTotalPrice = appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + potatoTotalPrice + tomatoTotalPrice;
            //Console.WriteLine();
            //Console.WriteLine("Alışverişteki Toplam Tutar: " + shoppingTotalPrice +  "TL");

            #endregion


            #region Char Değişkenler

            //char symbol;
            //symbol = 'a';

            //Console.WriteLine(symbol);

            #endregion

            #region Klavyeden Veri Girişleri String Değişkenler

            //Console.WriteLine("**** Charp Hava Yolları Yolcu Bilgisi ****");
            //Console.WriteLine();

            //string passengerName, passengerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdentityNumber;

            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("İlçe Bilgisi: ");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("Şehir Bilgisi: ");
            //passengerCity = Console.ReadLine();

            //Console.Write("Yaş Bilgisi: ");
            //passengerAge = Console.ReadLine();

            //Console.Write("Kimlik Bilgisi: ");
            //passengerIdentityNumber = Console.ReadLine();

            //Console.WriteLine();

            //Console.WriteLine("-------------------");

            //Console.WriteLine("Yolcu: " + passengerName + " " + passengerSurname + " // " + passengerDistrict + "/" + passengerCity +  "// " + passengerAge + "// " + passengerIdentityNumber);


            #endregion

            #region Klavyeden Tam Sayı Girişleri Ve Dönüşümler

            //int shoesPrice, computerPrice, chairPrice, tvPrice;

            //shoesPrice = 4000;
            //computerPrice = 45000;
            //chairPrice = 10000;
            //tvPrice = 30000;

            //int shoesCount, computerCount, chairCount, tvCount;

            //Console.Write("Lütfen aldığınız ayakkabı miktarını giriniz: ");
            //shoesCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız bilgisayar miktarını giriniz: ");
            //computerCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız sandalye miktarını giriniz: ");
            //chairCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız tv miktarını giriniz: ");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice = shoesCount * shoesPrice + computerCount * computerPrice + chairCount * chairPrice + tvCount * tvPrice;

            //Console.WriteLine();

            //Console.WriteLine("Toplam Ödemeniz Gereken Tutar : " + totalPrice);





            #endregion


            #region Klavyeden ondalıklı sayı işlemleri;

            //double exam1, exam2, exam3, result;

            //Console.Write("Lütfen 1. Sınav notunu giriniz: ");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2. Sınav notunu giriniz: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 3. Sınav notunu giriniz: ");
            //exam3 = double.Parse(Console.ReadLine());

            //result = (exam1 + exam2 + exam3) / 3;

            //Console.WriteLine();
            //Console.WriteLine("Sınav Ortalamanız: " + result);


            #endregion


            #region Klavyeden Karakter Girişi

            //char gender;

            //Console.Write("Lütfen Cinsiyet Giriniz: ");
            
            //gender = char.Parse(Console.ReadLine());

            //Console.WriteLine("Seçtiğiniz Cinsiyet : " + gender);


            #endregion


            //Console.Read();
        }
    }
}
