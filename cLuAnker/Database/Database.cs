using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cLuAnker.Database
{
    public class BotDB
    {
        private readonly string _connString = "Data Source=bot.db";
        public BotDB()
        {
            using var conn = new SqliteConnection(_connString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS warnings (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                guild_id INTEGER NOT NULL,
                user_id INTEGER NOT NULL,
                reason TEXT NOT NULL
            );";
            cmd.ExecuteNonQuery();
        }
        public async Task AddWarningAsync(ulong guildId, ulong userId, string reason)
        {
            await using var conn = new SqliteConnection(_connString);
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO warnings (guild_id, user_id, reason) VALUES ($g, $u, $r);";
            cmd.Parameters.AddWithValue("$g", (long)guildId);
            cmd.Parameters.AddWithValue("$u", (long)userId);
            cmd.Parameters.AddWithValue("$r", reason);

            await cmd.ExecuteNonQueryAsync();
        }
        public async Task<List<string>> GetWarningsAsync(ulong guildId, ulong userId)
        {
            var list = new List<string>();

            await using var conn = new SqliteConnection(_connString);
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT reason FROM warnings WHERE guild_id = $g AND user_id = $u;";
            cmd.Parameters.AddWithValue("$g", (long)guildId);
            cmd.Parameters.AddWithValue("$u", (long)userId);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(reader.GetString(0));
            }

            return list;
        }
        public async Task<int> ClearWarningsAsync(ulong guildId, ulong userId)
        {
            await using var conn = new SqliteConnection(_connString);
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM warnings WHERE guild_id = $g AND user_id = $u;";
            cmd.Parameters.AddWithValue("$g", (long)guildId);
            cmd.Parameters.AddWithValue("$u", (long)userId);

            return await cmd.ExecuteNonQueryAsync();
        }
    }
}
