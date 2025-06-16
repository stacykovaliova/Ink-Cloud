namespace BookRec.Models
{
    public class BookPreferences
    {
        public List<string> Author { get; set; }
        public List<string> Genre { get; set; }
        public List<int> Year { get; set; }
        public List<int> Rating { get; set; }
        public List<int> Page_Count { get; set; }
        public List<string> Country { get; set; }
    }
}