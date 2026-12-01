using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ComercialAndina.ComercialAndina.Servicios;

namespace ComercialAndina.ComercialAndina.Forms
{
    /// <summary>
    /// Consulta de la data maestra de clientes.
    /// Módulo de solo lectura.
    /// </summary>
    public sealed class MaestrosControl : UserControl, IActualizable
    {
        private readonly GestorComercial gestor;

        private readonly DataGridView grid = new DataGridView();
        private readonly Label lblCantidad = new Label();

        private static readonly CultureInfo CulturaPeru =
            new CultureInfo("es-PE");

        public MaestrosControl(GestorComercial gestor)
        {
            this.gestor = gestor ??
                throw new ArgumentNullException(nameof(gestor));

            lblCantidad.Dock = DockStyle.Top;
            lblCantidad.Height = 30;
            lblCantidad.TextAlign = ContentAlignment.MiddleLeft;
            lblCantidad.Padding = new Padding(8, 0, 0, 0);
            lblCantidad.Font = new Font(
                "Segoe UI", 9f, FontStyle.Bold);

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;
            grid.BackgroundColor = Color.White;

            grid.Columns.Add("tipo", "Tipo de documento");
            grid.Columns.Add("num", "N° de documento");
            grid.Columns.Add("nombre", "Nombre");
            grid.Columns.Add("alta", "Fecha de alta");

            Controls.Add(grid);
            Controls.Add(lblCantidad);

            Actualizar();
        }

        public void Actualizar()
        {
            grid.Rows.Clear();

            var clientes = gestor.Clientes.ObtenerTodos();

            foreach (var cliente in clientes)
            {
                grid.Rows.Add(
                    cliente.Tipo.Nombre,
                    cliente.NumeroDocumento,
                    cliente.Nombre,
                    cliente.FechaAlta.ToString(
                        "dd/MM/yyyy HH:mm",
                        CulturaPeru
                    )
                );
            }

            lblCantidad.Text =
                "Clientes registrados (data maestra): " +
                clientes.Count;
        }
    }
}