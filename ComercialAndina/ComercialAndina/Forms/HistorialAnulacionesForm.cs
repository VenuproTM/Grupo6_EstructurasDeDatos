
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ComercialAndina.ComercialAndina.Models;

namespace ComercialAndina.ComercialAndina.Forms
{
    public sealed class HistorialAnulacionesForm : Form
    {
        private readonly DataGridView dgvHistorial =
            new DataGridView();

        private readonly Label lblTitulo =
            new Label();

        private readonly Button btnCerrar =
            new Button();

        public HistorialAnulacionesForm(
            IEnumerable<Reversa> historial)
        {
            if (historial == null)
                throw new ArgumentNullException(nameof(historial));

            ConfigurarVentana();
            ConfigurarControles();
            CargarHistorial(historial);
        }

        private void ConfigurarVentana()
        {
            Text = "Historial de anulaciones";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1000, 500);
            MinimumSize = new Size(750, 350);
            Font = new Font("Segoe UI", 9);
        }

        private void ConfigurarControles()
        {
            lblTitulo.Text = "HISTORIAL COMPLETO DE ANULACIONES";
            lblTitulo.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;

            dgvHistorial.Location = new Point(20, 55);
            dgvHistorial.Size = new Size(940, 330);
            dgvHistorial.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvHistorial.ReadOnly = true;
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AllowUserToResizeRows = false;
            dgvHistorial.MultiSelect = false;
            dgvHistorial.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.BackgroundColor = Color.White;
            dgvHistorial.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
            dgvHistorial.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvHistorial.Columns.Add(
                "Codigo", "Código de operación");

            dgvHistorial.Columns.Add(
                "Motivo", "Motivo de anulación");

            dgvHistorial.Columns.Add(
                "Supervisor", "Autorizado por");

            dgvHistorial.Columns.Add(
                "Cargo", "Cargo");

            dgvHistorial.Columns.Add(
                "Fecha", "Fecha de autorización");

            dgvHistorial.Columns["Codigo"].FillWeight = 80;
            dgvHistorial.Columns["Motivo"].FillWeight = 150;
            dgvHistorial.Columns["Supervisor"].FillWeight = 100;
            dgvHistorial.Columns["Cargo"].FillWeight = 100;
            dgvHistorial.Columns["Fecha"].FillWeight = 100;

            btnCerrar.Text = "Cerrar";
            btnCerrar.Size = new Size(100, 32);
            btnCerrar.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.Location = new Point(860, 400);
            btnCerrar.Click += (sender, e) => Close();

            Controls.Add(lblTitulo);
            Controls.Add(dgvHistorial);
            Controls.Add(btnCerrar);
        }

        private void CargarHistorial(
            IEnumerable<Reversa> historial)
        {
            foreach (Reversa reversa in historial)
            {
                dgvHistorial.Rows.Add(
                    reversa.CodigoOperacion,
                    reversa.Motivo,
                    reversa.Supervisor,
                    reversa.Cargo,
                    reversa.FechaAutorizacion.ToString(
                        "dd/MM/yyyy HH:mm"));
            }
        }
    }
}
