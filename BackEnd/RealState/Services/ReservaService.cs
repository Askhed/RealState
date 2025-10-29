using Microsoft.AspNetCore.Mvc;
using RealState.Helpers;
using RealState.Models;

namespace RealState.Services
{
    public class ReservaService
    {
        public List<Reserva> ObtenerReservasDesdeIcal(string rutaArchivo)
        {
            return IcalHelper.LeerReservasDesdeArchivo(rutaArchivo);
        }
    }
}
