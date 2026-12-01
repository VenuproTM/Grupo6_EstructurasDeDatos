using System;
using System.Collections.Generic;
using ComercialAndina.ComercialAndina.Estructuras;
using ComercialAndina.ComercialAndina.Maestros;
using ComercialAndina.ComercialAndina.Models;
using ComercialAndina.ComercialAndina.Validaciones;

namespace ComercialAndina.ComercialAndina.Procesos
{
    /// <summary>
    /// PROCESO: registro y atención de solicitudes.
    /// Utiliza una cola FIFO y conserva el historial de atenciones.
    /// </summary>
    public sealed class ProcesoSolicitudes
    {
        private readonly ProcesoVentas ventas;

        // Historial de solicitudes que ya fueron atendidas.
        private readonly List<Solicitud> atendidas =
            new List<Solicitud>();

        public ColaSolicitudes Cola { get; } =
            new ColaSolicitudes();

        public ProcesoSolicitudes(ProcesoVentas ventas)
        {
            this.ventas = ventas ??
                throw new ArgumentNullException(nameof(ventas));
        }

        public Solicitud Registrar(
            string codigo,
            TipoDocumento tipoDocumento,
            string numeroDocumento,
            string tipo,
            string detalle)
        {
            // 1. Validar el código de operación.

            codigo = Validador.Codigo(
                codigo, "código de operación");

            if (tipoDocumento == null)
                throw new ArgumentException(
                    "Seleccione el tipo de documento.");

            numeroDocumento =
                tipoDocumento.ValidarNumero(numeroDocumento);

            // 2. Validar el tipo de solicitud.

            if (string.IsNullOrWhiteSpace(tipo))
                throw new ArgumentException(
                    "Seleccione el tipo de solicitud.");

            string tipoValido = null;

            foreach (string permitido in Catalogos.TiposSolicitud)
            {
                if (string.Equals(
                    tipo.Trim(),
                    permitido,
                    StringComparison.OrdinalIgnoreCase))
                {
                    tipoValido = permitido;
                    break;
                }
            }

            if (tipoValido == null)
                throw new ArgumentException(
                    "El tipo de solicitud no es válido.");

            // 3. Validar el detalle.

            detalle = Validador.Texto(
                detalle,
                "el detalle de la solicitud",
                5,
                200);

            // 4. Verificar que exista la venta.

            Venta venta = ventas.IndicePorCodigo.Buscar(codigo);

            if (venta == null)
                throw new ArgumentException(
                    "No existe una venta registrada con ese código.");

            if (venta.EstaAnulada)
                throw new ArgumentException(
                    "La venta está anulada; no admite solicitudes.");

            // 5. Verificar que el documento corresponda al cliente.

            if (!string.Equals(
            venta.Cliente.Tipo.Codigo,
                tipoDocumento.Codigo,
                StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(
                venta.Cliente.NumeroDocumento,
                numeroDocumento,
                StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "El documento ingresado no coincide con el cliente de la venta.");
            }

            // 6. Evitar solicitudes duplicadas pendientes.

            foreach (Solicitud pendiente in Cola.ObtenerPendientes())
            {
                if (string.Equals(
                    pendiente.CodigoOperacion,
                    codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Ya existe una solicitud pendiente con ese código.");
                }
            }

            // 7. Crear y registrar la solicitud.

            Solicitud solicitud = new Solicitud(
                codigo,
                venta.Cliente.Identificador,
                tipoValido,
                detalle);

            Cola.Encolar(solicitud);

            return solicitud;
        }

        // Atiende la siguiente solicitud respetando el orden FIFO.
        public Solicitud AtenderSiguiente()
        {
            Solicitud solicitud = Cola.AtenderSiguiente();

            if (solicitud != null)
            {
                solicitud.MarcarAtendida();
                atendidas.Add(solicitud);
            }

            return solicitud;
        }

        // Devuelve el historial de solicitudes atendidas.
        public IReadOnlyList<Solicitud> ObtenerAtendidas()
        {
            return atendidas.AsReadOnly();
        }
    }
}
