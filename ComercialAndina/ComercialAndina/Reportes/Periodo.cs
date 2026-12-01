using System;
using System.Globalization;

namespace ComercialAndina.ComercialAndina.Reportes
{
    public enum TipoPeriodo
    {
        Dia,
        Mes,
        Anio,
        Rango
    }

    /// <summary>
    /// Representa un intervalo de fechas.
    /// Ambos extremos están incluidos.
    /// </summary>
    public sealed class Periodo
    {
        private static readonly CultureInfo Cultura =
            new CultureInfo("es-PE");

        public TipoPeriodo Tipo { get; }
        public DateTime Desde { get; }
        public DateTime Hasta { get; }

        private Periodo(
            TipoPeriodo tipo,
            DateTime desde,
            DateTime hasta)
        {
            Tipo = tipo;
            Desde = desde.Date;
            Hasta = hasta.Date;
        }

        /// <summary>
        /// Crea un periodo diario, mensual, anual o personalizado.
        /// </summary>
        public static Periodo Crear(
            TipoPeriodo tipo,
            DateTime referencia,
            DateTime hasta)
        {
            switch (tipo)
            {
                case TipoPeriodo.Dia:

                    return new Periodo(
                        tipo,
                        referencia,
                        referencia);

                case TipoPeriodo.Mes:

                    DateTime primero = new DateTime(
                        referencia.Year,
                        referencia.Month,
                        1);

                    return new Periodo(
                        tipo,
                        primero,
                        primero.AddMonths(1).AddDays(-1));

                case TipoPeriodo.Anio:

                    return new Periodo(
                        tipo,
                        new DateTime(referencia.Year, 1, 1),
                        new DateTime(referencia.Year, 12, 31));

                case TipoPeriodo.Rango:

                    if (hasta.Date < referencia.Date)
                    {
                        throw new ArgumentException(
                            "La fecha final no puede ser anterior a la inicial.");
                    }

                    return new Periodo(
                        tipo,
                        referencia,
                        hasta);

                default:

                    throw new ArgumentException(
                        "El tipo de periodo seleccionado no es válido.",
                        nameof(tipo));
            }
        }

        /// <summary>
        /// Comprueba si una fecha pertenece al periodo.
        /// </summary>
        public bool Contiene(DateTime fecha)
        {
            return fecha.Date >= Desde &&
                   fecha.Date <= Hasta;
        }

        /// <summary>
        /// Devuelve una descripción legible del periodo.
        /// </summary>
        public string Descripcion
        {
            get
            {
                switch (Tipo)
                {
                    case TipoPeriodo.Dia:

                        return "Día " +
                            Desde.ToString("dd/MM/yyyy");

                    case TipoPeriodo.Mes:

                        return "Mes de " +
                            Desde.ToString("MMMM yyyy", Cultura);

                    case TipoPeriodo.Anio:

                        return "Año " + Desde.Year;

                    case TipoPeriodo.Rango:

                        return "Del " +
                            Desde.ToString("dd/MM/yyyy") +
                            " al " +
                            Hasta.ToString("dd/MM/yyyy");

                    default:

                        return "Periodo no definido";
                }
            }
        }
    }
}