using System.ComponentModel.DataAnnotations;

namespace webpin.Models
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        public string JudulBuku { get; set; } = string.Empty;
        [Required]
        public string Penulis { get; set; } = string.Empty ;
        [Required]
        public string Penerbit { get; set; } = string.Empty;
        [Required]
        public string Sinopsis {  get; set; } = string.Empty ;
        [Required]
        public int Stok { get; set; }
        [Required]
        public int Tahun {  get; set; }
    }
}
