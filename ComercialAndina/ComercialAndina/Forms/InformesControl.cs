using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ComercialAndina.ComercialAndina.Reportes;
using ComercialAndina.ComercialAndina.Servicios;

namespace ComercialAndina.ComercialAndina.Forms
{
    public sealed class InformesControl : UserControl, IActualizable
    {
        private readonly GestorComercial gestor;

        private readonly ComboBox cmbPeriodo = new ComboBox();
        private readonly Label lblDesde = new Label();
        private readonly Label lblHasta = new Label();
        private readonly DateTimePicker dtpDesde = new DateTimePicker();
        private readonly DateTimePicker dtpHasta = new DateTimePicker();
        private readonly Label lblTitulo = new Label();
        private readonly DataGridView gridTotales = new DataGridView();
        private readonly DataGridView gridDetalle = new DataGridView();

        private bool cargando = true;

        public InformesControl(GestorComercial gestor)
        {
            this.gestor = gestor ??
                throw new ArgumentNullException(nameof(gestor));

            var filtros = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 38,
                Padding = new Padding(6, 6, 0, 0)
            };

            cmbPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodo.Width = 110;

            cmbPeriodo.Items.AddRange(new object[]
            {
                "Día",
                "Mes",
                "Año",
                "Rango de fechas"
            });

            cmbPeriodo.SelectedIndexChanged += (s, e) =>
            {
                ConfigurarPicker();
                Actualizar();
            };

            dtpDesde.Width = 130;
            dtpDesde.ValueChanged += (s, e) => Actualizar();

            dtpHasta.Width = 100;
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.ValueChanged += (s, e) => Actualizar();

            filtros.Controls.Add(Etiqueta("Período:"));
            filtros.Controls.Add(cmbPeriodo);
            filtros.Controls.Add(lblDesde);
            filtros.Controls.Add(dtpDesde);
            filtros.Controls.Add(lblHasta);
            filtros.Controls.Add(dtpHasta);

            lblDesde.AutoSize = true;
            lblDesde.Margin = new Padding(10, 5, 0, 0);

            lblHasta.AutoSize = true;
            lblHasta.Margin = new Padding(10, 5, 0, 0);
            lblHasta.Text = "Hasta:";

            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Height = 26;
            lblTitulo.Font = new Font(
                "Segoe UI", 10f, FontStyle.Bold);
            lblTitulo.Padding = new Padding(8, 4, 0, 0);

            ConfigurarGrid(gridTotales);

            gridTotales.Columns.Add("c", "Concepto");
            gridTotales.Columns.Add("n", "Cantidad");
            gridTotales.Columns.Add("m", "Monto (S/)");

            gridTotales.Columns[1].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            gridTotales.Columns[2].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            gridTotales.Columns[0].FillWeight = 200;

            ConfigurarGrid(gridDetalle);

            gridDetalle.Columns.Add("f", "Fecha");
            gridDetalle.Columns.Add("t", "Tipo");
            gridDetalle.Columns.Add("c", "Código");
            gridDetalle.Columns.Add("d", "Descripción");
            gridDetalle.Columns.Add("m", "Monto (S/)");

            gridDetalle.Columns[3].FillWeight = 250;

            gridDetalle.Columns[4].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                Size = new Size(700, 480)
            };

            split.SplitterDistance = 200;

            gridTotales.Dock = DockStyle.Fill;
            gridDetalle.Dock = DockStyle.Fill;

            split.Panel1.Controls.Add(gridTotales);
            split.Panel2.Controls.Add(gridDetalle);

            Controls.Add(split);
            Controls.Add(lblTitulo);
            Controls.Add(filtros);

            cmbPeriodo.SelectedIndex = 1;

            ConfigurarPicker();

            cargando = false;

