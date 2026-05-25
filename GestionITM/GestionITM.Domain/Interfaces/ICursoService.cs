using GestionITM.AppMovil.Models;
using GestionITM.Domain.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionITM.Domain.Interfaces
{
    public interface ICursoService
    {
        Task<IEnumerable<CursoDto>> ObtenerTodosAsync(); 
        Task<CursoDto?> ObtenerPorIdAsync(int id);
        Task<CursoDto> CrearAsync(CursoCreateDto dto);
    }
}