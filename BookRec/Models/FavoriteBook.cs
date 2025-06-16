using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    [Table("favorite_books")]
    public class FavoriteBook
    {
        public int Id { get; set; }

        [Column("account_id")]
        public int AccountId { get; set; }

        [Column("book_id")]
        public int BookId { get; set; }

        [Column("marked_at")]
        public DateTime MarkedAt { get; set; }

        public Account Account { get; set; }
        public Book Book { get; set; }
    }
}
