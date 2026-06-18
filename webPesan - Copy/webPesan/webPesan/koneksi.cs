namespace webPesan
{
    public class koneksi
    {
        public static string DefaultConnection => "Server=TULALIT\\NGAWISISASI;Database=Resto2018;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public class Model
    {
        public static string nama { get; set; }
        public static bool cpass {  get; set; }
        public static int tPoin { get; set; }
        public static string id { get; set; }
        public static bool Added { get; set; }
        public static string ORDERID { get; set; } = "0";
    }
}
