using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class Author
    {
        [Key]
        [Column("idAuthor")]
        public int IdAuthor { get; set; }

        [Required]
        [Column("lastName")]
        public string LastName { get; set; }

        [Column("firstName")]
        public string FirstName { get; set; }

        [Column("middleName")]
        public string MiddleName { get; set; }

        [Column("lifeYears")]
        public string LifeYears { get; set; }

        [Column("idCountry")]
        public int? IdCountry { get; set; }

        [ForeignKey("IdCountry")]
        public Country Country { get; set; }

        public ICollection<Book> Books { get; set; }
        public ICollection<GroupAccountAuthor> AccountAuthors { get; set; }
    }
}
