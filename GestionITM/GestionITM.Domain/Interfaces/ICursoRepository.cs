using GestionITM.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using GestionITM.Domain.Models;

namespace GestionITM.Domain.Interfaces
{
    public interface ICursoRepository
    {

        Task<IEnumerable<Curso>> ObtenerTodoAsync();
        Task<Curso?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Curso curso);
        Task<bool> GuardarCambiosAsync(); 

        //Esta nueva que te pide el taller para separar por páginas
        Task<PagedResult<Curso>> ObtenerCursosPaginadosAsync(int pagina, int registrosPorPagina);
    }
}
