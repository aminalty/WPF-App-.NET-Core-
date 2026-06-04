using System;
using Microsoft.Data.Sqlite;

namespace WpfDrawingApp
{
    public class DatabaseHelper
    {
        private readonly string _connectionString = "Data Source=drawing.db";

        public DatabaseHelper()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS LineSegments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Length REAL NOT NULL,
                    CreatedAt TEXT NOT NULL
                )";
            command.ExecuteNonQuery();
        }

        public void SaveLineSegment(double length)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO LineSegments (Length, CreatedAt) VALUES ($length, $time)";
            command.Parameters.AddWithValue("$length", length);
            command.Parameters.AddWithValue("$time", DateTime.Now.ToString("o")); // ISO 8601
            command.ExecuteNonQuery();
        }

        public double GetTotalLengthFromDb()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            // Получаем общую длину средствами SQL, как требуется в задании
            command.CommandText = "SELECT SUM(Length) FROM LineSegments";
            var result = command.ExecuteScalar();

            return result != DBNull.Value ? Convert.ToDouble(result) : 0.0;
        }

        public void ClearDatabase() // Опционально, если очистка холста должна чистить и БД
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM LineSegments";
            command.ExecuteNonQuery();
        }
    }
}