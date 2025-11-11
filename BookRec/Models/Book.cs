using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class Book
    {
        [Key]
        [Column("idBook")]
        public int IdBook { get; set; }

        [Required]
        [Column("title")]
        public string Title { get; set; }

        [Column("annotation")]
        public string Annotation { get; set; }

        [Column("idAuthor")]
        public int? IdAuthor { get; set; }

        [ForeignKey("IdAuthor")]
        public Author Author { get; set; }

        [Column("pageCount")]
        public int? PageCount { get; set; }

        [Column("cover")]
        public string Cover { get; set; }

        [Column("yearWritten")]
        public int? YearWritten { get; set; }

        public ICollection<GroupBookGenre> BookGenres { get; set; }
        public ICollection<GroupAccountBook> AccountBooks { get; set; }
    }
}
