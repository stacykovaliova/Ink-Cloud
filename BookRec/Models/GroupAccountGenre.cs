using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class GroupAccountGenre
    {
        [Column("idAccount")]
        public int IdAccount { get; set; }
        [ForeignKey("IdAccount")]
        public Account Account { get; set; }

        [Column("idGenre")]
        public int IdGenre { get; set; }
        [ForeignKey("IdGenre")]
        public Genre Genre { get; set; }
    }
}
