using GestionITM.Domain.Entities;
using GestionITM.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionITM.Infrastructure;

namespace GestionITM.Infrastructure.Repositories
{ 
    public class MatriculaRepository : IMatriculaRepository
    {
        private readonly ApplicationDbContext _context;

        public MatriculaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Busca el curso para poder revisar los cupos más adelante
        public async Task<Curso?> ObtenerCursoPorIdAsync(int cursoId)
        {
            // Nota: Si en tu entidad 'Curso' la clave primaria no es 'Id', cámbiala aquí
            return await _context.Cursos.FirstOrDefaultAsync(c => c.Id == cursoId);
        }

        // Agrega la matrícula al contexto de Entity Framework
        public async Task<bool> RegistrarMatriculaAsync(Matricula matricula)
        {
            await _context.Matriculas.AddAsync(matricula);
            return true;
        }

        // Guarda físicamente los cambios en SQL Server
        public async Task<bool> GuardarCambiosAsync()
        {
            return (await _context.SaveChangesAsync()) >= 0;
        }
    }
}