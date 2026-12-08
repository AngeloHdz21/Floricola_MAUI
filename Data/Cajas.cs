using Dapper;
using Microsoft.Data.Sqlite;
using ExamenAppsMoviles_HernandezAngelo.Models;

namespace ExamenAppsMoviles_HernandezAngelo.Data
{
    public class Cajas
    {
        private readonly SqliteConnection sqliteConnection;

        public Cajas(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            sqliteConnection = new SqliteConnection(cadenaConexion);
            sqliteConnection.Open();
            sqliteConnection.Execute("PRAGMA foreign_keys = ON;");

            string sql = @"CREATE TABLE IF NOT EXISTS Cajas (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Cliente TEXT NOT NULL,
                            TipoCaja TEXT NOT NULL,
                            CodigoEtiqueta TEXT NOT NULL,
                            Estado TEXT NOT NULL,
                            FechaCierre TEXT NOT NULL,
                            MotivoReapertura TEXT NOT NULL
                        );";
            sqliteConnection.Execute(sql);
        }

        public Caja Insertar(Caja caja)
        {
            string sql = @"INSERT INTO Cajas (Cliente, TipoCaja, CodigoEtiqueta, Estado, FechaCierre, MotivoReapertura)
                           VALUES (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado, @FechaCierre, @MotivoReapertura);
                           SELECT last_insert_rowid();";

            caja.Id = sqliteConnection.ExecuteScalar<int>(sql, caja);
            return caja;
        }

        public List<Caja> Leer()
        {
            string sql = "SELECT * FROM Cajas ORDER BY Id DESC;";
            return sqliteConnection.Query<Caja>(sql).AsList();
        }

        public Caja? LeerPorId(int id)
        {
            string sql = "SELECT * FROM Cajas WHERE Id = @Id;";
            return sqliteConnection.QueryFirstOrDefault<Caja>(sql, new { Id = id });
        }

        public List<Caja> Buscar(string texto)
        {
            string sql = @"SELECT * FROM Cajas
                           WHERE Cliente LIKE @Texto OR CodigoEtiqueta LIKE @Texto
                           ORDER BY Id DESC;";
            return sqliteConnection.Query<Caja>(sql, new { Texto = $"%{texto}%" }).AsList();
        }

        public bool Actualizar(Caja caja)
        {
            string sql = @"UPDATE Cajas
                           SET Cliente = @Cliente,
                               TipoCaja = @TipoCaja,
                               CodigoEtiqueta = @CodigoEtiqueta,
                               Estado = @Estado,
                               FechaCierre = @FechaCierre,
                               MotivoReapertura = @MotivoReapertura
                           WHERE Id = @Id;";

            return sqliteConnection.Execute(sql, caja) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Cajas WHERE Id = @Id;";
            return sqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
