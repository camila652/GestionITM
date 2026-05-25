using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionITM.Domain.Models;

namespace GestionITM.Domain.Dtos
{
    public class MatriculaCreateDto
    {
        public int CursoId { get; set; }
        // El EstudianteId lo podemos extraer del Token JWT en el controlador por seguridad
    }
}
