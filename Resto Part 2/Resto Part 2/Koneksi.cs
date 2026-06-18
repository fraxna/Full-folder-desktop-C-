using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resto_Part_2
{
    internal class Koneksi
    {
        public static string conn = "Data Source= TULALIT\\NGAWISISASI;Initial Catalog=restoP2; Integrated Security=True";
    }

    public class User
    {
        public static string Nama { get; set; }
    }
}
