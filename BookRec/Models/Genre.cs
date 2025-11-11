using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class Genre
    {
        [Key]
        [Column("idGenre")]
        public int IdGenre { get; set; }

        [Required]
        [Column("genreName")]
        public string GenreName { get; set; }

        [Column("description")]
        public string Description { get; set; }

        public ICollection<GroupBookGenre> BookGenres { get; set; }
        public ICollection<GroupAccountGenre> AccountGenres { get; set; }
    }
}
