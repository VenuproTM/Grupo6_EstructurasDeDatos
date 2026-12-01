using System;
using System.Linq;
using ComercialAndina.ComercialAndina.Estructuras;
using ComercialAndina.ComercialAndina.Maestros;
using ComercialAndina.ComercialAndina.Models;
using ComercialAndina.ComercialAndina.Validaciones;

namespace ComercialAndina.ComercialAndina.Procesos
{
    /// <summary>
    /// PROCESO: anulación de ventas.
    /// Conserva el historial de anulaciones mediante una pila.
    /// </summary>
    public sealed class ProcesoAnulaciones
    {
        private readonly ProcesoVentas ventas;

        public PilaReversas Historial { get; } =
            new PilaReversas();

        public ProcesoAnulaciones(ProcesoVentas ventas)
        {
            this.ventas = ventas ??
                throw new ArgumentNullException(nameof(ventas));
        }

        public Reversa Anular(
            string codigo,
            string motivo,
            string nombreAutoriza,
            Cargo cargo)
        {
            // 1. Validar los datos ingresados.

            codigo = Validador.Codigo(
                codigo, "código de operación");

            motivo = Validador.Texto(
                motivo,
                "el motivo de la anulación",
                10,
                200);

            nombreAutoriza = Validador.NombrePersona(
                nombreAutoriza,
                "nombre de quien autoriza");

            // 2. Verificar que se haya seleccionado un cargo.

            if (cargo == null)
                throw new ArgumentException(
                    "Seleccione el cargo de quien autoriza.");

            // 3. Verificar que el cargo tenga autorización.

            if (!cargo.PuedeAutorizarAnulaciones)
            {
                string permitidos = string.Join(
                    ", ",
                    Catalogos.Cargos
                        .Where(c => c.PuedeAutorizarAnulaciones)
                        .Select(c => c.Nombre));

                throw new ArgumentException(
                    "El cargo \"" + cargo.Nombre +
                    "\" no puede autorizar anulaciones.\n" +
                    "Cargos autorizados: " + permitidos + ".");
            }

            // 4. Buscar la venta que se desea anular.

            Venta venta = ventas.IndicePorCodigo.Buscar(codigo);

            if (venta == null)
                throw new ArgumentException(
                    "No se encontró la operación.");

            // 5. Evitar que una venta sea anulada dos veces.

            if (venta.EstaAnulada)
                throw new ArgumentException(
                    "La operación ya está anulada.");

            // 6. Crear el registro de anulación.

            Reversa anulacion = new Reversa(
                venta.CodigoOperacion,
                motivo,
                nombreAutoriza,
                cargo.Nombre);

            // 7. Cambiar el estado de la venta y guardar el historial.

            venta.MarcarAnulada();
            Historial.Apilar(anulacion);

            return anulacion;
        }
    }
}