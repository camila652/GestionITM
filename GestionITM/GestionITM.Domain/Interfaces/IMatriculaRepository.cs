using GestionITM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionITM.Domain.Interfaces
{
    public interface IMatriculaRepository
    {
        Task<bool> RegistrarMatriculaAsync(Matricula matricula);
        Task<Curso?> ObtenerCursoPorIdAsync(int cursoId);
        Task<bool> GuardarCambiosAsync();
    }
}
