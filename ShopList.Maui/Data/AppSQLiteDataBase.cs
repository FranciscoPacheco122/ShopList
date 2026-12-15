using Microsoft.Data.Sqlite;
using ShopList.Maui.Data.Configuration;
using ShopList.Maui.Models;

namespace ShopList.Maui.Data
{
    public static class AppSQLiteDataBase
    {   

        public static async Task InitializeDatabaseAnsyc()
        {
            using var connection =
                new SqliteConnection($"Data Source={Constants.DataBasePath}");
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText
                = @"CREATE TABLE IF NOT EXISTS ShopListItems(
                    Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    Nombre NVARCHAR(64) NOT NULL,
                    Cantidad INTEGER NOT NULL DEFAULT 1,
                    Comprado INTEGER NOT NULL DEFAULT 0)";

            await command.ExecuteNonQueryAsync();
        }
        public static async Task<IEnumerable<ShopListitem>> GetAllAsync()
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DataBasePath}");
            await connection.OpenAsync();

            using var query = connection.CreateCommand();
            query.CommandText = @"SELECT * FROM ShopListItems";

            var reader = await query.ExecuteReaderAsync();


            var Items = new List<ShopListitem>();

            while (await reader.ReadAsync())
            {
                var item = new ShopListitem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true,
                };

                Items.Add(item);
            }

            return Items;
        }
        public static async Task AddAsync(ShopListitem item)
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DataBasePath}");
            await connection.OpenAsync();

            using var query = connection.CreateCommand();
            query.CommandText = @"
           INSERT INTO ShopListItems (Nombre, Cantidad, Comprado)
           VALUES ($nombre, $cantidad, $comprado);";

            query.Parameters.AddWithValue("$nombre", (object?)item.Nombre ?? DBNull.Value);
            query.Parameters.AddWithValue("$cantidad", item.Cantidad);
            query.Parameters.AddWithValue("$comprado", item.Comprado ? 1 : 0);

            await query.ExecuteNonQueryAsync();
        }
    }
}