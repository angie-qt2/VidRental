namespace VidRental.Data
{
    public class Movie
    {
        public int Id { get; set; }
        public string Movie_Title { get; set; }
        public string Genre { get; set; }
        public double Cost { get; set; }
        public int Copies { get; set; }
        public int ReleaseYear { get; set; }
        public string Availability_Status { get; set; }

    }
}
