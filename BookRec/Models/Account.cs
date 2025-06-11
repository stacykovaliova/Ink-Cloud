using System.ComponentModel.DataAnnotations;

namespace BookRec.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}