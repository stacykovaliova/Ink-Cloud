using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class UserPreference
    {
        public int Id { get; set; }

        [Column("authors")]
        public string Authors { get; set; }

        [Column("account_id")]
        public int AccountId { get; set; }

        [Column("genre")]
        public string Genre { get; set; }

        [Column("country")]
        public string Country { get; set; }

        [Column("year_from")]
        public int YearFrom { get; set; }

        [Column("year_to")]
        public int YearTo { get; set; }

        [Column("min_page_count")]
        public int MinPageCount { get; set; }

        [Column("max_page_count")]
        public int MaxPageCount { get; set; }

        public Account Account { get; set; }
    }
}
