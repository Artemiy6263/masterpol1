namespace MasterPol.Models
{
    public class Product
    {
        public int Id { get; set; }
        public int TypeId { get; set; }
        public string ProductName { get; set; }
        public int Articul { get; set; }
        public decimal MinPricePartner { get; set; }
        public string TypeName { get; set; }

        public override string ToString() => ProductName ?? string.Empty;
    }
}
