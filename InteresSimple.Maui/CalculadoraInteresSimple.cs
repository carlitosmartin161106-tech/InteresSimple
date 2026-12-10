using System.Text;

namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(decimal capitalInicial, decimal tasaInteres, decimal periodos)
        {
            return capitalInicial * (tasaInteres / 100m) * periodos;
        }

        public static decimal CalcularImporteTotalPagado(decimal capitalInicial, decimal tasaInteres, decimal periodos)
        {
            decimal interes = CalcularInteresDelPeriodo(capitalInicial, tasaInteres, periodos);
            return capitalInicial + interes;
        }
    }
}
