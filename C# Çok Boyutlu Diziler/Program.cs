using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Çok_Boyutlu_Diziler
{
    class Program
    {
        static void Main(string[] args)
        {
            int satır, sütün;
            Console.Write("Satır Sayısı Girin:");
            satır = Convert.ToInt16(Console.ReadLine());
            Console.Write("Sütün Sayısı Girin:");
            sütün = Convert.ToInt16(Console.ReadLine());
            int[,] matris = new int[satır, sütün];
            for (int i = 0; i < satır; i++)
            {
                for ( int j=0; j<sütün; j++)
                {
                    Console.Write("Matrisin {0} *{1} Değeri:", i + 1, j + 1);
                    matris[i, j] = Convert.ToInt16(Console.ReadLine());
                }
                Console.Read();
            }
            int a, b, c, d, sonuc;
            Console.Write("A Değeri:");
            a = Convert.ToInt16(Console.ReadLine());
            Console.Write("B Değeri:");
            b = Convert.ToInt16(Console.ReadLine());
            Console.Write("C Değeri:");
            c = Convert.ToInt16(Console.ReadLine());
            Console.Write("D Değeri:");
            d = Convert.ToInt16(Console.ReadLine());
            sonuc = Math.Abs(a * b) - (c * d);
            Console.Write("Determinat:" + sonuc);
            Console.Read();

        }
    }
}
