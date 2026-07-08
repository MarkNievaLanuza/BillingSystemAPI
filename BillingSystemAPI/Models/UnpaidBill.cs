namespace BillingSystemAPI.Models
{
    public class UnpaidBill
    {
        public int BillingID { get; set; }
        public string BillingMonth { get; set; } = string.Empty;
        public int Consumption { get; set; }
        public decimal RatePerCubic { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string BillingDate { get; set; } = string.Empty;
    }
}