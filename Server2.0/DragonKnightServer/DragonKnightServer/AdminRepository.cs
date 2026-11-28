using MySqlConnector;

namespace DragonKnightServer.Database;

public enum AdminOperationStatus
{
    Success,
    CharacterNotFound,
    InventoryFull,
    Failed
}

public readonly record struct AdminOperationResult(AdminOperationStatus Status, string Message)
{
    public bool Succeeded => Status == AdminOperationStatus.Success;
}

public static class AdminRepository
{
    public static AdminOperationResult SetLevel(string characterName, int level)
    {
        if (string.IsNullOrWhiteSpace(characterName) || level is < 1 or > CharacterProgression.MaxLevel)
            return new(AdminOperationStatus.Failed, "Укажите имя и уровень от 1 до 90.");

        try
        {
            using var db = Database.Open();
            EnsureSchema(db);
            using var transaction = db.BeginTransaction();
            using var cmd = db.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = "SELECT class_id FROM characters WHERE BINARY name = BINARY @name LIMIT 1 FOR UPDATE";
            cmd.Parameters.AddWithValue("@name", characterName.Trim());
            if (cmd.ExecuteScalar() is not object templateValue)
                return new(AdminOperationStatus.CharacterNotFound, "Персонаж с таким именем не найден.");

            int template = Convert.ToInt32(templateValue);
            var stats = CharacterProgression.For(template, level);
            cmd.Parameters.Clear();
            cmd.CommandText = """
                UPDATE characters
                SET level = @level, exp = @exp,
                    hp = GREATEST(COALESCE(hp, 100), @hp),
                    mp = GREATEST(COALESCE(mp, 100), @mp)
                WHERE BINARY name = BINARY @name
                LIMIT 1
                """;
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@exp", CharacterProgression.ExperienceForLevel(level));
            cmd.Parameters.AddWithValue("@hp", stats.HitPoints);
            cmd.Parameters.AddWithValue("@mp", stats.Mana);
            cmd.Parameters.AddWithValue("@name", characterName.Trim());
            if (cmd.ExecuteNonQuery() != 1)
                return new(AdminOperationStatus.CharacterNotFound, "Персонаж с таким именем не найден.");

            transaction.Commit();
            return new(AdminOperationStatus.Success, $"Уровень персонажа изменён на {level}.");
        }
        catch (MySqlException ex)
        {
            return new(AdminOperationStatus.Failed, $"Ошибка базы данных: {ex.Message}");
        }
    }

    public static AdminOperationResult SetSpeed(string characterName, int speed)
    {
        if (string.IsNullOrWhiteSpace(characterName) || speed is < 100 or > 10_000)
            return new(AdminOperationStatus.Failed, "Укажите имя и скорость от 100 до 10000.");

        try
        {
            using var db = Database.Open();
            EnsureSchema(db);
            using var cmd = db.CreateCommand();
            cmd.CommandText = "UPDATE characters SET movement_speed = @speed WHERE BINARY name = BINARY @name LIMIT 1";
            cmd.Parameters.AddWithValue("@speed", speed);
            cmd.Parameters.AddWithValue("@name", characterName.Trim());
            return cmd.ExecuteNonQuery() == 1
                ? new(AdminOperationStatus.Success, $"Скорость персонажа изменена на {speed}.")
                : new(AdminOperationStatus.CharacterNotFound, "Персонаж с таким именем не найден.");
        }
        catch (MySqlException ex)
        {
            return new(AdminOperationStatus.Failed, $"Ошибка базы данных: {ex.Message}");
        }
    }

    public static AdminOperationResult GrantAdultDragon(string characterName, ushort itemId)
    {
        if (string.IsNullOrWhiteSpace(characterName) || !CharacterRepository.DragonContractItems.Contains(itemId))
            return new(AdminOperationStatus.Failed, "Выберите камень дракона и укажите имя персонажа.");

        try
        {
            using var db = Database.Open();
            EnsureSchema(db);
            using var tx = db.BeginTransaction();
            using var cmd = db.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "SELECT id FROM characters WHERE BINARY name = BINARY @name LIMIT 1 FOR UPDATE";
            cmd.Parameters.AddWithValue("@name", characterName.Trim());
            if (cmd.ExecuteScalar() is not object idValue)
                return new(AdminOperationStatus.CharacterNotFound, "Персонаж с таким именем не найден.");

            int characterId = Convert.ToInt32(idValue);
            cmd.Parameters.Clear();
            cmd.CommandText = """
                SELECT slot, backpack_slot, equipment_slot
                FROM character_items WHERE character_id = @id
                """;
            cmd.Parameters.AddWithValue("@id", characterId);
            var occupied = new HashSet<int>();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (!reader.IsDBNull(1))
                        occupied.Add(reader.GetUInt16(1));
                    else if (reader.IsDBNull(2))
                        occupied.Add(reader.GetUInt16(0));
                }
            }

