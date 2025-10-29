using RealState.Models;
using System.Globalization;

namespace RealState.Helpers
{
    public static class IcalHelper
    {
        public static List<Reserva> LeerReservasDesdeArchivo(string rutaArchivo)
        {
            var reservas = new List<Reserva>();
            if (!File.Exists(rutaArchivo))
                return reservas;

            var lineas = File.ReadAllLines(rutaArchivo);
            DateTime? inicio = null;
            DateTime? fin = null;

            foreach (var linea in lineas)
            {
                if (linea.StartsWith("DTSTART"))
                    inicio = ParseFecha(linea);

                else if (linea.StartsWith("DTEND"))
                    fin = ParseFecha(linea);

                else if (linea.StartsWith("END:VEVENT") && inicio.HasValue && fin.HasValue)
                {
                    reservas.Add(new Reserva
                    {
                        FechaInicio = inicio.Value,
                        FechaFin = fin.Value,
                        Fuente = "Airbnb"
                    });

                    inicio = null;
                    fin = null;
                }
            }

            return reservas;
        }

        private static DateTime? ParseFecha(string linea)
        {
            // Ejemplo: DTSTART;VALUE=DATE:20251108
            var partes = linea.Split(':');
            if (partes.Length < 2)
                return null;

            if (DateTime.TryParseExact(partes[1], "yyyyMMdd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
            {
                return fecha;
            }

            return null;
        }
    }
}
