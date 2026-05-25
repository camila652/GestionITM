using GestionITM.AppMovil.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GestionITM.AppMovil.ViewModels
{
    public class CursosViewModel : INotifyPropertyChanged
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private int _paginaActual = 1;
        private int _totalPaginas = 1;
        private bool _isBusy;

        public event PropertyChangedEventHandler? PropertyChanged;

        //Usamos CursoDto para que mapee exacto con las propiedades de tu XAML
        public ObservableCollection<CursoDto> Cursos { get; set; } = new ObservableCollection<CursoDto>();

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        public ICommand CargarCursosCommand { get; }
        public ICommand CargarMasCursosCommand { get; }
        public ICommand MatricularCursoCommand { get; }

        public CursosViewModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;

            CargarCursosCommand = new Command(async () => await ObtenerCursosPaginadosAsync(reiniciar: true));
            CargarMasCursosCommand = new Command(async () => await ObtenerCursosPaginadosAsync(reiniciar: false));
            MatricularCursoCommand = new Command<CursoDto>(async (curso) => await MatricularEstudianteAsync(curso));

           
            Task.Run(async () => await ObtenerCursosPaginadosAsync(reiniciar: true));
        }

        // LÓGICA DEL SCROLL INFINITO
        private async Task ObtenerCursosPaginadosAsync(bool reiniciar)
        {
            if (IsBusy) return;

            if (reiniciar)
            {
                _paginaActual = 1;
                Cursos.Clear();
            }
            else
            {
                if (_paginaActual >= _totalPaginas) return;
                _paginaActual++;
            }

            IsBusy = true;

            try
            {
                var client = _httpClientFactory.CreateClient("GestionITMApi");
                var response = await client.GetAsync($"api/curso/paginado?page={_paginaActual}&pageSize=10");

                // AQUÍ ESTÁ EL CAMBIO PARA DEPURAR
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    await App.Current!.MainPage!.DisplayAlert("Error de API", $"Código: {response.StatusCode}. Detalle: {errorContent}", "OK");
                    return;
                }

                var responseString = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"Respuesta de la API: {responseString}");
                    var resultado = JsonSerializer.Deserialize<CursoPaginadoResponseLocal>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (resultado != null)
                    {
                        _totalPaginas = resultado.TotalPaginas;

                        foreach (var curso in resultado.Items)
                        {
                            Cursos.Add(curso);
                        }
                    }
            }
            catch (Exception ex)
            { 
    await App.Current!.MainPage!.DisplayAlert("Error Crítico", ex.Message, "OK");
    }
            finally
            {
                IsBusy = false;
            }
        }

        // REQUERIMIENTO CUMPLIDO: MATRÍCULA DINÁMICA CON CAPTURA DE ERROR EN DOCKER
        private async Task MatricularEstudianteAsync(CursoDto curso)
        {
            if (curso == null) return;

            bool confirmar = await App.Current!.MainPage!.DisplayAlert("Confirmación", $"¿Deseas matricularte en el curso: {curso.Nombre}?", "Sí", "No");
            if (!confirmar) return;

            try
            {
                var client = _httpClientFactory.CreateClient("GestionITMApi");

                var matriculaData = new { CursoId = curso.Id };
                var json = JsonSerializer.Serialize(matriculaData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/matricula", content);

                if (response.IsSuccessStatusCode)
                {
                    await App.Current!.MainPage!.DisplayAlert("¡Éxito!", "Te has matriculado correctamente en este curso.", "Excelente");

                    // Optimización UX: Descontar el cupo visualmente de inmediato
                    if (curso.CuposDisponibles > 0)
                    {
                        curso.CuposDisponibles--;
                    }
                }
                else
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    string mensajeDisplay = "No se pudo realizar la matrícula.";

                    if (!string.IsNullOrWhiteSpace(errorResponse))
                    {
                        try
                        {
                            using var doc = JsonDocument.Parse(errorResponse);
                            if (doc.RootElement.TryGetProperty("error", out var errorProp))
                                mensajeDisplay = errorProp.GetString() ?? mensajeDisplay;
                            else if (doc.RootElement.TryGetProperty("message", out var msgProp))
                                mensajeDisplay = msgProp.GetString() ?? mensajeDisplay;
                            else
                                mensajeDisplay = errorResponse;
                        }
                        catch
                        {
                            mensajeDisplay = errorResponse;
                        }
                    }

                    await App.Current!.MainPage!.DisplayAlert("Matrícula憑 Rechazada 🚫", mensajeDisplay, "Entendido");
                }
            }
            catch (Exception ex)
            {
                await App.Current!.MainPage!.DisplayAlert("Error del Sistema", $"Ocurrió un problema inesperado: {ex.Message}", "OK");
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // (Para evitar depender de la capa de infraestructura/dominio del backend)
    public class CursoDto : INotifyPropertyChanged
    {
        private int _cuposDisponibles;
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;

       
        [JsonPropertyName("cuposDisponibles")]
        public int CuposDisponibles
        {
            get => _cuposDisponibles;
            set { _cuposDisponibles = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class CursoPaginadoResponseLocal
    {
        public List<CursoDto> Items { get; set; } = new List<CursoDto>();
        public int TotalPaginas { get; set; }
        public int TotalItems { get; set; }
    }
}