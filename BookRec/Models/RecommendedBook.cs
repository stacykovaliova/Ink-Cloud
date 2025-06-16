using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    [Table("recommended_books")]
    public class RecommendedBook
    {
        public int Id { get; set; }

        [Column("account_id")]
        public int AccountId { get; set; }

        [Column("book_id")]
        public int BookId { get; set; }

        [Column("recommended_at")]
        public DateTime RecommendedAt { get; set; }

        public Account Account { get; set; }
        public Book Book { get; set; }
    }
}
