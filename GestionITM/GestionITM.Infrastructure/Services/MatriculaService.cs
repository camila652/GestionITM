using GestionITM.Domain.Dtos;
using GestionITM.Domain.Entities;
using GestionITM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;


namespace GestionITM.Infrastructure.Services
{
    public class NoCuposException : Exception
    {
        public NoCuposException(string message) : base(message) { }
    }

    public class MatriculaService : IMatriculaService
    {
        private readonly IMatriculaRepository _repository;

        public MatriculaService(IMatriculaRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> MatricularEstudianteAsync(MatriculaCreateDto dto, int estudianteId)
        {
            // 1. Buscamos el curso
            var curso = await _repository.ObtenerCursoPorIdAsync(dto.CursoId);
            if (curso == null)
            {
                throw new KeyNotFoundException("El curso solicitado no existe.");
            }

            // 2. REGLA DE NEGOCIO: Cambiar a CuposDisponibles
            if (curso.CuposDisponibles <= 0) 
            {
                throw new NoCuposException($"Lo sentimos, el curso '{curso.Nombre}' ya no tiene cupos disponibles.");
            }

            // 3. Restamos un cupo usando CuposDisponibles
            curso.CuposDisponibles--; 

            // 4. Creamos la matrícula
            var nuevaMatricula = new Matricula
            {
                CursoId = dto.CursoId,
                EstudianteId = estudianteId,
                Periodo = "2026-1",
                Estado = "Activa"
            };

            await _repository.RegistrarMatriculaAsync(nuevaMatricula);
            return await _repository.GuardarCambiosAsync();
        }
    }
}