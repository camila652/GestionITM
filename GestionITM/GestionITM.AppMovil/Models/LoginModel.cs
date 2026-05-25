using System;
using System.Collections.Generic;
using System.Text;

namespace GestionITM.AppMovil.Models
{
    // Lo que le mandamos a la API
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // Lo que la API nos responde cuando el login es correcto
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Expiracion { get; set; } = string.Empty;
    }
}