            Actualizar();
        }

        private static Label Etiqueta(string texto)
        {
            return new Label
            {
                Text = texto,
                AutoSize = true,
                Margin = new Padding(0, 5, 0, 0)
            };
        }

        private static void ConfigurarGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.BackgroundColor = Color.White;
        }

        private void ConfigurarPicker()
        {
            bool antes = cargando;
            cargando = true;

            dtpDesde.ShowUpDown = false;

            lblHasta.Visible = false;
            dtpHasta.Visible = false;

            switch (cmbPeriodo.SelectedIndex)
            {
                case 0:
                    lblDesde.Text = "Fecha:";
                    dtpDesde.Format = DateTimePickerFormat.Short;
                    break;

                case 1:
                    lblDesde.Text = "Mes:";
                    dtpDesde.Format = DateTimePickerFormat.Custom;
                    dtpDesde.CustomFormat = "MMMM yyyy";
                    dtpDesde.ShowUpDown = true;
                    break;

                case 2:
                    lblDesde.Text = "Año:";
                    dtpDesde.Format = DateTimePickerFormat.Custom;
                    dtpDesde.CustomFormat = "yyyy";
                    dtpDesde.ShowUpDown = true;
                    break;

                default:
                    lblDesde.Text = "Desde:";
                    dtpDesde.Format = DateTimePickerFormat.Short;

                    lblHasta.Visible = true;
                    dtpHasta.Visible = true;
                    break;
            }

            cargando = antes;
        }

        public void Actualizar()
        {
            if (cargando)
                return;

            Periodo periodo;

            try
            {
                periodo = Periodo.Crear(
                    (TipoPeriodo)cmbPeriodo.SelectedIndex,
                    dtpDesde.Value,
                    dtpHasta.Value
                );
            }
            catch (ArgumentException ex)
            {
                lblTitulo.Text = ex.Message;
                lblTitulo.ForeColor = Color.Firebrick;

                gridTotales.Rows.Clear();
                gridDetalle.Rows.Clear();

                return;
            }

            lblTitulo.ForeColor = Color.Black;

            ResumenPeriodo r = gestor.Reportes.Generar(periodo);

            lblTitulo.Text = "Informe — " + periodo.Descripcion;

            gridTotales.Rows.Clear();

            Fila("Ventas vigentes",
                r.VentasCantidad.ToString(), r.VentasTotal, true);

            Fila("   Unidades vendidas",
                r.UnidadesVendidas.ToString(), null, false);

            Fila("   Ticket promedio por venta",
                "", r.TicketPromedio, false);

            Fila("   Venta más alta",
                "", r.VentaMayor, false);

            Fila("   Clientes distintos atendidos",
                r.ClientesDistintos.ToString(), null, false);

            Fila("Ventas anuladas (no suman al total)",
                r.AnuladasCantidad.ToString(), r.AnuladasTotal, true);

            Fila("Total de gastos",
                r.GastosCantidad.ToString(), r.GastosTotal, true);

            foreach (ItemMonto categoria in r.GastosPorCategoria)
            {
                Fila("   · " + categoria.Nombre,
                    categoria.Cantidad.ToString(),
                    categoria.Monto,
                    false);
            }

            Fila("UTILIDAD (ventas − gastos)",
                "", r.Utilidad, true);

            Fila("Solicitudes registradas",
                r.SolicitudesRegistradas.ToString(), null, true);

            Fila("   Atendidas",
                r.SolicitudesAtendidas.ToString(), null, false);

            Fila("   Pendientes",
                r.SolicitudesPendientes.ToString(), null, false);

            // Resaltar la fila de utilidad.
            int indiceUtilidad = gridTotales.Rows.Count - 4;

            if (indiceUtilidad >= 0)
            {
                gridTotales.Rows[indiceUtilidad]
                    .DefaultCellStyle.ForeColor =
                    r.Utilidad < 0 ? Color.Firebrick : Color.DarkGreen;
            }

            gridDetalle.Rows.Clear();

            foreach (Movimiento movimiento in r.Movimientos)
            {
                int indice = gridDetalle.Rows.Add(
                    movimiento.Fecha.ToString("dd/MM/yyyy"),
                    movimiento.Tipo,
                    movimiento.Codigo,
                    movimiento.Descripcion,
                    Monto(movimiento.Monto)
                );

                if (movimiento.Tipo == "Gasto")
                {
                    gridDetalle.Rows[indice]
                        .DefaultCellStyle.ForeColor = Color.Firebrick;
                }

                if (movimiento.Tipo == "Anulada")
                {
                    gridDetalle.Rows[indice]
                        .DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }

        private static string Monto(decimal monto)
        {
            return monto.ToString(
                "N2",
                new CultureInfo("es-PE")
            );
        }

        private void Fila(
            string concepto,
            string cantidad,
            decimal? monto,
            bool negrita)
        {
            int indice = gridTotales.Rows.Add(
                concepto,
                cantidad,
                monto.HasValue ? Monto(monto.Value) : ""
            );

            if (negrita)
            {
                gridTotales.Rows[indice].DefaultCellStyle.Font =
                    new Font(gridTotales.Font, FontStyle.Bold);
            }
        }
    }
}