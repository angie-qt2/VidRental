namespace VidRental.Data
{
    public class Booking
    {
        public int Id { get; set; }
        public string Customer_Name { get; set; }
        public string Movie { get; set; }
        public DateTime Booking_Date { get; set; }
        public DateTime Due_Date { get; set; }
        public DateTime Return_Date { get; set; }
        public int Status { get; set; }
        public int TotalVid_Rented { get; set; }
        public int TotalVid_Returned { get; set; }
        public double Balance { get; set; }

    }
}
