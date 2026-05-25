using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GestionITM.AppMovil.Models
{
    public class CursoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public int Creditos { get; set; }  
        public int Cupos { get; set; }     

        
        // Le decimos que busque "Cupos" en el JSON
        [JsonPropertyName("cupos")]
        public int CuposDisponibles { get; set; }
    }
}