using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class GroupAccountBook
    {
        [Column("idAccount")]
        public int IdAccount { get; set; }
        [ForeignKey("IdAccount")]
        public Account Account { get; set; }

        [Column("idBook")]
        public int IdBook { get; set; }
        [ForeignKey("IdBook")]
        public Book Book { get; set; }
    }
}
