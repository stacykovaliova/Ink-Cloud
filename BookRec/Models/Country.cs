using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRec.Models
{
    public class Country
    {
        [Key]
        [Column("idCountry")]
        public int IdCountry { get; set; }

        [Required]
        [Column("countryName")]
        public string CountryName { get; set; }

        public ICollection<Author> Authors { get; set; }
        public ICollection<GroupAccountCountry> AccountCountries { get; set; }
    }
}
