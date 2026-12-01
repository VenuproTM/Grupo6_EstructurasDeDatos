using System;
using System.Collections.Generic;
using System.Linq;
using ComercialAndina.ComercialAndina.Maestros;
using ComercialAndina.ComercialAndina.Models;
using ComercialAndina.ComercialAndina.Validaciones;

namespace ComercialAndina.ComercialAndina.Procesos
{
    /// <summary>
    /// PROCESO: registro y consulta de gastos.
    /// </summary>
    public sealed class ProcesoGastos
    {
        private readonly List<Gasto> gastos =
            new List<Gasto>();

        public Gasto Registrar(
            DateTime fecha,
            string categoria,
            string descripcion,
            decimal monto)
        {
            // 1. Validar la fecha del gasto.

            fecha = Validador.FechaNoFutura(
                fecha, "fecha del gasto");

            // 2. Validar la categoría.


            if (string.IsNullOrWhiteSpace(categoria))
            {
                throw new ArgumentException(
                    "Seleccione una categoría de gasto válida.");
            }

            categoria = Catalogos.CategoriasGasto.FirstOrDefault(
                c => string.Equals(
                    c,
                    categoria.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (categoria == null)
            {
                throw new ArgumentException(
                    "Seleccione una categoría de gasto válida.");
            }


            // 3. Validar la descripción.

            descripcion = Validador.Texto(
                descripcion,
                "la descripción del gasto",
                3,
                150);

            // 4. Validar el monto.

            monto = Validador.Monto(
                monto,
                "monto del gasto",
                10000000m);

            // 5. Generar el código del gasto.

            Gasto gasto = new Gasto(
                "G-" + (gastos.Count + 1).ToString("D4"),
                fecha,
                categoria,
                descripcion,
                monto);

            // 6. Guardar el gasto.

            gastos.Add(gasto);

            return gasto;
        }

        // Devuelve una copia de la lista de gastos registrados.
        public List<Gasto> ObtenerTodos()
        {
            return gastos.ToList();
        }
    }
}