using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ComercialAndina.ComercialAndina.Reportes;
using ComercialAndina.ComercialAndina.Servicios;

namespace ComercialAndina.ComercialAndina.Forms
{
    /// <summary>
    /// Dashboard: indicadores del mes actual y gráficos estadísticos.
    /// Obtiene la información mediante el servicio de reportes.
    /// </summary>
    public sealed class DashboardControl : UserControl, IActualizable
    {
        private readonly GestorComercial gestor;

        private readonly Label kVentas = new Label();
        private readonly Label kGastos = new Label();
        private readonly Label kUtilidad = new Label();
        private readonly Label kAnuladas = new Label();
        private readonly Label kPendientes = new Label();

        private readonly Chart chMensual;
        private readonly Chart chGastos;
        private readonly Chart chProductos;

        private static readonly CultureInfo CulturaPeru =
            new CultureInfo("es-PE");

        public DashboardControl(GestorComercial gestor)
        {
            this.gestor = gestor ??
                throw new ArgumentNullException(nameof(gestor));

            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(5)
            };

            tabla.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            tabla.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            tabla.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 75));

            tabla.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            tabla.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            // Indicadores principales.
            var kpis = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true
            };

            kpis.Controls.Add(Tarjeta("Ventas del mes", kVentas));
            kpis.Controls.Add(Tarjeta("Gastos del mes", kGastos));
            kpis.Controls.Add(Tarjeta("Utilidad del mes", kUtilidad));
            kpis.Controls.Add(Tarjeta("Ventas anuladas", kAnuladas));
            kpis.Controls.Add(Tarjeta("Solicitudes pendientes", kPendientes));

            tabla.Controls.Add(kpis, 0, 0);
            tabla.SetColumnSpan(kpis, 2);

            // Gráfico de ventas y gastos mensuales.
            chMensual = CrearChart(
                "Ventas vs gastos (últimos 6 meses)",
                SeriesChartType.Column,
                "Ventas",
                "Gastos"
            );

            chMensual.Series["Ventas"].Color = Color.SteelBlue;
            chMensual.Series["Gastos"].Color = Color.IndianRed;

            tabla.Controls.Add(chMensual, 0, 1);
            tabla.SetColumnSpan(chMensual, 2);

            // Gráfico de gastos por categoría.
            chGastos = CrearChart(
                "Gastos por categoría (mes)",
                SeriesChartType.Pie,
                "Gastos"
            );

            // Gráfico de productos más vendidos.
            chProductos = CrearChart(
                "Top 5 productos por venta (mes)",
                SeriesChartType.Bar,
                "Ventas"
            );

            chProductos.Legends[0].Enabled = false;

            tabla.Controls.Add(chGastos, 0, 2);
            tabla.Controls.Add(chProductos, 1, 2);

            Controls.Add(tabla);

            Actualizar();
        }

        private static Panel Tarjeta(string titulo, Label valor)
        {
            var panel = new Panel
            {
                Width = 136,
                Height = 60,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(3)
            };

            var etiqueta = new Label
            {
                Text = titulo,
                Dock = DockStyle.Top,
                Height = 20,
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            valor.Dock = DockStyle.Fill;
            valor.TextAlign = ContentAlignment.MiddleCenter;
            valor.Font = new Font(
                "Segoe UI", 11f, FontStyle.Bold);

            panel.Controls.Add(valor);
            panel.Controls.Add(etiqueta);

            return panel;
        }

        private static Chart CrearChart(
            string titulo,
            SeriesChartType tipo,
            params string[] nombresSeries)
        {
            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            var area = new ChartArea("area");

            area.AxisX.MajorGrid.Enabled = false;

            chart.ChartAreas.Add(area);

            chart.Titles.Add(
                new Title(
                    titulo,
                    Docking.Top,
                    new Font("Segoe UI", 9f, FontStyle.Bold),
                    Color.Black
                )
            );

            chart.Legends.Add(
                new Legend("leyenda")
                {
                    Docking = Docking.Bottom
                }
            );

            foreach (string nombre in nombresSeries)
            {
                chart.Series.Add(
                    new Series(nombre)
                    {
                        ChartType = tipo,
                        ChartArea = "area",
                        Legend = "leyenda"
                    }
                );
            }

            return chart;
        }

        private static string Soles(decimal monto)
        {
            return "S/ " + monto.ToString("N2", CulturaPeru);
        }

        public void Actualizar()
        {
            DateTime hoy = DateTime.Today;

            // Obtener el resumen del mes actual.
            ResumenPeriodo mes = gestor.Reportes.Generar(
                Periodo.Crear(TipoPeriodo.Mes, hoy, hoy)
            );

            // Actualizar indicadores.
            kVentas.Text = Soles(mes.VentasTotal);
            kGastos.Text = Soles(mes.GastosTotal);
            kUtilidad.Text = Soles(mes.Utilidad);

            kUtilidad.ForeColor =
                mes.Utilidad < 0
                    ? Color.Firebrick
                    : Color.DarkGreen;

            kAnuladas.Text =
                mes.AnuladasCantidad.ToString();

            kPendientes.Text =
                gestor.Solicitudes.Cantidad.ToString();

            // Actualizar gráfico de ventas y gastos.
            foreach (Series serie in chMensual.Series)
                serie.Points.Clear();

            foreach (PuntoMensual punto in
                gestor.Reportes.UltimosMeses(6, hoy))
            {
                chMensual.Series["Ventas"].Points.AddXY(
                    punto.Etiqueta,
                    punto.Ventas
                );

                chMensual.Series["Gastos"].Points.AddXY(
                    punto.Etiqueta,
                    punto.Gastos
                );
            }

            // Actualizar gráfico de gastos por categoría.
            chGastos.Series[0].Points.Clear();

            foreach (ItemMonto item in mes.GastosPorCategoria)
            {
                chGastos.Series[0].Points.AddXY(
                    item.Nombre,
                    item.Monto
                );
            }

            chGastos.Series[0].IsValueShownAsLabel = true;
            chGastos.Series[0].LabelFormat = "N2";
            chGastos.Series[0].LegendText = "#VALX";

            // Actualizar gráfico de los cinco productos principales.
            chProductos.Series[0].Points.Clear();

            foreach (ItemMonto item in
                mes.VentasPorProducto.Take(5).Reverse())
            {
                chProductos.Series[0].Points.AddXY(
                    item.Nombre,
                    item.Monto
                );
            }

            chProductos.Series[0].IsValueShownAsLabel = true;
            chProductos.Series[0].LabelFormat = "N2";
        }
    }
}