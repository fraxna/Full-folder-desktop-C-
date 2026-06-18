using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pertemuan_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] NIlai = {100, 80, 90, 70, 60};

            Console.WriteLine("Seluruh nilai gembul : ");
            for (int i = 0; i < NIlai.Length; i++)
            {
                Console.WriteLine("Nilai ke-" + (i + 1) + " : " + NIlai[i]);
            }

            int Seluruh = 0;
            for(int i = 0; i < NIlai.Length; i++)
            {
                Seluruh += NIlai[i];
            }

            Console.WriteLine("Jumlah seluruh nilai gembul : " + Seluruh);

            int avg = Seluruh / NIlai.Length;

            Console.WriteLine("Rata-rata nilai gembul : " + avg);

            Console.WriteLine("Nilai terbesar : " + NIlai.Max());

            int[] genap = {5,8,12,7,9,10};
            int keep = 0;

            for (int i = 0; i < genap.Length; i++)
            {
                if (genap[i] % 2 == 0)
                {
                    Console.WriteLine("Bilangan genap : " + genap[i]);
                    keep = keep + genap[i];
                }
            }

            Console.WriteLine("Total bilangan genap : " + keep);
        }
    }
}
