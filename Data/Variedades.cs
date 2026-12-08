using Dapper;
using Microsoft.Data.Sqlite;
using ExamenAppsMoviles_HernandezAngelo.Models;

namespace ExamenAppsMoviles_HernandezAngelo.Data
{
    public class Variedades
    {
        private readonly SqliteConnection sqliteConnection;

        public Variedades(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            sqliteConnection = new SqliteConnection(cadenaConexion);
            sqliteConnection.Open();
            sqliteConnection.Execute("PRAGMA foreign_keys = ON;");

            string sql = @"CREATE TABLE IF NOT EXISTS Variedades (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Color TEXT NOT NULL,
                            LongitudMinCm REAL NOT NULL,
                            LongitudMaxCm REAL NOT NULL
                        );";
            sqliteConnection.Execute(sql);

            SeedInicial();
        }

        private void SeedInicial()
        {
            int cantidad = sqliteConnection.ExecuteScalar<int>("SELECT COUNT(*) FROM Variedades;");
            if (cantidad > 0)
            {
                return;
            }

            Insertar(new Variedad
            {
                Nombre = "Rosa Roja",
                Color = "Rojo",
                LongitudMinCm = 40,
                LongitudMaxCm = 90
            });
        }

        public Variedad Insertar(Variedad variedad)
        {
            string sql = @"INSERT INTO Variedades (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                           VALUES (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);
                           SELECT last_insert_rowid();";

            variedad.Id = sqliteConnection.ExecuteScalar<int>(sql, variedad);
            return variedad;
        }

        public List<Variedad> Leer()
        {
            string sql = "SELECT * FROM Variedades ORDER BY Nombre;";
            return sqliteConnection.Query<Variedad>(sql).AsList();
        }

        public Variedad? LeerPorId(int id)
        {
            string sql = "SELECT * FROM Variedades WHERE Id = @Id;";
            return sqliteConnection.QueryFirstOrDefault<Variedad>(sql, new { Id = id });
        }

        public bool Actualizar(Variedad variedad)
        {
            string sql = @"UPDATE Variedades
                           SET Nombre = @Nombre,
                               Color = @Color,
                               LongitudMinCm = @LongitudMinCm,
                               LongitudMaxCm = @LongitudMaxCm
                           WHERE Id = @Id;";

            return sqliteConnection.Execute(sql, variedad) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Variedades WHERE Id = @Id;";
            return sqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
