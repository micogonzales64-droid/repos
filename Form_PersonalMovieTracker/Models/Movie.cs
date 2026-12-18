namespace Form_PersonalMovieTracker.Models
{
    public class Movie
    {
        public int MovieID { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string PosterFile { get; set; } = "";
        public decimal Price { get; set; }
    }
}