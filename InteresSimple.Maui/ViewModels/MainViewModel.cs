using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;

namespace InteresSimple.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // Entradas del formulario
        [ObservableProperty]
        private string _montoInicial = string.Empty;

        [ObservableProperty]
        private string _porcentajeInteres = string.Empty;

        [ObservableProperty]
        private string _aniosPlazo = string.Empty;

        // Resultados mostrados en pantalla
        [ObservableProperty]
        private string _montoInteres = string.Empty;

        [ObservableProperty]
        private string _saldoFinal = string.Empty;

        public MainViewModel()
        {
            Limpiar();
        }

        [RelayCommand]
        public void Calcular()
        {
            bool montoValido = decimal.TryParse(MontoInicial, out decimal monto);
            bool tasaValida = decimal.TryParse(PorcentajeInteres, out decimal tasa);
            bool plazoValido = decimal.TryParse(AniosPlazo, out decimal tiempo);

            if (montoValido && tasaValida && plazoValido)
            {
                decimal interes = CalculadoraInteresSimple.CalcularInteresDelPeriodo(monto, tasa, tiempo);
                decimal total = CalculadoraInteresSimple.CalcularImporteTotalPagado(monto, tasa, tiempo);

                MontoInteres = interes.ToString("C2");
                SaldoFinal = total.ToString("C2");
            }
        }

        [RelayCommand]
        public void Limpiar()
        {
            MontoInicial = string.Empty;
            PorcentajeInteres = string.Empty;
            AniosPlazo = string.Empty;
            MontoInteres = string.Empty;
            SaldoFinal = string.Empty;
        }
    }
}