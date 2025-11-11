using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class GroupBookGenre
    {
        [Column("idBook")]
        public int IdBook { get; set; }

        [ForeignKey("IdBook")]
        public Book Book { get; set; }

        [Column("idGenre")]
        public int IdGenre { get; set; }

        [ForeignKey("IdGenre")]
        public Genre Genre { get; set; }
    }
}
