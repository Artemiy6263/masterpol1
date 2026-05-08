using System.Collections.Generic;
using MasterPol.Models;

namespace MasterPol.Data
{
    public static class ProductRepository
    {
        public static List<Product> GetAll()
        {
            var list = new List<Product>();
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT pr.id, pr.type_id, pr.product_name, pr.articul, pr.min_price_partner,
       ISNULL(mt.type_products, N'') AS type_name
FROM dbo.products pr
LEFT JOIN dbo.material_type_id mt ON mt.id = pr.type_id
ORDER BY pr.product_name;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Product
                {
                    Id = r.GetInt32(0),
                    TypeId = r.GetInt32(1),
                    ProductName = r.IsDBNull(2) ? "" : r.GetString(2),
                    Articul = r.GetInt32(3),
                    MinPricePartner = r.GetDecimal(4),
                    TypeName = r.IsDBNull(5) ? "" : r.GetString(5),
                });
            }
            return list;
        }
    }
}
