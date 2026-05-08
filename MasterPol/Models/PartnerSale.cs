using System;

namespace MasterPol.Models
{
    public class PartnerSale
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int PartnerId { get; set; }
        public string PartnerName { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public decimal MinPricePartner { get; set; }
        public decimal Amount => Quantity * MinPricePartner;
    }
}
