using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class GroupAccountAuthor
    {
        [Column("idAccount")]
        public int IdAccount { get; set; }
        [ForeignKey("IdAccount")]
        public Account Account { get; set; }

        [Column("idAuthor")]
        public int IdAuthor { get; set; }
        [ForeignKey("IdAuthor")]
        public Author Author { get; set; }
    }
}
