using System;
using System.Globalization;

namespace Wanjayyy
{
    class Program
    {
        static void Main(string[] args)
        {
            int HargaBuku = 5000;
            int jmlBuku = 5;
            int hargaBupen = 2000;
            int jmlPulpen = 10;

            int totalBelanjaan = (HargaBuku * jmlBuku) + (hargaBupen * jmlPulpen);

            Console.WriteLine("Total Belanjaan Anda Adalah : " + totalBelanjaan.ToString("C", new CultureInfo("id-ID")));

            ///T2/////

            int T = 100;
            int uts = 80;
            int UAS = 90;

            int na = (T * 30 / 100) + (uts * 30 / 100) + (UAS * 40 / 100);

            Console.WriteLine("Nilai Akhir Anda Adalah : " + na);

            /////T3///////

            int Nilai = 90;

            if (Nilai >= 85)
            {
                Console.WriteLine("Predikat-A");
            }
            else
            {
                if (Nilai >= 75)
                {
                    Console.WriteLine("Predikat-B");
                }
                else
                {
                    Console.WriteLine("Predikat-C");
                }
            }

            ////T4///////

            for(int n = 1; n <= 10; n++)
            {
                if (n % 2 == 0)
                {
                    Console.WriteLine(n + " Adalah bilangan genap");
                }
                else
                {
                    Console.WriteLine(n + " Adalah bilangan ganjil");
                }
            }

            ///T5//////

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Pilihan-" + i);
            }
            Console.WriteLine("Pilih Salah Satu Menu Diatas");

            int rd = int.Parse(Console.ReadLine());

            switch (rd)
            {
                case 1:
                    Console.WriteLine("Tambah");
                    break;
                case 2:
                    Console.WriteLine("Edit");
                    break;
                case 3:
                    Console.WriteLine("Delete");
                    break;
                default:
                    Console.WriteLine("Menu tidak valid");
                    break;
            }
        }
    }
}