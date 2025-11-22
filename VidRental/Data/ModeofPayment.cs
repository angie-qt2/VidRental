namespace VidRental.Data
{
    public class ModeofPayment
    {
        public int Id { get; set; }
        public double TotalRental_Fee { get; set; }
        public double Down_Payment { get; set; }
        public double Balance { get; set; }
        public string Payment_Method { get; set; }
        public DateTime Payment_Date { get; set; }

    }
}
