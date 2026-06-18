using System;
using System.Globalization;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== ISI NAMA DAN GAJI ===");
        Console.WriteLine("=== NAMA : ===");
        string nama = Console.ReadLine();
        Console.WriteLine("=== GAJI : ===");
        if(int.TryParse(Console.ReadLine(), out int gaji) && gaji >= 0)
        {
            Console.WriteLine("Gaji berhasil diinput: " + gaji.ToString("C", new CultureInfo("id-ID")));
        }
        else
        {
            Console.WriteLine("Input tidak valid. Gaji harus berupa angka. Program berhenti.");
            return;
        }
        Console.WriteLine("=== STATUS :===");
        string status = Console.ReadLine();

        Karyawan K1 = new Karyawan(nama, gaji);
        K1.HitungGaji();

        if(status.ToString() == "Tetap")
        {
            KaryawanTetap KT1 = new KaryawanTetap(nama, gaji);
            KT1.HitungGaji();
        }
        else if(status.ToString() == "Kontrak")
        {
            KaryawanKontrak KK1 = new KaryawanKontrak(nama, gaji);
            KK1.HitungGaji();
        }
         else
        {
            Console.WriteLine("Status tidak valid. Harap masukkan 'Tetap' atau 'Kontrak'.");
        }

        Console.WriteLine("KETIK 1 UNTUK MENGULANG, KETIK 0 UNTUK BERHENTI");
        string ulang = Console.ReadLine();
        if(ulang == "1")
        {
            Main(args);
        }
         else if(ulang == "0")
        {
            Console.WriteLine("Program berhenti.");
        }
         else
        {
            Console.WriteLine("Input tidak valid. Program berhenti.");
        }
    }
}

class Karyawan
{
    public string Nama;
    public int Gaji;

    public Karyawan(string nama, int gaji)
    {
        Nama = nama;
        Gaji = gaji;
    }

    public virtual void HitungGaji()
    {
        Console.WriteLine("Gaji Karyawan: " + Gaji.ToString("C", new CultureInfo("id-ID")));
    }
}

class KaryawanTetap : Karyawan
{
    public KaryawanTetap(string nama, int gaji) : base(nama, gaji)
    {
    }
    public override void HitungGaji()
    {
        int gajiTotal = Gaji + 1000000;
        Console.WriteLine("Gaji Karyawan Tetap: " + gajiTotal.ToString("C", new CultureInfo("id-ID")));
    }
}

class KaryawanKontrak : Karyawan
{
    public KaryawanKontrak(string nama, int gaji) : base(nama, gaji)
    {
    }
    public override void HitungGaji()
    {
        int gajiTotal = Gaji - 500000;
        Console.WriteLine("Gaji Karyawan Kontrak: " + gajiTotal.ToString("C", new CultureInfo("id-ID")));
    }
}