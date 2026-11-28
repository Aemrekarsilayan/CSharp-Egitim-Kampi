using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_MainSubjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Yazdırma Komutları
            //Console.Write("Hello World");
            //Console.WriteLine("Selam");

            //Console.WriteLine("**** Yemek Çeşitleri ****");
            //Console.WriteLine();
            //Console.WriteLine("Çorbalar");
            //Console.WriteLine("Ana Yemekler");
            //Console.WriteLine("Soğuk Başlangıçlar");
            //Console.WriteLine("Salatalar");
            //Console.WriteLine("Tatlılar");
            //Console.WriteLine("İçecekler");
            //Console.WriteLine();

            #endregion

            #region String Değişkenler
            //String
            // Değişken_türü Değişken_adı

            //string name;
            //name = "Ahmet Emre";
            //Console.Write(name);

            string customerName;
            string customerSurname;
            string customerEmail;
            string customerPhone;
            string district, city;

            customerName = "Ahmet Emre";
            customerSurname = "Karşılayan";
            customerPhone = "+90 500 400 30 20";
            customerEmail = "deneme@gmail.com";
            district = "Serinhisar";
            city = "Denizli";

            Console.WriteLine("***** Rezervasyon Kartı *****");
            Console.WriteLine();
            Console.WriteLine("------------------------------");
            Console.WriteLine("Müşteri:" + customerName + " " + customerSurname);
            Console.WriteLine("İletişim:" + customerEmail + " // " + customerPhone);
            Console.WriteLine("Adres:" + district + "// " + city);

            customerName = "Ayşegül";
            customerSurname = "Kaya";
            customerPhone = "+90 700 500 40 30";
            customerEmail = "deneme@gmail.com";
            district = "Acıpayam";
            city = "Denizli";

            Console.WriteLine();
            Console.WriteLine("------------------------------");
            Console.WriteLine();
            Console.WriteLine("Müşteri:" + customerName + " " + customerSurname);
            Console.WriteLine("İletişim:" + customerEmail + " // " + customerPhone);
            Console.WriteLine("Adres:" + district + "// " + city);
            Console.WriteLine();
            Console.WriteLine("------------------------------");







            #endregion

            #region Int Değişkenler
            //int
            //int number = 25;
            //Console.WriteLine(number);

            int hamburgerPrice = 300;
            int cokePrice = 55;
            int waterPrice = 15;
            int friesPrice = 100;
            int pizzaPrice = 300;
            int lemonadePrice = 70;

            Console.WriteLine("***** Restoran Menü Fiyatı *****");
            Console.WriteLine();
            Console.WriteLine("Hamburger: " + hamburgerPrice + " TL");
            Console.WriteLine("Pizza: " + pizzaPrice + " TL");
            Console.WriteLine("Kola: " + cokePrice + " TL");
            Console.WriteLine("Limonata: " + lemonadePrice + " TL");
            Console.WriteLine("Kızartma: " + friesPrice + " TL");
            Console.WriteLine("Su: " + waterPrice +  " TL");
            Console.WriteLine();

            int hamburgerCount;
            int pizzaCount;
            int cokeCount;
            int waterCount;
            int friesCount;
            int lemonadeCount;

            int totalhamburgerPrice;
            int totalCokePrice;
            int totalWaterPrice;
            int totalFriesPrice;
            int totalPizzaPrice;
            int totalLemonadePrice;

            hamburgerCount = 3;
            cokeCount = 3;
            waterCount = 3;
            friesCount = 2;
            lemonadeCount = 1;
            pizzaCount = 0;

            totalhamburgerPrice = hamburgerPrice * hamburgerCount;
            totalCokePrice = cokePrice * cokeCount;
            totalWaterPrice = waterPrice * waterCount;
            totalLemonadePrice = lemonadePrice * lemonadeCount;
            totalFriesPrice = friesPrice * friesCount;
            totalPizzaPrice = pizzaPrice * pizzaCount;

            Console.WriteLine("-----------------");
            Console.WriteLine("Hamburger Tutarı : " + totalhamburgerPrice + " TL");
            Console.WriteLine("Pizza Tutarı: "  + totalPizzaPrice + "TL");
            Console.WriteLine("Kızartma Tutarı: "  + totalFriesPrice + "TL");
            Console.WriteLine("Kola Tutarı: " + totalCokePrice + "TL");
            Console.WriteLine("Limonata Tutarı: "  + totalLemonadePrice + "TL");
            Console.WriteLine("SU Tutarı: "  + totalWaterPrice + "TL");
            Console.WriteLine();

            int totalPrice = totalCokePrice + totalWaterPrice + totalFriesPrice + totalhamburgerPrice + totalLemonadePrice + totalPizzaPrice;
            Console.WriteLine("Toplam Ödeme:" + totalPrice + " TL ");











            #endregion

            Console.Read();
        }
    }
}




//Yazdırma Komutları