using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionITM.AppMovil.Models;

namespace GestionITM.AppMovil.ViewModels
{
    //Regla de oro 1: la calse debe ser parcial y heredar de ObservableObject
    public partial class ProfesoresViewModel : ObservableObject
    {
        //Regla de oro 2: usar ObservableCollection, NUNCA List.
        //Una lista normal no le avisa a la pantalla cuando se le agrega un dato.
        //ObservableCollection<ProfesorModel> ListaProfesores { get; set;}
        public ObservableCollection<ProfesorModel> ListaProfesores { get; set; }

        //Regla de oro 3: Las variables que cambian en pantalla van en MINÚSCULAS
        // y llevan el atributo [ObservableProperty]
        [ObservableProperty]
        private string tituloPantalla = "Directorio de profesores ITM";

        [ObservableProperty]
        private bool estaCargando;

        public ProfesoresViewModel()
        {
            //En la proxima clase llamaremos a la api aqui
            //ListaProfesores = new ObservableCollection<ProfesorModel>();
            //CargarProfesores();
        }

        //Regla de oro 4: Los botones no llaman metodos normales, llaman "comandos".
        //El atributo [RelayCommand] convierte este metodo en un botón conectable desde la vista.
        [RelayCommand]
        public async Task CargarPtofesores()
        {
            if (EstaCargando) return; //Evita que el usuario oprima el botón 50 veces seguidas.}

            EstaCargando = true; // al cambiar a true, la pantalla va a mostrar una ruedita de carga.

            try
            {
                //Simulamos una demora de red (ir a buscar a la API)
                await Task.Delay(2000);

                //Agregamos datos falsos por el momento.
                ListaProfesores.Clear();
                ListaProfesores.Add(new ProfesorModel { Id = 1, Nombre = "Juan Perez", Especialidad = "Backen y Arquitectura Cloud" });
                ListaProfesores.Add(new ProfesorModel { Id = 2, Nombre = "Sara Quinbayo", Especialidad = "Arquitectura" });
                ListaProfesores.Add(new ProfesorModel { Id = 3, Nombre = "Tomas Reyes", Especialidad = "Seguridad" });

                tituloPantalla = $"Se cargaron {ListaProfesores.Count} profesores";
            }
            finally
            { 
                EstaCargando = false; // Apagamos la ruedita de carga.
            }
        }
    }
}
