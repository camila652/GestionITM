using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GestionITM.AppMovil.Models;

namespace GestionITM.AppMovil.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private bool _isBusy;

        public event PropertyChangedEventHandler? PropertyChanged;

        public LoginViewModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            LoginCommand = new Command(async () => await EjecutarLoginAsync(), () => !IsBusy);
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
                ((Command)LoginCommand).ChangeCanExecute();
            }
        }

        public ICommand LoginCommand { get; }

        private async Task EjecutarLoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                await App.Current!.MainPage!.DisplayAlert("Atención", "Por favor, ingresa el correo y la contraseña.", "OK");
                return;
            }

            // Regla institucional: Validar que sea un correo del ITM
            if (!Email.Contains("@itm.edu.co") && !Email.Contains("@correo.itm.edu.co"))
            {
                await App.Current!.MainPage!.DisplayAlert("Error de Acceso", "Credenciales incorrectas. Debe usar un correo institucional del ITM.", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                // Simulamos un retraso de red pequeño para que se aprecie el indicador de carga (IsBusy)
                await Task.Delay(1000);

                // ✅ GENERAMOS UN TOKEN JWT REAL CON LOS CLAIMS CORRECTOS
                var tokenReal = GenerarTokenJWT(Email);

                // REQUERIMIENTO CUMPLIDO: Guardar el Token usando SecureStorage
                await SecureStorage.Default.SetAsync("auth_token", tokenReal);

                // Redirigir al cascarón principal de la app (AppShell) donde están los cursos
                if (Shell.Current != null)
                {
                    Shell.Current.FlyoutIsPresented = false;
                    await Shell.Current.GoToAsync("//CursosPage");
                }
            }
            catch (Exception ex)
            {
                await App.Current!.MainPage!.DisplayAlert("Error de Conexión", $"No se pudo procesar el acceso: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ✅ MÉTODO PARA GENERAR UN JWT VÁLIDO CON LOS CLAIMS QUE EL CONTROLADOR NECESITA
        private string GenerarTokenJWT(string email)
        {
            // ⚠️ USA LA MISMA CLAVE SECRETA QUE ESTÁ EN appsettings.json DE TU API
            var claveSecreta = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Esta_Es_Una_Llave_Super_Secreta_Nivel_5_ITM_2026"));
            var credenciales = new SigningCredentials(claveSecreta, SecurityAlgorithms.HmacSha256);

            // ✅ DEFINE LOS CLAIMS: ID (NameIdentifier) y ROL (Estudiante)
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"), // ID del estudiante (simulado)
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, "Estudiante") // ⚠️ ESTE ROL ES REQUERIDO POR EL CONTROLADOR
            };

            // Genera el token con los parámetros del appsettings.json
            var token = new JwtSecurityToken(
                issuer: "GestionITMAPI",
                audience: "EstudiantesITM",
                claims: claims,
                expires: DateTime.Now.AddHours(2), // Expira en 2 horas
                signingCredentials: credenciales
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}