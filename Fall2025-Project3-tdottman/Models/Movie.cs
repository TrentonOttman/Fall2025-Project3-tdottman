using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_tdottman.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;

        [Display(Name = "IMDB Link")]
        public string? IMDB_Link { get; set; }
        public string? Genre { get; set; }
        public int? Year { get; set; }
        public byte[]? Poster { get; set; }
    }
}
