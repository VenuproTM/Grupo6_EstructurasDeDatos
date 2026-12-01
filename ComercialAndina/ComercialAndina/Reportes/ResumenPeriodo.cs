using System;
using System.Collections.Generic;

namespace ComercialAndina.ComercialAndina.Reportes
{
    /// <summary>
    /// Representa un movimiento comercial:
    /// venta, anulación o gasto.
    /// </summary>
    public sealed class Movimiento
    {
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }
    }

    /// <summary>
    /// Representa un importe agrupado por nombre,
    /// categoría o producto.
    /// </summary>
    public sealed class ItemMonto
    {
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal Monto { get; set; }
    }

    /// <summary>
    /// Representa los resultados de un mes
    /// para el dashboard.
    /// </summary>
    public sealed class PuntoMensual
    {
        public string Etiqueta { get; set; }
        public decimal Ventas { get; set; }
        public decimal Gastos { get; set; }
    }

    /// <summary>
    /// Contiene los totales calculados de un periodo.
    /// No modifica los datos originales.
    /// </summary>
    public sealed class ResumenPeriodo
    {
        public Periodo Periodo { get; set; }

        // Indicadores de ventas.

        public int VentasCantidad { get; set; }
        public decimal VentasTotal { get; set; }
        public int UnidadesVendidas { get; set; }
        public decimal TicketPromedio { get; set; }
        public decimal VentaMayor { get; set; }
        public int ClientesDistintos { get; set; }

        // Indicadores de anulaciones.

        public int AnuladasCantidad { get; set; }
        public decimal AnuladasTotal { get; set; }

        // Indicadores de gastos.

        public int GastosCantidad { get; set; }
        public decimal GastosTotal { get; set; }

        // Utilidad = ventas vigentes - gastos.

        public decimal Utilidad
        {
            get { return VentasTotal - GastosTotal; }
        }

        // Indicadores de solicitudes.

        public int SolicitudesRegistradas { get; set; }
        public int SolicitudesAtendidas { get; set; }
        public int SolicitudesPendientes { get; set; }

        // Agrupaciones para tablas y gráficos.

        public List<ItemMonto> GastosPorCategoria { get; set; } =
            new List<ItemMonto>();

        public List<ItemMonto> VentasPorProducto { get; set; } =
            new List<ItemMonto>();

        public List<Movimiento> Movimientos { get; set; } =
            new List<Movimiento>();
    }
}