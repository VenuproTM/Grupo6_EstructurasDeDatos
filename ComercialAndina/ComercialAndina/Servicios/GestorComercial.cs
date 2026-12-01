using System;
using System.Collections.Generic;
using ComercialAndina.ComercialAndina.Estructuras;
using ComercialAndina.ComercialAndina.Maestros;
using ComercialAndina.ComercialAndina.Models;
using ComercialAndina.ComercialAndina.Procesos;
using ComercialAndina.ComercialAndina.Reportes;

namespace ComercialAndina.ComercialAndina.Servicios
{
    /// <summary>
    /// Fachada principal del sistema comercial.
    /// Conecta la interfaz gráfica con los maestros,
    /// procesos y servicios de reportes.
    /// </summary>
    public sealed class GestorComercial
    {
        private readonly ProcesoVentas procesoVentas;
        private readonly ProcesoSolicitudes procesoSolicitudes;
        private readonly ProcesoAnulaciones procesoAnulaciones;
        private readonly ProcesoGastos procesoGastos;

        // ---- Datos maestros ----

        public MaestroClientes Clientes { get; }

        // ---- Estructuras y procesos ----

        public ListaEnlazadaVentas Ventas
        {
            get { return procesoVentas.Ventas; }
        }

        public ArbolBinarioBusqueda IndicePorCodigo
        {
            get { return procesoVentas.IndicePorCodigo; }
        }

        public ColaSolicitudes Solicitudes
        {
            get { return procesoSolicitudes.Cola; }
        }

        public PilaReversas Reversas
        {
            get { return procesoAnulaciones.Historial; }
        }

        public ProcesoGastos Gastos
        {
            get { return procesoGastos; }
        }

        // ---- Historial de solicitudes atendidas ----

        public IReadOnlyList<Solicitud> SolicitudesAtendidas
        {
            get { return procesoSolicitudes.ObtenerAtendidas(); }
        }

        // ---- Servicio de reportes ----

        public ServicioReportes Reportes { get; }

        // ---- Constructor principal ----

        public GestorComercial()
        {
            Clientes = new MaestroClientes();

            procesoVentas = new ProcesoVentas(Clientes);

            procesoSolicitudes =
                new ProcesoSolicitudes(procesoVentas);

            procesoAnulaciones =
                new ProcesoAnulaciones(procesoVentas);

            procesoGastos = new ProcesoGastos();

            // Se envía el proceso completo para que los informes
            // puedan consultar solicitudes pendientes y atendidas.
            Reportes = new ServicioReportes(
                procesoVentas,
                procesoGastos,
                procesoSolicitudes);
        }

        // ---- Registro de ventas ----

        public Venta RegistrarVenta(
            string codigo,
            TipoDocumento tipoDocumento,
            string numeroDocumento,
            string nombreCliente,
            string productos,
            int cantidad,
            decimal precio,
            DateTime fecha)
        {
            return procesoVentas.Registrar(
                codigo,
                tipoDocumento,
                numeroDocumento,
                nombreCliente,
                productos,
                cantidad,
                precio,
                fecha);
        }

        // ---- Registro de solicitudes ----

        public Solicitud RegistrarSolicitud(
            string codigo,
            TipoDocumento tipoDocumento,
            string numeroDocumento,
            string tipo,
            string detalle)
        {
            return procesoSolicitudes.Registrar(
                codigo,
                tipoDocumento,
                numeroDocumento,
                tipo,
                detalle);
        }

        // ---- Atención de solicitudes ----

        public Solicitud AtenderSiguienteSolicitud()
        {
            return procesoSolicitudes.AtenderSiguiente();
        }

        // ---- Anulación de ventas ----

        public Reversa AnularVenta(
            string codigo,
            string motivo,
            string nombreAutoriza,
            Cargo cargo)
        {
            return procesoAnulaciones.Anular(
                codigo,
                motivo,
                nombreAutoriza,
                cargo);
        }

        // ---- Registro de gastos ----

        public Gasto RegistrarGasto(
            DateTime fecha,
            string categoria,
            string descripcion,
            decimal monto)
        {
            return procesoGastos.Registrar(
                fecha,
                categoria,
                descripcion,
                monto);
        }
    }
}
