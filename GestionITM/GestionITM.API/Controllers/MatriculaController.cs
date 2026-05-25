using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GestionITM.Domain.Dtos;
using GestionITM.Domain.Interfaces;
using GestionITM.Infrastructure.Services;
using System.Security.Claims;

namespace GestionITM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //SEGURIDAD JWT: Solo permite la entrada si el usuario está autenticado
    [Authorize]
    public class MatriculaController : ControllerBase
    {
        private readonly IMatriculaService _matriculaService;

        public MatriculaController(IMatriculaService matriculaService)
        {
            _matriculaService = matriculaService;
        }

        [HttpPost]
        //SEGURIDAD JWT: Restringe el acceso únicamente a usuarios con rol "Estudiante"
        [Authorize(Roles = "Estudiante")]
        public async Task<IActionResult> RegistrarMatricula([FromBody] MatriculaCreateDto dto)
        {
            try
            {
                //Extrae el ID del estudiante directamente desde el Token JWT de manera segura
                var estudianteIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(estudianteIdClaim) || !int.TryParse(estudianteIdClaim, out int estudianteId))
                {
                    return Unauthorized(new { mensaje = "Token inválido o estudiante no identificado." });
                }

                // Ejecuta el servicio (El Chef revisa cupos y guarda en la base de datos)
                var resultado = await _matriculaService.MatricularEstudianteAsync(dto, estudianteId);

                if (resultado)
                {
                    return Ok(new { mensaje = "Matrícula procesada y registrada con éxito." });
                }

                return BadRequest(new { mensaje = "No se pudo procesar la matrícula." });
            }
            // Captura la excepción controlada de cupos que programamos en el servicio
            catch (NoCuposException ex)
            {
                // Retorna un error 400 elegante para que la App móvil lo lea sin cerrarse de golpe
                return BadRequest(new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ocurrió un error interno en el servidor.", detalle = ex.Message });
            }
        }
    }
}