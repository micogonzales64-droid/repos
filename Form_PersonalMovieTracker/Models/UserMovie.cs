
using System;

namespace Form_PersonalMovieTracker.Models
{
    public class UserMovie
    {
        public int UserMovieID { get; set; }

        public int AccountID { get; set; }

        public int? MovieID { get; set; }

        public string? CustomTitle { get; set; }

        public string? CustomPoster { get; set; }

        public string? Description { get; set; }

        public bool IsWatched { get; set; }

        public bool IsWatchLater { get; set; }

        public bool IsFavorite { get; set; }

        public bool IsPurchased { get; set; }

        public DateTime DateAdded { get; set; }

        public DateTime? DateWatched { get; set; }
    }
}
