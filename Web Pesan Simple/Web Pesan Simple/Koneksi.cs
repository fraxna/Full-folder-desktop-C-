namespace Web_Pesan_Simple
{
    public class Koneksi
    {
        public static string Conn = "Server=TULALIT\\NGAWISISASI;Database=restoP2;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public class Member
    {
        public static string Name { get; set; }
        public static string IDmem { get; set; }
        public static bool Cpass { get; set; }
        public static bool Pesan { get; set; }
    }
}