            int backpackSlot = Enumerable.Range(0, 180).FirstOrDefault(slot => !occupied.Contains(slot), -1);
            if (backpackSlot < 0)
                return new(AdminOperationStatus.InventoryFull, "В рюкзаке нет свободного места.");

            cmd.Parameters.Clear();
            cmd.CommandText = """
                SELECT COALESCE(MAX(slot), 1) + 1
                FROM character_items WHERE character_id = @id
                """;
            cmd.Parameters.AddWithValue("@id", characterId);
            ushort slot = checked((ushort)Math.Max(2, Convert.ToInt32(cmd.ExecuteScalar())));
            cmd.Parameters.Clear();
            cmd.CommandText = """
                INSERT INTO character_items
                    (character_id, slot, item_id, backpack_slot, quantity, dragon_growth, dragon_satiety, dragon_satiety_updated)
                VALUES (@id, @slot, @item, @backpack, 1, 0, 100, UTC_TIMESTAMP())
                """;
            cmd.Parameters.AddWithValue("@id", characterId);
            cmd.Parameters.AddWithValue("@slot", slot);
            cmd.Parameters.AddWithValue("@item", itemId);
            cmd.Parameters.AddWithValue("@backpack", backpackSlot);
            cmd.ExecuteNonQuery();
            tx.Commit();
            return new(AdminOperationStatus.Success, "Камень дракона выдан персонажу.");
        }
        catch (MySqlException ex)
        {
            return new(AdminOperationStatus.Failed, $"Ошибка базы данных: {ex.Message}");
        }
    }

    private static void EnsureSchema(MySqlConnection db)
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS character_items
            (
                character_id INT NOT NULL,
                slot SMALLINT UNSIGNED NOT NULL,
                item_id SMALLINT UNSIGNED NOT NULL,
                dragon_slot TINYINT UNSIGNED NULL,
                dragon_growth TINYINT UNSIGNED NOT NULL DEFAULT 0,
                dragon_satiety TINYINT UNSIGNED NOT NULL DEFAULT 100,
                dragon_satiety_updated TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
                backpack_slot SMALLINT UNSIGNED NULL,
                equipment_slot TINYINT UNSIGNED NULL,
                quantity SMALLINT UNSIGNED NOT NULL DEFAULT 1,
                PRIMARY KEY (character_id, slot)
            )
            """;
        cmd.ExecuteNonQuery();
        EnsureColumn(db, "characters", "movement_speed", "INT NOT NULL DEFAULT 700");
        EnsureColumn(db, "character_items", "dragon_growth", "TINYINT UNSIGNED NOT NULL DEFAULT 0");
        EnsureColumn(db, "character_items", "dragon_satiety", "TINYINT UNSIGNED NOT NULL DEFAULT 100");
        EnsureColumn(db, "character_items", "dragon_satiety_updated", "TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP");
        EnsureColumn(db, "character_items", "backpack_slot", "SMALLINT UNSIGNED NULL");
        EnsureColumn(db, "character_items", "quantity", "SMALLINT UNSIGNED NOT NULL DEFAULT 1");
    }

    private static void EnsureColumn(MySqlConnection db, string table, string column, string definition)
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            SELECT COUNT(*) FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @table AND COLUMN_NAME = @column
            """;
        cmd.Parameters.AddWithValue("@table", table);
        cmd.Parameters.AddWithValue("@column", column);
        if (Convert.ToInt32(cmd.ExecuteScalar()) != 0)
            return;

        cmd.Parameters.Clear();
        cmd.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {definition}";
        try { cmd.ExecuteNonQuery(); }
        catch (MySqlException ex) when (ex.Number == 1060) { }
    }
}
