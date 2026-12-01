using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ComercialAndina.ComercialAndina.Models;
using ComercialAndina.ComercialAndina.Procesos;

namespace ComercialAndina.ComercialAndina.Reportes
{
    /// <summary>
    /// REPORTES: consulta la información de los procesos
    /// sin modificar los datos registrados.
    /// </summary>
    public sealed class ServicioReportes
    {
        private static readonly CultureInfo Cultura =
            new CultureInfo("es-PE");

        private readonly ProcesoVentas ventas;
        private readonly ProcesoGastos gastos;
        private readonly ProcesoSolicitudes solicitudes;

        public ServicioReportes(
            ProcesoVentas ventas,
            ProcesoGastos gastos,
            ProcesoSolicitudes solicitudes)
        {
            this.ventas = ventas ??
                throw new ArgumentNullException(nameof(ventas));

            this.gastos = gastos ??
                throw new ArgumentNullException(nameof(gastos));

            this.solicitudes = solicitudes ??
                throw new ArgumentNullException(nameof(solicitudes));
        }

        public ResumenPeriodo Generar(Periodo periodo)
        {
            if (periodo == null)
                throw new ArgumentNullException(nameof(periodo));

            var resumen = new ResumenPeriodo
            {
                Periodo = periodo
            };

            // 1. Obtener las ventas del periodo.

            List<Venta> delPeriodo = ventas.Ventas.ObtenerTodas()
                .Where(v => periodo.Contiene(v.Fecha))
                .ToList();

            List<Venta> vigentes = delPeriodo
                .Where(v => !v.EstaAnulada)
                .ToList();

            List<Venta> anuladas = delPeriodo
                .Where(v => v.EstaAnulada)
                .ToList();

            // 2. Calcular indicadores de ventas.

            resumen.VentasCantidad = vigentes.Count;
            resumen.VentasTotal = vigentes.Sum(v => v.Total);
            resumen.UnidadesVendidas = vigentes.Sum(v => v.Cantidad);

            resumen.TicketPromedio = vigentes.Count == 0
                ? 0m
                : resumen.VentasTotal / vigentes.Count;

            resumen.VentaMayor = vigentes.Count == 0
                ? 0m
                : vigentes.Max(v => v.Total);

            resumen.ClientesDistintos = vigentes
                .Select(v => v.Cliente.Identificador)
                .Distinct()
                .Count();

            resumen.AnuladasCantidad = anuladas.Count;
            resumen.AnuladasTotal = anuladas.Sum(v => v.Total);

            // 3. Obtener y calcular los gastos del periodo.

            List<Gasto> gastosPeriodo = gastos.ObtenerTodos()
                .Where(g => periodo.Contiene(g.Fecha))
                .ToList();

            resumen.GastosCantidad = gastosPeriodo.Count;
            resumen.GastosTotal = gastosPeriodo.Sum(g => g.Monto);

            resumen.GastosPorCategoria = gastosPeriodo
                .GroupBy(g => g.Categoria)
                .Select(g => new ItemMonto
                {
                    Nombre = g.Key,
                    Cantidad = g.Count(),
                    Monto = g.Sum(x => x.Monto)
                })
                .OrderByDescending(i => i.Monto)
                .ToList();

            // 4. Agrupar las ventas por producto.

            resumen.VentasPorProducto = vigentes
                .GroupBy(v => v.Productos.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new ItemMonto
                {
                    Nombre = g.First().Productos,
                    Cantidad = g.Sum(x => x.Cantidad),
                    Monto = g.Sum(x => x.Total)
                })
                .OrderByDescending(i => i.Monto)
                .ToList();

            // 5. Consultar solicitudes pendientes y atendidas.

            var pendientes = solicitudes.Cola.ObtenerPendientes()
                .Where(s => periodo.Contiene(s.FechaRecepcion))
                .ToList();

            var atendidas = solicitudes.ObtenerAtendidas()
                .Where(s => periodo.Contiene(s.FechaRecepcion))
                .ToList();

            resumen.SolicitudesPendientes = pendientes.Count;
            resumen.SolicitudesAtendidas = atendidas.Count;

            resumen.SolicitudesRegistradas =
                pendientes.Count + atendidas.Count;

            // 6. Registrar movimientos de ventas.

            foreach (Venta v in delPeriodo)
            {
                resumen.Movimientos.Add(new Movimiento
                {
                    Fecha = v.Fecha,
                    Tipo = v.EstaAnulada ? "Anulada" : "Venta",
                    Codigo = v.CodigoOperacion,
                    Descripcion = v.Cliente.Nombre + " - " +
                                  v.Productos + " (x" +
                                  v.Cantidad + ")",
                    Monto = v.Total
                });
            }

            // 7. Registrar movimientos de gastos.

            foreach (Gasto g in gastosPeriodo)
            {
                resumen.Movimientos.Add(new Movimiento
                {
                    Fecha = g.Fecha,
                    Tipo = "Gasto",
                    Codigo = g.Codigo,
                    Descripcion = g.Categoria + " - " +
                                  g.Descripcion,
                    Monto = g.Monto
                });
            }

            // 8. Ordenar los movimientos cronológicamente.

            resumen.Movimientos = resumen.Movimientos
                .OrderBy(m => m.Fecha)
                .ThenBy(m => m.Codigo)
                .ToList();

            return resumen;
        }

        /// <summary>
        /// Obtiene las ventas y gastos de los últimos N meses
        /// para mostrarlos en el dashboard.
        /// </summary>
        public List<PuntoMensual> UltimosMeses(
            int cantidad,
            DateTime hasta)
        {
            if (cantidad < 1)
                throw new ArgumentOutOfRangeException(
                    nameof(cantidad),
                    "La cantidad de meses debe ser mayor que cero.");

            var puntos = new List<PuntoMensual>();

            for (int i = cantidad - 1; i >= 0; i--)
            {
                DateTime mes = new DateTime(
                    hasta.Year,
                    hasta.Month,
                    1).AddMonths(-i);

                ResumenPeriodo r = Generar(
                    Periodo.Crear(
                        TipoPeriodo.Mes,
                        mes,
                        mes));

                puntos.Add(new PuntoMensual
                {
                    Etiqueta = mes.ToString("MMM yy", Cultura),
                    Ventas = r.VentasTotal,
                    Gastos = r.GastosTotal
                });
            }

            return puntos;
        }
    }
}