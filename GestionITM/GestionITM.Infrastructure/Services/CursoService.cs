using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionITM.Domain.Dtos;
using GestionITM.Domain.Entities;
using GestionITM.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestionITM;
using GestionITM.AppMovil.Models;

namespace GestionITM.Infrastructure.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _repository;

        public CursoService(ICursoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CursoDto>> ObtenerTodosAsync()
        {
            var cursos = await _repository.ObtenerTodoAsync();
            return cursos.Select(c => new CursoDto
            {
                Id = c.Id,
                Codigo = c.Codigo,
                Nombre = c.Nombre,
                Creditos = c.Creditos,
                Cupos = c.Cupos,
                CuposDisponibles = c.CuposDisponibles
            }).ToList();
        }

        public async Task<CursoDto?> ObtenerPorIdAsync(int id)
        {
            var curso = await _repository.ObtenerPorIdAsync(id);
            if (curso == null) return null;

            return new CursoDto
            {
                Id = curso.Id,
                Codigo = curso.Codigo,
                Nombre = curso.Nombre,
                Creditos = curso.Creditos,
                Cupos = curso.Cupos,
                CuposDisponibles = curso.CuposDisponibles
            };
        }

        public async Task<CursoDto> CrearAsync(CursoCreateDto dto)
        {
            var curso = new Curso
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                Creditos = dto.Creditos,
                Cupos = dto.Cupos,
                CuposDisponibles = dto.Cupos
            };

            await _repository.AgregarAsync(curso);
            await _repository.GuardarCambiosAsync();

            return new CursoDto
            {
                Id = curso.Id,
                Codigo = curso.Codigo,
                Nombre = curso.Nombre,
                Creditos = curso.Creditos,
                Cupos = curso.Cupos,
                CuposDisponibles = curso.CuposDisponibles
            };
        }
    }
}
