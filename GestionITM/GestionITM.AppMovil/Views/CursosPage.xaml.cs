using System;
using System.Collections.Generic;
using System.Text;
using GestionITM.AppMovil.ViewModels;

namespace GestionITM.AppMovil.Views
{
    public partial class CursosPage : ContentPage
    {
        private readonly CursosViewModel _viewModel;

        public CursosPage(CursosViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        // Este método se ejecuta automáticamente cada vez que la pantalla aparece en el celular
        protected override void OnAppearing()
        {
            base.OnAppearing();
            // Disparamos la carga de la primera página de cursos
            _viewModel.CargarCursosCommand.Execute(null);
        }
    }
}