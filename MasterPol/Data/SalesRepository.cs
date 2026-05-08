using System.Collections.Generic;
using MasterPol.Models;

namespace MasterPol.Data
{
    public static class SalesRepository
    {
        public static List<PartnerSale> GetAll()
        {
            var list = new List<PartnerSale>();
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT pp.id, pp.product_id, pr.product_name, pp.partner_id, p.name_partner,
       pp.kol_vo, pp.date_prodazh, pr.min_price_partner
FROM dbo.partner_products pp
LEFT JOIN dbo.products pr ON pr.id = pp.product_id
LEFT JOIN dbo.partners p ON p.id_partner = pp.partner_id
ORDER BY pp.date_prodazh DESC;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PartnerSale
                {
                    Id = r.GetInt32(0),
                    ProductId = r.GetInt32(1),
                    ProductName = r.IsDBNull(2) ? "" : r.GetString(2),
                    PartnerId = r.GetInt32(3),
                    PartnerName = r.IsDBNull(4) ? "" : r.GetString(4),
                    Quantity = r.GetInt32(5),
                    Date = r.GetDateTime(6),
                    MinPricePartner = r.IsDBNull(7) ? 0m : r.GetDecimal(7),
                });
            }
            return list;
        }

        public static List<PartnerSale> GetByPartner(int partnerId)
        {
            var list = new List<PartnerSale>();
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT pp.id, pp.product_id, pr.product_name, pp.partner_id, p.name_partner,
       pp.kol_vo, pp.date_prodazh, pr.min_price_partner
FROM dbo.partner_products pp
LEFT JOIN dbo.products pr ON pr.id = pp.product_id
LEFT JOIN dbo.partners p ON p.id_partner = pp.partner_id
WHERE pp.partner_id = @id
ORDER BY pp.date_prodazh DESC;";
            cmd.Parameters.AddWithValue("@id", partnerId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PartnerSale
                {
                    Id = r.GetInt32(0),
                    ProductId = r.GetInt32(1),
                    ProductName = r.IsDBNull(2) ? "" : r.GetString(2),
                    PartnerId = r.GetInt32(3),
                    PartnerName = r.IsDBNull(4) ? "" : r.GetString(4),
                    Quantity = r.GetInt32(5),
                    Date = r.GetDateTime(6),
                    MinPricePartner = r.IsDBNull(7) ? 0m : r.GetDecimal(7),
                });
            }
            return list;
        }

        public static int GetTotalQuantityByPartner(int partnerId)
        {
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT ISNULL(SUM(kol_vo), 0) FROM dbo.partner_products WHERE partner_id = @id;";
            cmd.Parameters.AddWithValue("@id", partnerId);
            var v = cmd.ExecuteScalar();
            return v == null ? 0 : System.Convert.ToInt32(v);
        }

        /// <summary>
        /// Стандартная формула расчета скидки по объёму продаж:
        /// до 10 000 шт. — 0%, 10 000–50 000 — 5%, 50 000–300 000 — 10%, 300 000+ — 15%.
        /// </summary>
        public static decimal CalculateDiscount(int totalQuantity)
        {
            if (totalQuantity < 10000) return 0m;
            if (totalQuantity < 50000) return 0.05m;
            if (totalQuantity < 300000) return 0.10m;
            return 0.15m;
        }
    }
}
