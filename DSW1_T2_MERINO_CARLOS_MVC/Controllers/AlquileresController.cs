using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using DSW1_T2_MERINO_CARLOS_MVC.Models;

namespace DSW1_T2_MERINO_CARLOS_MVC.Controllers
{
    public class AlquileresController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AlquileresController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        private HttpClient CrearCliente()
        {
            var cliente = _httpClientFactory.CreateClient();
            cliente.BaseAddress = new Uri(
                _configuration["ApiUrl"]!
            );

            return cliente;
        }

        // LISTAR ALQUILERES CON PAGINACIÓN
        public async Task<IActionResult> Index(int pagina = 1)
        {
            var cliente = CrearCliente();

            var lista = await cliente.GetFromJsonAsync<List<Alquiler>>(
                "api/Alquileres"
            );

            lista ??= new List<Alquiler>();

            int totalRegistros = lista.Count;
            int registrosPorPagina = 5;

            var alquileres = lista
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();

            ViewBag.Pagina = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling(
                (double)totalRegistros / registrosPorPagina
            );
            ViewBag.TotalRegistros = totalRegistros;

            return View(alquileres);
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        public async Task<IActionResult> Edit(int id)
        {
            var cliente = CrearCliente();

            var alquiler = await cliente.GetFromJsonAsync<Alquiler>(
                $"api/Alquileres/{id}"
            );

            if (alquiler == null)
                return NotFound();

            ViewBag.Clientes = await cliente.GetFromJsonAsync<List<Cliente>>(
                "api/Alquileres/Clientes"
            );

            return View(alquiler);
        }

        // GUARDAR ACTUALIZACIÓN
        [HttpPost]
        public async Task<IActionResult> Edit(Alquiler alquiler)
        {
            if (!ModelState.IsValid)
            {
                var cliente = CrearCliente();

                ViewBag.Clientes = await cliente.GetFromJsonAsync<List<Cliente>>(
                    "api/Alquileres/Clientes"
                );

                return View(alquiler);
            }

            var http = CrearCliente();

            var respuesta = await http.PutAsJsonAsync(
                "api/Alquileres/Actualizar",
                alquiler
            );

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Alquiler actualizado correctamente.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "No se pudo actualizar el alquiler.");

            ViewBag.Clientes = await http.GetFromJsonAsync<List<Cliente>>(
                "api/Alquileres/Clientes"
            );

            return View(alquiler);
        }
    }
}