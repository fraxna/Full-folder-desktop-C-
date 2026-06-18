using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ekskulP6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Masukkan Data Karyawan: ");
            Console.WriteLine("Nama Karyawan: ");
            string namaIn = Console.ReadLine();
            karyawan karyawan1 = new karyawan();
            if (!string.IsNullOrEmpty(namaIn))
            {
                karyawan1.Nama = namaIn;
                Console.WriteLine("Gaji Karyawan: ");

                if (Int64.TryParse(Console.ReadLine(), out Int64 gaji))
                {
                    karyawan1.GajiPokok = gaji;
                    karyawan1.TampilkanData();

                    Console.WriteLine("Ketik 1 untuk mengulang");
                    string ulang = Console.ReadLine();
                    if (ulang == "1")
                    {
                        Console.Clear();
                        Main(args);
                    }
                }
                else
                {
                    Console.WriteLine("Gaji Karyawan harus berupa angka.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Nama Karyawan tidak boleh kosong.");
                return;
            }
        }
    }

    class karyawan
    {
        public string Nama;
        public Int64 GajiPokok;

        private Double HitungPajak()
        {
            Int64 pajak = GajiPokok * 10 / 100;
            return(pajak);
        }

        private Double HitungGajiBersih()
        {
            Int64 gajiBersih = GajiPokok - (Int64)HitungPajak();
            return(gajiBersih);
        }

        public void TampilkanData()
        {
            Console.WriteLine("Nama Karyawan: " + Nama);
            Console.WriteLine("Gaji Karyawan: " + GajiPokok.ToString("C", new CultureInfo("id-ID")));
            Console.WriteLine("Pajak Karyawan: " + HitungPajak().ToString("C", new CultureInfo("id-ID")));
            Console.WriteLine("Gaji Bersih Karyawan: " + HitungGajiBersih().ToString("C", new CultureInfo("id-ID")));
        }
    }
}