using System;
using System.Globalization;

namespace Wanjayyy
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Mengihtung luas bangun ruang silahkan masukan kode bangun ruang yang ingin dihitung luasnya:");

            string kode = Console.ReadLine();

            switch(kode)
            {
                case "a" or "A":
                    Console.WriteLine("Kubus");
                    break;
                case "b" or "B":
                    Console.WriteLine("balok");
                    break;
                case "c" or "C":
                    Console.WriteLine("tabung");
                    break;
                case "d" or "D":
                    Console.WriteLine("Kerucut");
                    break;
                case "e" or "E":
                    Console.WriteLine("bola");
                    break;
                default:
                    Console.WriteLine("Maaf kode yang Anda inputkan tidak ada");
                    break;
            }

            Console.WriteLine("Ketik 1 untuk lanjut");
            int lanjut = int.Parse(Console.ReadLine());
            if(lanjut == 1)
            {
                Console.Clear();
                run2();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Tq");
            }
        }

        static void run2()
        {
            Console.WriteLine("Tolong isi beberapa data berikut");

            Console.WriteLine("Nama");
            string nama = Console.ReadLine();

            Console.WriteLine("Kelas");
            string kelas = Console.ReadLine();

            Console.WriteLine("Berat badan");
            int bb = int.Parse(Console.ReadLine());

            Console.WriteLine("Alamat");
            string alt = Console.ReadLine();

            Console.WriteLine("No hp");
            Int64 nohp = Int64.Parse(Console.ReadLine());

            Console.WriteLine("Halo, " + nama + " kamu kelas " + kelas + " berat badanmu " + bb + "Kg kamu tinggal di " + alt + " Nomor HP mu " + nohp);
        }
    }
}