using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _0._6_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Temel Dizi Örnekleri

            //Değişken_türü[] Dizi_adı = new Değişken_türü[Eleman Sayısı];

            //string[] colors = new string[4];
            //colors[0] = "kırmızı";
            //colors[1] = "beyaz";
            //colors[2] = "siyah";
            //colors[3] = "pembe";

            //Console.WriteLine(colors[0]);

            //string[] cities = { "Denizli", "Bursa", "İstanbul" };   
            //Console.WriteLine(cities[2]);
            // farklı bi dizi oluşturma yolu





            #endregion

            #region Dizideki tüm elemanları listeleme

            //string[] colors = { "Sarı", "Kırmızı", "Mavi", "Beyaz", "Pembe" };
            //for (int i = 0; i < colors.Length; i++)
            //{
            //    Console.WriteLine(colors[i]);
            //}

            //int[] myArray = { 25, 65, 7, 454, 34345, 54 };
            //int maxNumber = myArray[0];

            //for (int i = 0; i < myArray.Length; i++)
            //{
            //    if (myArray[i] > maxNumber)
            //    {
            //        maxNumber = myArray[i]; 
            //    }
            //}
            //Console.WriteLine(maxNumber);

            //int[] number = { 1, 4, 545, 7, 9, 8, 15 };
            //Array.Sort(number);
            //for (int i = 0; i < number.Length; i++)
            //{
            //    Console.WriteLine(number[i]);
            //}

            //int[] number = { 1, 4, 545, 7, 9, 8, 15 };
            //Array.Reverse(number);
            //for (int i = 0; i < number.Length; i++)
            //{
            //    Console.WriteLine(number[i]);
            //}


            #endregion

            #region Dizi Metotları


            //string[] customers = { "Ali", "Mehmet", "Ali", "Ayşe", "Elif" };
            //int index = Array.IndexOf(customers, "Ayşe");
            //Console.WriteLine(index);


            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, };
            //Console.WriteLine("Dizinin en büyük elemanı: " + numbers.Max() + " "  + "Dizinin en küçük elemanı: " + numbers.Min());



            #endregion


            #region Kullanıcıdan değer alma

            //string[] cities = new string[5];

            //for (int i = 0; i < cities.Length; i++)
            //{
            //    Console.Write($"Lütfen {i + 1}. Şehri Giriniz: ");
            //    cities[i] = Console.ReadLine();
            //}
            //Console.WriteLine();
            //Console.WriteLine("--------------------------");

            //for (int i = 0; i < cities.Length; i++)
            //{  Console.WriteLine(cities[i]); }

            //int[] numbers = { 21, 43, 76, 34, 78, 324, 65346, 3, 5 };
            //Console.WriteLine("Listemizde bulunan sayılar: " +  string.Join(", ", numbers));
            //Console.WriteLine();
            //Console.WriteLine("Çift Sayılar");
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
                
            //}


            #endregion



            Console.Read();


        }
    }
}
