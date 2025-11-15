using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_tdottman.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Gender { get; set; }
        public int? Age { get; set; }

        [Display(Name ="IMDB Link")]
        public string? IMDB_Link { get; set; }
        public byte[]? Photo { get; set; }
    }
}
