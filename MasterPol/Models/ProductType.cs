namespace MasterPol.Models
{
    public class ProductType
    {
        public int Id { get; set; }
        public string TypeProducts { get; set; }
        public decimal KoefType { get; set; }

        public override string ToString() => TypeProducts ?? string.Empty;
    }
}
