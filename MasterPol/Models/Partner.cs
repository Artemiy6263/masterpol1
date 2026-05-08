namespace MasterPol.Models
{
    public class Partner
    {
        public int IdPartner { get; set; }
        public string NamePartner { get; set; }
        public string Director { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string YurAddress { get; set; }
        public string Inn { get; set; }
        public int Rating { get; set; }
        public string TypeName { get; set; }

        public override string ToString() => NamePartner ?? string.Empty;
    }
}
