using Dapper;
using Microsoft.Data.Sqlite;
using ExamenAppsMoviles_HernandezAngelo.Models;

namespace ExamenAppsMoviles_HernandezAngelo.Data
{
    public class Bonches
    {
        private readonly SqliteConnection sqliteConnection;

        public Bonches(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            sqliteConnection = new SqliteConnection(cadenaConexion);
            sqliteConnection.Open();
            sqliteConnection.Execute("PRAGMA foreign_keys = ON;");

            string sql = @"CREATE TABLE IF NOT EXISTS Bonches (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            CajaId INTEGER NOT NULL,
                            VariedadId INTEGER NOT NULL,
                            Bloque TEXT NOT NULL,
                            Cosechador TEXT NOT NULL,
                            Tallos INTEGER NOT NULL,
                            LongitudCm REAL NOT NULL,
                            Rechazado INTEGER NOT NULL,
                            CausaRechazo TEXT NOT NULL,
                            FOREIGN KEY (CajaId) REFERENCES Cajas(Id) ON DELETE CASCADE,
                            FOREIGN KEY (VariedadId) REFERENCES Variedades(Id)
                        );";
            sqliteConnection.Execute(sql);
        }

        public Bonche Insertar(Bonche bonche)
        {
            string sql = @"INSERT INTO Bonches (CajaId, VariedadId, Bloque, Cosechador, Tallos, LongitudCm, Rechazado, CausaRechazo)
                           VALUES (@CajaId, @VariedadId, @Bloque, @Cosechador, @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                           SELECT last_insert_rowid();";

            bonche.Id = sqliteConnection.ExecuteScalar<int>(sql, bonche);
            return bonche;
        }

        public Bonche? LeerPorId(int id)
        {
            string sql = "SELECT * FROM Bonches WHERE Id = @Id;";
            return sqliteConnection.QueryFirstOrDefault<Bonche>(sql, new { Id = id });
        }

        public List<BoncheDetalle> LeerPorCaja(int cajaId)
        {
            string sql = @"SELECT b.Id, b.CajaId, b.VariedadId, b.Bloque, b.Cosechador,
                                  b.Tallos, b.LongitudCm, b.Rechazado, b.CausaRechazo,
                                  v.Nombre AS VariedadNombre, v.Color AS VariedadColor,
                                  c.CodigoEtiqueta, c.Cliente
                           FROM Bonches b
                           INNER JOIN Variedades v ON b.VariedadId = v.Id
                           INNER JOIN Cajas c ON b.CajaId = c.Id
                           WHERE b.CajaId = @CajaId
                           ORDER BY b.Id DESC;";
            return sqliteConnection.Query<BoncheDetalle>(sql, new { CajaId = cajaId }).AsList();
        }

        public List<BoncheDetalle> LeerRechazados()
        {
            string sql = @"SELECT b.Id, b.CajaId, b.VariedadId, b.Bloque, b.Cosechador,
                                  b.Tallos, b.LongitudCm, b.Rechazado, b.CausaRechazo,
                                  v.Nombre AS VariedadNombre, v.Color AS VariedadColor,
                                  c.CodigoEtiqueta, c.Cliente
                           FROM Bonches b
                           INNER JOIN Variedades v ON b.VariedadId = v.Id
                           INNER JOIN Cajas c ON b.CajaId = c.Id
                           WHERE b.Rechazado = 1
                           ORDER BY b.Id DESC;";
            return sqliteConnection.Query<BoncheDetalle>(sql).AsList();
        }

        public int ContarActivosPorCaja(int cajaId, int? excluirBoncheId = null)
        {
            if (excluirBoncheId.HasValue)
            {
                string sqlExcluir = @"SELECT COUNT(*) FROM Bonches
                                      WHERE CajaId = @CajaId AND Rechazado = 0 AND Id <> @ExcluirId;";
                return sqliteConnection.ExecuteScalar<int>(sqlExcluir, new { CajaId = cajaId, ExcluirId = excluirBoncheId.Value });
            }

            string sql = "SELECT COUNT(*) FROM Bonches WHERE CajaId = @CajaId AND Rechazado = 0;";
            return sqliteConnection.ExecuteScalar<int>(sql, new { CajaId = cajaId });
        }

        public bool Actualizar(Bonche bonche)
        {
            string sql = @"UPDATE Bonches
                           SET CajaId = @CajaId,
                               VariedadId = @VariedadId,
                               Bloque = @Bloque,
                               Cosechador = @Cosechador,
                               Tallos = @Tallos,
                               LongitudCm = @LongitudCm,
                               Rechazado = @Rechazado,
                               CausaRechazo = @CausaRechazo
                           WHERE Id = @Id;";

            return sqliteConnection.Execute(sql, bonche) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Bonches WHERE Id = @Id;";
            return sqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
