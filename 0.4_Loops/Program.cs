using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _0._4_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region for döngüsü

            // for(x,y,z)
            // x : başlangıç
            // y : bitiş
            // z : artış-azalış

            //int i;

            //for (i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine("Hello World");
            //}

            //for (int i = 1; i <= 50; i+=3)
            //{
            //    Console.WriteLine(i);
            //}

            //Console.Write("Lütfen ekrana yazılmasını istediğiniz adedi giriniz: ");
            //int finishValue = int.Parse(Console.ReadLine());

            //for (int i = 0; i < finishValue; i++)
            //{
            //    Console.WriteLine("Yaşasın Cumhuriyet");
            //}






            #endregion


            #region for döngüsü ile karar yapıları

            //for (int i = 0; i <=100; i++)
            //{
            //    if (i % 5 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}



            //int totalvalue = 0;
            //for (int i = 0; i <= 10;  i++)
            //{
            //    totalvalue += i;
            //}
            //Console.WriteLine(totalvalue);


            //int value = 0;

            //for (int i = 0; i <= 20; i++)
            //{
            //    if (i % 2 == 0)
            //        value += i;
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine("----------");
            //Console.WriteLine(value);

            //int bacterium = 1;
            //for (int i = 1; i <= 24; i++)
            //{
            //    bacterium *= 2;
            //    Console.WriteLine(i + ". Saatin sonunda bakteri sayısı: " + bacterium);
            //}



            #endregion

            #region While döngüsü

            //int i = 1;
            //while (i < 10)
            //{
            //    Console.WriteLine("Hello World");
            //    i++;
            //}

            //int i = 1;
            //while (i < 10)
            //{
            //    if (i % 3 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //    i++;
            //}

            //int i = 1;
            //int sum = 0;
            //while (i <= 10)
            //{
            //    sum += i;
            //    i++;
            //}
            //Console.WriteLine(sum);





            #endregion

            #region Örnek Sınav sorusu

            //Klavyeden girilen 3 basamaklı sayının basamakları toplamını hesaplayan kodu yazınız

            Console.Write("Sayıyı Giriniz: ");
            int number = int.Parse(Console.ReadLine());

            int ones, tens, hundreds;
            int sum;

            ones = number % 10;
            hundreds = number / 100;
            tens = (number % 100) / 10;

            sum = ones + tens + hundreds;
            Console.WriteLine(sum);


                



            


            

             



            #endregion
            Console.Read();


        }
    }
}
