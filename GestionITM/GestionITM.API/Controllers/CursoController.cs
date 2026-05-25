using Microsoft.AspNetCore.Mvc;
using GestionITM.Domain.Interfaces;
using GestionITM.Domain.Entities;


namespace GestionITM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursoController : ControllerBase
    {
        private readonly ICursoRepository _repository;

        public CursoController(ICursoRepository repository)
        {
            _repository = repository;
        }

        // GET: api/curso
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Curso>>> GetCursos()
        {
            var cursos = await _repository.ObtenerTodoAsync();
            return Ok(cursos);
        }

        // GET: api/curso/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Curso>> GetCurso(int id)
        {
            var curso = await _repository.ObtenerPorIdAsync(id);
            if (curso == null)
            {
                return NotFound(new { message = $"Curso con ID {id} no encontrado." });
            }
            return Ok(curso);
        }

        // POST: api/curso
        [HttpPost]
        public async Task<ActionResult> PostCurso(Curso curso)
        {
            await _repository.AgregarAsync(curso);
            return CreatedAtAction(nameof(GetCurso), new { id = curso.Id }, curso);
        }

        // ENDPOINT: GET: api/curso/paginado
        // Soporta la paginación de Nivel 5 para el scroll infinito de la app móvil
        [HttpGet("paginado")]
        public async Task<IActionResult> ObtenerCursosPaginados([FromQuery] int pagina = 1, [FromQuery] int registrosPorPagina = 10)
        {
            try
            {
                // Validaciones de seguridad por si mandan datos extraños
                if (pagina <= 0) pagina = 1;
                if (registrosPorPagina <= 0) registrosPorPagina = 10;

                // Llama al método matemático que creamos en tu repositorio
                var resultado = await _repository.ObtenerCursosPaginadosAsync(pagina, registrosPorPagina);

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener los cursos paginados.", detalle = ex.Message });
            }
        }
    }
}
