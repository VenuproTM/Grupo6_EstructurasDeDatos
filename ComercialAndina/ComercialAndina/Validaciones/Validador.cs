using System;
using System.Text.RegularExpressions;
using System.Globalization;

namespace ComercialAndina.ComercialAndina.Validaciones
{
    /// <summary>
    /// Reglas de validación reutilizables.
    /// Todas lanzan ArgumentException cuando los datos
    /// ingresados no cumplen las condiciones establecidas.
    /// </summary>
    public static class Validador
    {

        // Códigos: letras, números y guion.
        private static readonly Regex RxCodigo =
            new Regex(
                @"^[A-Za-z0-9-]{3,20}$",
                RegexOptions.Compiled);

        // Nombres de personas.
        private static readonly Regex RxNombre =
            new Regex(
                @"^\p{L}[\p{L} .'-]{2,79}$",
                RegexOptions.Compiled);

        // Textos descriptivos.
        private static readonly Regex RxTexto =
            new Regex(
                @"^[\p{L}\p{N} .,;:/_&()#+%""'!?¡¿-]+$",
                RegexOptions.Compiled);

        // Reduce varios espacios consecutivos a uno.
        private static readonly Regex RxEspacios =
             new Regex(
                @"\s{2,}",
                RegexOptions.Compiled);

        public static string Codigo(string valor,string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException(
                    "Ingrese el " + campo + ".");

            string v = valor.Trim().ToUpperInvariant();

            if (!RxCodigo.IsMatch(v))
            {
                throw new ArgumentException(
                    "El " + campo +
                    " debe contener entre 3 y 20 caracteres, " +
                    "utilizando únicamente letras, números y guiones.");
            }

            return v;
        }
        public static string NombrePersona(
            string valor,
            string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException(
                    "Ingrese el " + campo + ".");

            string v = RxEspacios.Replace(
                valor.Trim(), " ");

            if (!RxNombre.IsMatch(v))
            {
                throw new ArgumentException(
                    "El " + campo +
                    " solo admite letras, espacios, punto, " +
                    "apóstrofo y guion (3 a 80 caracteres).");
            }

            return v;
        }
        public static string Texto(
            string valor,
            string campo,
            int min,
            int max)
        {
            if (string.IsNullOrWhiteSpace(campo))
                throw new ArgumentException(
                    "El nombre del campo es obligatorio.");

            if (min < 1 || max < min)
                throw new ArgumentOutOfRangeException(
                    nameof(min),
                    "Los límites de longitud no son válidos.");

            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException(
                    "Ingrese " + campo + ".");

            string v = RxEspacios.Replace(
                valor.Trim(), " ");

            if (v.Length < min || v.Length > max)
            {
                throw new ArgumentException(
                    campo.Substring(0, 1).ToUpperInvariant() +
                    campo.Substring(1) +
                    " debe tener entre " + min +
                    " y " + max + " caracteres.");
            }

            if (!RxTexto.IsMatch(v) ||
                !Regex.IsMatch(v, @"[\p{L}\p{N}]"))
            {
                throw new ArgumentException(
                    campo.Substring(0, 1).ToUpperInvariant() +
                    campo.Substring(1) +
                    " contiene caracteres no permitidos.");
            }

            return v;
        }
        public static int Cantidad(int valor, int max)
        {
            if (valor <= 0)
                throw new ArgumentException(
                    "La cantidad debe ser mayor que cero.");

            if (max <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(max));

            if (valor > max)
                throw new ArgumentException(
                    "La cantidad no puede superar " + max + ".");

            return valor;
        }

        public static decimal Monto(
            decimal valor,
            string campo,
            decimal max)
        {
            if (valor <= 0)
                throw new ArgumentException(
                    "El " + campo +
                    " debe ser mayor que cero.");

            if (max <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(max));

            if (valor > max)
            {
                throw new ArgumentException(
                    "El " + campo +
                    " no puede superar S/ " +
                    max.ToString("N2",
                        CultureInfo.GetCultureInfo("es-PE")) +
                    ".");
            }

            return Math.Round(valor, 2);
        }

        public static DateTime FechaNoFutura(
            DateTime valor,
            string campo)
        {
            if (valor.Date > DateTime.Today)
                throw new ArgumentException(
                    "La " + campo + " no puede ser futura.");

            if (valor.Year < 2000)
                throw new ArgumentException(
                    "La " + campo + " no es válida.");

            return valor;
        }
    }
}