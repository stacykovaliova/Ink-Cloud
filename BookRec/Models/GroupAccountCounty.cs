using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class GroupAccountCountry
    {
        [Column("idAccount")]
        public int IdAccount { get; set; }
        [ForeignKey("IdAccount")]
        public Account Account { get; set; }

        [Column("idCountry")]
        public int IdCountry { get; set; }
        [ForeignKey("IdCountry")]
        public Country Country { get; set; }
    }
}
