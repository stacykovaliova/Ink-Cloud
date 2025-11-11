using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class Account
    {
        [Key]
        [Column("idAccount")]
        public int IdAccount { get; set; }

        [Required]
        [Column("username")]
        public string Username { get; set; }

        [Required]
        [Column("passwordHash")]
        public string PasswordHash { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("timePeriod")]
        public string? TimePeriod { get; set; }

        [Column("maxPages")]
        public int? MaxPages { get; set; }

        [Column("minPages")]
        public int? MinPages { get; set; }

        public ICollection<GroupAccountGenre> AccountGenres { get; set; }
        public ICollection<GroupAccountBook> AccountBooks { get; set; }
        public ICollection<GroupAccountAuthor> AccountAuthors { get; set; }
        public ICollection<GroupAccountCountry> AccountCountries { get; set; }
    }
}
