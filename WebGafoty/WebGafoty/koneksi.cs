namespace WebGafoty
{
    public static class Koneksi
    {
        public static string DefaultConnection => "Server=TULALIT\\NGAWISISASI;Database=imoet;Trusted_Connection=True;TrustServerCertificate=True;";
    }


    public class Model
    {

    }

    public class edit
    {
        public static int IDPlaylist { get; set; }
        public static int ID_Edit { get; set; }
        public static int Absen_Edit { get; set; }
        public static string Nama_Edit { get; set; }
        public static string Judul_Edit { get; set; }
        public static byte[] Foto_edit { get; set; }
        public static byte[] Lagu_Edit { get; set; }
    }
}
