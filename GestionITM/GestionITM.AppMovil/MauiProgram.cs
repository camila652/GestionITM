using Microsoft.Extensions.Logging;
using GestionITM.AppMovil.Handlers;
using GestionITM.AppMovil.Views;
using GestionITM.AppMovil.ViewModels;

namespace GestionITM.AppMovil
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
            .ConfigureFonts(fonts =>
                {
                    
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            //REGISTRO DE INFRAESTRUCTURA HTTP Y SEGURIDAD (NIVEL 5)

            // 1. Registramos tu nuevo interceptor de tokens
            builder.Services.AddTransient<AuthHeaderHandler>();

            builder.Services.AddHttpClient("GestionITMApi", client =>
            {
                // CAMBIO AQUÍ: Agrega la dirección base según tu emulador
                client.BaseAddress = new Uri("http://10.0.2.2:8080/");

                client.Timeout = TimeSpan.FromSeconds(15);
            })
 .AddHttpMessageHandler<AuthHeaderHandler>();

            // Registro de la pantalla de Login
            builder.Services.AddTransient<LoginViewModel>();
                builder.Services.AddTransient<LoginPage>();

                // Registramos el Catálogo de Cursos con Scroll Infinito
                builder.Services.AddTransient<CursosViewModel>();
                builder.Services.AddTransient<CursosPage>();

                return builder.Build();
            }
        }
    }

