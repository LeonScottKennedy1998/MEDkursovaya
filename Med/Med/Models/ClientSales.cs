namespace Med.Models
{
    public class ClientSales
    {
        public int ClientID { get; set; }
        public string? ClientName { get; set; }
        public decimal TotalSales { get; set; }
        public int Orders { get; set; }
    }
}
