using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionITM.Domain.Entities;

namespace GestionITM.AppMovil.Models
{
    public class CursoPaginadoResponse
    {
        public List<Curso> Items { get; set; } = new List<Curso>();
        public int PaginaActual { get; set; }
        public int TotalPaginas { get; set; }
        public int TotalRegistros { get; set; }
    }
}