using Microsoft.AspNetCore.Mvc;
using DSW1_T2_MERINO_CARLOS.Data;
using DSW1_T2_MERINO_CARLOS.Models;

namespace DSW1_T2_MERINO_CARLOS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlquileresController : ControllerBase
    {
        private readonly AlquilerDAO _dao;

        public AlquileresController(AlquilerDAO dao)
        {
            _dao = dao;
        }

        // GET: api/Alquileres
        [HttpGet]
        public ActionResult<List<Alquiler>> GetAlquileres()
        {
            return Ok(_dao.GetAlquileres());
        }

        // GET: api/Alquileres/Clientes
        [HttpGet("Clientes")]
        public ActionResult<List<Cliente>> GetClientes()
        {
            return Ok(_dao.GetClientes());
        }

        // GET: api/Alquileres/5
        [HttpGet("{id}")]
        public ActionResult<Alquiler> GetAlquilerPorId(int id)
        {
            var alquiler = _dao.GetAlquilerPorId(id);

            if (alquiler == null)
                return NotFound("Alquiler no encontrado");

            return Ok(alquiler);
        }

        // PUT: api/Alquileres/Actualizar
        [HttpPut("Actualizar")]
        public ActionResult ActualizarAlquiler(Alquiler alquiler)
        {
            var existente = _dao.GetAlquilerPorId(alquiler.IdAlquiler);

            if (existente == null)
                return NotFound("Alquiler no encontrado");

            string mensaje = _dao.ActualizarAlquiler(alquiler);

            return Ok(new { mensaje });
        }
    }
}