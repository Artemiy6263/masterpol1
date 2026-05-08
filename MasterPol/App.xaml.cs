using System.Configuration;
using System.Windows;

namespace MasterPol
{
    public partial class App : Application
    {
        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["Komis"];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                {
                    return "Server=.;Database=komis;Trusted_Connection=True;TrustServerCertificate=True;";
                }
                return cs.ConnectionString;
            }
        }
    }
}
