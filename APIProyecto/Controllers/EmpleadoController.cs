using APIProyecto.Data;
using Microsoft.AspNetCore.Mvc;

namespace APIProyecto.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _objEmpleadoData;
        public EmpleadoController(clsCatEmpleadosData empleadosData)
        {
            _objEmpleadoData = empleadosData;
        }

        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<clsCatEmpleados> lista = await _objEmpleadoData.ListaEmpleados();
            return StatusCode(200, lista);
        }

        [HttpGet("{IdEmpleado}")]
        public async Task<IActionResult> obtener(int IdEmpleado)
        {
            clsCatEmpleados objEmpleado = await _objEmpleadoData.ObtenerEmpleado(IdEmpleado);
            return StatusCode(200, objEmpleado);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] clsCatEmpleados pobEmpleado)
        {
            bool respuesta  = await _objEmpleadoData.CrearEmpleado(pobEmpleado);
            return StatusCode(200, respuesta);
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] clsCatEmpleados pobEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EditarEmpleado(pobEmpleado);
            return StatusCode(200, respuesta);
        }

        [HttpDelete("{IdEmpleado}")]
        public async Task<IActionResult> Eliminar(int IdEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EliminarEmpleado(IdEmpleado);
            return StatusCode(200, respuesta);
        }

    }
}
