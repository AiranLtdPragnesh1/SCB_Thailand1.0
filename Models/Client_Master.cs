using System.ComponentModel.DataAnnotations;

namespace ICS_Thailand.Models
{
    public class Client_Master
    {
        [Key] 
        public int ClientID { get; set; }
        public string? CustomerID { get; set; }
        public string? CustomerName { get; set; }
        public string? CreditAccount { get; set; }
        public string? Product { get; set; }
        public string? ProductUCC { get; set; }
        public string? CurrencyCode { get; set; }
        public bool? Drawer { get; set; }
        public bool? CustomerRefFlag { get; set; }
        public bool? Remark_Flag { get; set; }
    }
}
