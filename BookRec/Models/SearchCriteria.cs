namespace BookRec.Models
{
    public class SearchCriteria
    {
        public List<string> Authors { get; set; } = new List<string>();
        public List<string> Genres { get; set; } = new List<string>();
        public List<int> Years { get; set; } = new List<int>();
        public List<double> Ratings { get; set; } = new List<double>();
        public List<int> PageCounts { get; set; } = new List<int>();
        public List<string> Countries { get; set; } = new List<string>();
    }
}
 