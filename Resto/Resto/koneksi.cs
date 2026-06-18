using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resto
{
    internal class koneksi
    {

        public static string name {  get; set; }
        public static string conn = "Data Source = TULALIT\\NGAWISISASI; Initial Catalog = Resto2018; Integrated Security = TRUE";
    }

    public class Model
    {
        public static string name { get; set; }
        public static string id { get; set; }

        public static int idMem { get; set; }

        public static string porole { get; set; }
        public static bool cPass { get; set; }
    }


    public class Order
    {
        public static bool Added { get; set; }
        public static string idOrder { get; set; }
        public static string orderDelete { get; set; }
    }
}
