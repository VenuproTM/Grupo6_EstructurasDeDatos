using System;
using System.Globalization;

namespace ComercialAndina.ComercialAndina.Models
{
    /// <summary>
    /// Representa un gasto registrado en el sistema comercial.
    /// </summary>
    public sealed class Gasto
    {
        public string Codigo { get; }
        public DateTime Fecha { get; }
        public string Categoria { get; }
        public string Descripcion { get; }
        public decimal Monto { get; }

        public Gasto(
            string codigo,
            DateTime fecha,
            string categoria,
            string descripcion,
            decimal monto)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException(
                    "El código del gasto es obligatorio.");

            if (string.IsNullOrWhiteSpace(categoria))
                throw new ArgumentException(
                    "La categoría del gasto es obligatoria.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException(
                    "La descripción del gasto es obligatoria.");

            if (monto <= 0)
                throw new ArgumentException(
                    "El monto del gasto debe ser mayor que cero.");

            Codigo = codigo.Trim().ToUpperInvariant();
            Fecha = fecha;
            Categoria = categoria.Trim();
            Descripcion = descripcion.Trim();
            Monto = Math.Round(monto, 2);
        }

        public override string ToString()
        {
            return Codigo + " | " +
                   Fecha.ToString("dd/MM/yyyy") + " | " +
                   Categoria + " | " +
                   Descripcion + " | S/ " +
                   Monto.ToString("N2", CultureInfo.GetCultureInfo("es-PE"));
        }
    }
}