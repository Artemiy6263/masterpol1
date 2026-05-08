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
       p.yuraddress, p.inn, p.rating
FROM dbo.partners p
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
                    TypeName = "",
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
       p.yuraddress, p.inn, p.rating
FROM dbo.partners p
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
                TypeName = "",
            };
        }

        // INSERT с учётом FK на partner_name (нормализованная схема komis):
        //   partners.id_partner -> partner_name.id (FK_partners_partner_name)
        // Сначала вставляем в partner_name, затем в partners. Имя обязано быть
        // уникальным в partner_name, поэтому если уже есть строка с таким именем,
        // переиспользуем её id.
        public static int Insert(Partner p)
        {
            using var conn = Database.CreateConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                int newId;

                using (var lookupCmd = conn.CreateCommand())
                {
                    lookupCmd.Transaction = tx;
                    lookupCmd.CommandText = @"SELECT id FROM dbo.partner_name WHERE name = @name;";
                    lookupCmd.Parameters.AddWithValue("@name", p.NamePartner ?? "");
                    var existing = lookupCmd.ExecuteScalar();
                    if (existing != null && existing != System.DBNull.Value)
                    {
                        newId = System.Convert.ToInt32(existing);
                    }
                    else
                    {
                        using var idCmd = conn.CreateCommand();
                        idCmd.Transaction = tx;
                        idCmd.CommandText = @"
SELECT ISNULL(MAX(t),0)+1 FROM (
    SELECT id_partner AS t FROM dbo.partners
    UNION ALL
    SELECT id AS t FROM dbo.partner_name
) x;";
                        newId = (int)idCmd.ExecuteScalar();

                        using var insName = conn.CreateCommand();
                        insName.Transaction = tx;
                        insName.CommandText = @"INSERT INTO dbo.partner_name (id, name) VALUES (@id, @name);";
                        insName.Parameters.AddWithValue("@id", newId);
                        insName.Parameters.AddWithValue("@name", p.NamePartner ?? "");
                        insName.ExecuteNonQuery();
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
INSERT INTO dbo.partners (id_partner, name_partner, director, email, phone, yuraddress, inn, rating)
VALUES (@id, @name, @director, @email, @phone, @yuraddress, @inn, @rating);";
                    cmd.Parameters.AddWithValue("@id", newId);
                    cmd.Parameters.AddWithValue("@name", p.NamePartner ?? "");
                    cmd.Parameters.AddWithValue("@director", p.Director ?? "");
                    cmd.Parameters.AddWithValue("@email", p.Email ?? "");
                    cmd.Parameters.AddWithValue("@phone", p.Phone ?? "");
                    cmd.Parameters.AddWithValue("@yuraddress", p.YurAddress ?? "");
                    cmd.Parameters.AddWithValue("@inn", (p.Inn ?? "").PadRight(10).Substring(0, 10));
                    cmd.Parameters.AddWithValue("@rating", p.Rating);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                p.IdPartner = newId;
                return newId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static void Update(Partner p)
        {
            using var conn = Database.CreateConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                // Синхронизируем имя в partner_name (FK_partners_partner_name)
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
IF EXISTS (SELECT 1 FROM dbo.partner_name WHERE id = @id)
    UPDATE dbo.partner_name SET name = @name WHERE id = @id;
ELSE
    INSERT INTO dbo.partner_name (id, name) VALUES (@id, @name);";
                    cmd.Parameters.AddWithValue("@id", p.IdPartner);
                    cmd.Parameters.AddWithValue("@name", p.NamePartner ?? "");
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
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

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static void Delete(int id)
        {
            using var conn = Database.CreateConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"DELETE FROM dbo.partner_products WHERE partner_id = @id;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"DELETE FROM dbo.partners WHERE id_partner = @id;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                // Удаляем имя из partner_name только если оно больше нигде не используется
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
DELETE FROM dbo.partner_name
WHERE id = @id
  AND NOT EXISTS (SELECT 1 FROM dbo.partners WHERE id_partner = @id);";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
