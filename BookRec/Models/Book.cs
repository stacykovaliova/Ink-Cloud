using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Description { get; set; }
        public int Page_Count { get; set; }
        public string Cover_Image { get; set; }
        public double Rating { get; set; }
        public string Genre { get; set; }
        public string Country { get; set; }
    }
}