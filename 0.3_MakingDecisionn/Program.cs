using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _0._3_MakingDecisionn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region if Else

            //Console.Write("Lütfen Şifreyi Giriniz: ");
            //string password;
            //password = Console.ReadLine();
            //if (password == "abcd")
            //{
            //    Console.WriteLine("Girdiğiniz Şifre Doğru!");
            //}
            //else
            //{
            //    Console.WriteLine("Girdiğiniz Şifrre Yanlış!");

            //}

            //string capital, country;

            //Console.Write("Lütfen Başkentinizi Giriniz: ");
            //capital = Console.ReadLine();
            //Console.Write("Lütfen Ülkenizi Giriniz: ");
            //country = Console.ReadLine();
            //if (capital == "ankara" & "country" == "türkiye")
            //{
            //    Console.Write("Veriler Doğrulandı!");
            //}
            //else
            //{
            //    Console.Write("Hatalı Veri Girdisi!");
            //}

            //int number;
            //Console.Write("Lütfen Sayıyı giriniz: ");
            //number = int.Parse(Console.ReadLine());
            //if (number == 5)
            //{
            //    Console.WriteLine("Sayı Doğru!");
            //}
            //else
            //{
            //    Console.WriteLine("Sayı Doğru Değil!");
            //}

            //int exam1, exam2, exam3, average;
            //string result = " Hata";
            //Console.Write("1.Sınav notu: ");
            //exam1 = int.Parse(Console.ReadLine());
            //Console.Write("2.Sınav notu: ");
            //exam2 = int.Parse(Console.ReadLine());
            //Console.Write("3.Sınav notu: ");
            //exam3 = int.Parse(Console.ReadLine());
            //average = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine("Sınavların Ortalaması: " + average);

            //if (average > 0 & average <= 50)
            //{
            //    result = "Sonuc Vasat";
            //}
            //if (average < 84 & average > 50)
            //{
            //    result = "Sonuc Ortalama";
            //}
            //if (average > 84)
            //{
            //    result = "Sonuc Başarılı";
            //}

            //Console.WriteLine(result);

            //string city;
            //Console.Write("Lütfen Şehir Girişi Yapınız: ");
            //city = Console.ReadLine();
            //if (city == "adana" | city == "istanbul" | city == "denizli" | city == "ankara")
            //{
            //    Console.WriteLine("Şehriniz Mevcut");
            //}
            //else
            //{
            //    Console.WriteLine("Şehriniz Mevcut Değil");
            //}






            #endregion

            #region Mod İşlemleri

            //Console.Write("Lütfen 1. Sayıyı Giriniz: ");
            //int number1 = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2. Sayıyı Giriniz: ");
            //int number2 = int.Parse(Console.ReadLine());

            //int result = number1 % number2;

            //Console.Write("1. sayının 2. sayıya bölümünden kalan:" + result );

            #endregion

            #region Switch Case

            //Console.Write("Lütfen Ay Girişi Yapınız: ");
            //int monthNumber = int.Parse(Console.ReadLine());

            //switch(monthNumber)
            //{
            //    case 1 : Console.WriteLine("Ocak"); break;
            //    case 2: Console.WriteLine("Şubat"); break;
            //    case 3: Console.WriteLine("Mart"); break;
            //    case 4: Console.WriteLine("Nisan"); break;
            //    case 5: Console.WriteLine("Mayıs"); break;
            //    case 6: Console.WriteLine("Haziran"); break;
            //    case 7: Console.WriteLine("Temmuz"); break;
            //    case 8: Console.WriteLine("Ağustos"); break;
            //    case 9: Console.WriteLine("Eylül"); break;
            //    case 10: Console.WriteLine("Ekim"); break;
            //    case 11: Console.WriteLine("Kasım"); break;
            //    case 12: Console.WriteLine("Aralık"); break;

            //    }

            #region Switch Case ile hesap makinesi

            //int number1, number2, result;
            //char symbol;

            //Console.Write("Lütfen 1.sayıyı giriniz: ");
            //number1 = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2.sayıyı giriniz: ");
            //number2 = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Yapmak İstediğiniz İşlemi Seçiniz: ");
            //symbol = char.Parse(Console.ReadLine());

            //switch (symbol) 
            //{
            //    case '+':
            //        result = number1 + number2;
            //        Console.WriteLine("Toplam: " + result);
            //        break;
            //    case '-':
            //        result = number1 - number2;
            //        Console.WriteLine("Fark: " + result);
            //        break;
            //    case '*':
            //        result = number1 * number2;
            //        Console.WriteLine("Çarpım: " + result);
            //        break;
            //    case '/':
            //        result = number1 / number2;
            //        Console.WriteLine("Bölüm: " + result);
            //        break;
            //}





            #endregion






            #endregion





            Console.Read();
        }
    }
}
