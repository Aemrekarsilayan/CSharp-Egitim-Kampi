using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace _0._8_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Geriye Değer Döndürmeyen Metotlar
            //()
            //Geriye değer döndürmeyen metotlar = Void

            //void CustomerList()
            //{
            //    Console.WriteLine("Ahmet Emre");
            //    Console.WriteLine("Mehmet");
            //    Console.WriteLine("Ali");
            //    Console.WriteLine("Ayşe");

            //}

            //CustomerList();

            //void Sum()
            //{
            //    int x = 1;
            //    int y = 2;
            //    int z = x + y;
            //    Console.WriteLine(z);
            //}

            //Sum();





            //Console.Read();


            #endregion

            #region Geriye Değer Döndürmeyen Parametreli Metotlar

            //void WriteMethod(string customerName)
            //{
            //    Console.WriteLine(customerName);
            //}
            //WriteMethod("AEK");


            //void CustomerCard(string name, string surName)
            //{
            //    Console.WriteLine("Müşteri: " + name + " " + surName);
            //}
            //CustomerCard("Ahmet Emre", "Karşılayan");
            //CustomerCard("Ayşe", "Yıldız");



            //Console.Read();
            #endregion

            #region Geriye Değer Döndürmeyen int Parametreli Metotlar

            //void Sum(int number1, int number2, int number3)
            //{
            //    int result = number1 + number2 + number3;
            //    Console.WriteLine(result);
            //}

            //Sum(4, 5, 6);


            #endregion

            #region Geriye Değer Döndüren Metotlar

            //string CustomerName
            //{
            //    return "AEK";
            //}
            //CustomerName();

            //string StundentCard()
            //{
            //    string name = "ALİ";
            //    string surname = "Kaya";

            //    return name + " " + surname;
            //}
            //Console.WriteLine(StundentCard());







            #endregion


            #region Geriye Değer Döndüren String Parametreli Metotlar

            //string CountryCard(string CountryName, string Capital, string FlagColor)
            //{
            //    string Cardinfo = "- ülke:" + CountryName + "- başkent:" + Capital + "- bayrak rengi: " + FlagColor;
            //    return Cardinfo;
            //}
            //string x, y, z;
            //Console.Write("ülke adını giriniz:");
            //x = Console.ReadLine();

            //Console.Write("başkenti giriniz:");
            //y = Console.ReadLine();

            //Console.Write("bayrak rengini giriniz:");
            //z = Console.ReadLine();

            //Console.WriteLine(CountryCard(x, y, z));

            #endregion

            #region Geriye Değer Döndüren int Parametreli Metotlar

            //int Sum(int number1, int number2)
            //{
            //    int result = number1 + number2;
            //    return result;
            //}
            //int x, y;

            //Console.Write("1. sayıyı giriniz: ");
            //x = int.Parse(Console.ReadLine());

            //Console.Write("2. sayıyı giriniz: ");
            //y = int.Parse(Console.ReadLine());

            //Console.WriteLine();

            //Console.WriteLine("Girdiğiniz sayıların toplamı: " + Sum(x, y));

            #endregion




            Console.Read();

        }
    }
}
