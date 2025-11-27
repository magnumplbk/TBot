using System;
using System.Threading;
using System.Threading.Tasks;
using Npgsql;

namespace Tbot.Common.Settings {
        public class PostgresSettingsStorage : ISettingsStorage {
                private readonly string _connectionString;
                private readonly string _tableName;
                private readonly SemaphoreSlim _initSemaphore = new(1, 1);
                private bool _initialized;

                public PostgresSettingsStorage(string connectionString, string tableName) {
                        _connectionString = connectionString;
                        _tableName = tableName;
                }

                public async Task<string> ReadAsync(string location) {
                        await EnsureInitializedAsync();

                        await using var connection = new NpgsqlConnection(_connectionString);
                        await connection.OpenAsync();
                        await using var command = connection.CreateCommand();
                        command.CommandText = $"SELECT content FROM \"{_tableName}\" WHERE id = @id LIMIT 1";
                        command.Parameters.AddWithValue("id", location);

                        var result = await command.ExecuteScalarAsync();
                        if (result is null) {
                                throw new Exception($"Settings key \"{location}\" not found in table \"{_tableName}\".");
                        }

                        return result.ToString() ?? string.Empty;
                }

                public async Task WriteAsync(string location, string content) {
                        await EnsureInitializedAsync();

                        await using var connection = new NpgsqlConnection(_connectionString);
                        await connection.OpenAsync();
                        await using var command = connection.CreateCommand();
                        command.CommandText = $"INSERT INTO \"{_tableName}\" (id, content) VALUES (@id, @content) ON CONFLICT (id) DO UPDATE SET content = EXCLUDED.content, updated_at = NOW()";
                        command.Parameters.AddWithValue("id", location);
                        command.Parameters.AddWithValue("content", content);

                        await command.ExecuteNonQueryAsync();
                }

                private async Task EnsureInitializedAsync() {
                        if (_initialized)
                                return;

                        await _initSemaphore.WaitAsync();
                        try {
                                if (_initialized)
                                        return;

                                await using var connection = new NpgsqlConnection(_connectionString);
                                await connection.OpenAsync();
                                await using var command = connection.CreateCommand();
                                command.CommandText =
                                        $"CREATE TABLE IF NOT EXISTS \"{_tableName}\" (id TEXT PRIMARY KEY, content TEXT NOT NULL, updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW())";
                                await command.ExecuteNonQueryAsync();

                                _initialized = true;
                        } finally {
                                _initSemaphore.Release();
                        }
                }
        }
}
