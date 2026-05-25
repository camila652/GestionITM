using System;
using System.Collections.Generic;
using System.Text;
using GestionITM.AppMovil.ViewModels;

namespace GestionITM.AppMovil.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();

        // Esto conecta la vista con la lógica del ViewModel
        BindingContext = viewModel;
    }
}