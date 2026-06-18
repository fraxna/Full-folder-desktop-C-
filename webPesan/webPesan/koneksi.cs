namespace webPesan
{
    public class koneksi
    {
        public static string DefaultConnection => "Server=TULALIT\\NGAWISISASI;Database=restoP2;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public class Model
    {
        public static string nama { get; set; }
        public static bool cpass {  get; set; }
        public static int tPoin { get; set; }
        public static string id { get; set; }
        public static bool Added { get; set; }
        public static string Nohp { get; set; }
        public static string ORDERID { get; set; } = "0";
    }

    public class Pilihhhhh
    {
        public static int IDPilih { get; set; }
        public static string Nama { get; set; }
        public static int Price { get; set; }
        public static string Photo { get; set; }
    }

    public class LoginAPI
    {
        public static string IDMem { get; set; }
        public static string Nama { get; set; }
    }

    public class Tumbas
    {
        public static string OrderID { get; set; }
    }
}
