using System.Collections.Generic;
using MasterPol.Models;

namespace MasterPol.Data
{
    public static class PartnerRepository
    {
        public static List<Partner> GetAll()
        {
            var list = new List<Partner>();
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT p.id_partner, p.name_partner, p.director, p.email, p.phone,
       p.yuraddress, p.inn, p.rating,
       ISNULL(pt.name, N'') AS type_name
FROM dbo.partners p
LEFT JOIN dbo.partner_name pn ON pn.id = p.id_partner
LEFT JOIN dbo.partners_type pt ON pt.id = p.id_partner
ORDER BY p.name_partner;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Partner
                {
                    IdPartner = r.GetInt32(0),
                    NamePartner = r.IsDBNull(1) ? "" : r.GetString(1),
                    Director = r.IsDBNull(2) ? "" : r.GetString(2),
                    Email = r.IsDBNull(3) ? "" : r.GetString(3),
                    Phone = r.IsDBNull(4) ? "" : r.GetString(4),
                    YurAddress = r.IsDBNull(5) ? "" : r.GetString(5),
                    Inn = r.IsDBNull(6) ? "" : r.GetString(6).Trim(),
                    Rating = r.IsDBNull(7) ? 0 : r.GetInt32(7),
                    TypeName = r.IsDBNull(8) ? "" : r.GetString(8),
                });
            }
            return list;
        }

        public static Partner GetById(int id)
        {
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT p.id_partner, p.name_partner, p.director, p.email, p.phone,
       p.yuraddress, p.inn, p.rating,
       ISNULL(pt.name, N'') AS type_name
FROM dbo.partners p
LEFT JOIN dbo.partners_type pt ON pt.id = p.id_partner
WHERE p.id_partner = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Partner
            {
                IdPartner = r.GetInt32(0),
                NamePartner = r.IsDBNull(1) ? "" : r.GetString(1),
                Director = r.IsDBNull(2) ? "" : r.GetString(2),
                Email = r.IsDBNull(3) ? "" : r.GetString(3),
                Phone = r.IsDBNull(4) ? "" : r.GetString(4),
                YurAddress = r.IsDBNull(5) ? "" : r.GetString(5),
                Inn = r.IsDBNull(6) ? "" : r.GetString(6).Trim(),
                Rating = r.IsDBNull(7) ? 0 : r.GetInt32(7),
                TypeName = r.IsDBNull(8) ? "" : r.GetString(8),
            };
        }

        public static int Insert(Partner p)
        {
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
DECLARE @newId INT = (SELECT ISNULL(MAX(id_partner),0)+1 FROM dbo.partners);
INSERT INTO dbo.partners (id_partner, name_partner, director, email, phone, yuraddress, inn, rating)
VALUES (@newId, @name, @director, @email, @phone, @yuraddress, @inn, @rating);
SELECT @newId;";
            cmd.Parameters.AddWithValue("@name", p.NamePartner ?? "");
            cmd.Parameters.AddWithValue("@director", p.Director ?? "");
            cmd.Parameters.AddWithValue("@email", p.Email ?? "");
            cmd.Parameters.AddWithValue("@phone", p.Phone ?? "");
            cmd.Parameters.AddWithValue("@yuraddress", p.YurAddress ?? "");
            cmd.Parameters.AddWithValue("@inn", (p.Inn ?? "").PadRight(10).Substring(0, 10));
            cmd.Parameters.AddWithValue("@rating", p.Rating);
            var newId = (int)cmd.ExecuteScalar();
            p.IdPartner = newId;
            return newId;
        }

        public static void Update(Partner p)
        {
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE dbo.partners
SET name_partner = @name,
    director = @director,
    email = @email,
    phone = @phone,
    yuraddress = @yuraddress,
    inn = @inn,
    rating = @rating
WHERE id_partner = @id;";
            cmd.Parameters.AddWithValue("@id", p.IdPartner);
            cmd.Parameters.AddWithValue("@name", p.NamePartner ?? "");
            cmd.Parameters.AddWithValue("@director", p.Director ?? "");
            cmd.Parameters.AddWithValue("@email", p.Email ?? "");
            cmd.Parameters.AddWithValue("@phone", p.Phone ?? "");
            cmd.Parameters.AddWithValue("@yuraddress", p.YurAddress ?? "");
            cmd.Parameters.AddWithValue("@inn", (p.Inn ?? "").PadRight(10).Substring(0, 10));
            cmd.Parameters.AddWithValue("@rating", p.Rating);
            cmd.ExecuteNonQuery();
        }

        public static void Delete(int id)
        {
            using var conn = Database.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
DELETE FROM dbo.partner_products WHERE partner_id = @id;
DELETE FROM dbo.partners WHERE id_partner = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
