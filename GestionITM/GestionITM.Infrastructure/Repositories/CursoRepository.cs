using Microsoft.EntityFrameworkCore;
using GestionITM.Domain.Entities;
using GestionITM.Domain.Interfaces;
using GestionITM.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestionITM.AppMovil.Models;

namespace GestionITM.Infrastructure.Repositories
{
    public class CursoRepository : ICursoRepository
    {
        private readonly ApplicationDbContext _context;

        public CursoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<IEnumerable<Curso>> ObtenerTodoAsync()
        {
            return await _context.Cursos.ToListAsync();
        }

        public async Task<Curso?> ObtenerPorIdAsync(int id)
        {
            return await _context.Cursos.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AgregarAsync(Curso curso)
        {
            await _context.Cursos.AddAsync(curso);
            await _context.SaveChangesAsync();
        }

        //LÓGICA DE PAGINACIÓN (Nivel 5):
        public async Task<PagedResult<Curso>> ObtenerCursosPaginadosAsync(int pagina, int registrosPorPagina)
        {
            // 1. Preparamos la consulta con AsNoTracking para que sea súper rápida y eficiente
            var query = _context.Cursos.AsNoTracking();

            // 2. Contamos el total de cursos reales en SQL Server
            int totalRegistros = await query.CountAsync();

            // 3. Calculamos matemáticamente cuántas páginas saldrían en total
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            // 4. Aplicamos el Skip (saltar) y el Take (tomar) según la página actual
            var items = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToListAsync();

            // 5. Devolvemos el contenedor con los datos exactos que espera tu modelo
            return new PagedResult<Curso>
            {
                Items = items,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros,
                RegistrosPorPagina = registrosPorPagina
            };
        }
    }
}
