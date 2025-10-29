using Microsoft.Data.SqlClient;
using RealState.Helpers;
using RealState.Models;

namespace RealState.Data
{
    public class PropiedadRepository
    {
        private readonly DatabaseHelper _db;

        public PropiedadRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Propiedad> Listar()
        {
            var propiedades = new List<Propiedad>();

            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = _db.CreateStoredProcedure("spPropiedadesListar", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        propiedades.Add(MapPropiedad(reader));
                    }
                }
            }

            return propiedades;
        }

        public Propiedad? ObtenerPorId(int id)
        {
            Propiedad? propiedad = null;

            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = _db.CreateStoredProcedure("spPropiedadObtenerPorId", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            propiedad = MapPropiedad(reader);
                        }
                    }
                }
            }

            return propiedad;
        }

        private Propiedad MapPropiedad(SqlDataReader reader)
        {
            return new Propiedad
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Nombre = reader["Nombre"].ToString() ?? "",
                Descripcion = reader["Descripcion"].ToString() ?? "",
                Direccion = reader["Direccion"].ToString() ?? "",
                ImagenPrincipal = reader["ImagenPrincipal"].ToString() ?? "",
                PrecioPorNoche = reader.GetDecimal(reader.GetOrdinal("PrecioPorNoche")),
                Activa = reader.GetBoolean(reader.GetOrdinal("Activa"))
            };
        }
    }
}
