using System;
using System.Drawing;
using System.Linq;
using System.Globalization;
using System.Windows.Forms;
using ComercialAndina.ComercialAndina.Maestros;
using ComercialAndina.ComercialAndina.Servicios;

namespace ComercialAndina.ComercialAndina.Forms
{
    public sealed class GastosControl : UserControl, IActualizable
    {
        private readonly GestorComercial gestor;

        private readonly DateTimePicker dtpFecha = new DateTimePicker();
        private readonly ComboBox cmbCategoria = new ComboBox();
        private readonly TextBox txtDescripcion = new TextBox();
        private readonly NumericUpDown nudMonto = new NumericUpDown();
        private readonly ListBox lstGastos = new ListBox();
        private readonly Label lblTotal = new Label();

        public GastosControl(GestorComercial gestor)
        {
            this.gestor = gestor ??
                throw new ArgumentNullException(nameof(gestor));

            var titulo = new Label
            {
                Text = "REGISTRO DE GASTOS",
                AutoSize = true,
                Location = new Point(166, 29),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            Controls.Add(titulo);

            AgregarFila("Fecha del gasto", 60, dtpFecha);
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.MaxDate = DateTime.Today;

            AgregarFila("Categoría", 95, cmbCategoria);
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;

            foreach (string categoria in Catalogos.CategoriasGasto)
                cmbCategoria.Items.Add(categoria);

            AgregarFila("Descripción", 130, txtDescripcion);
            txtDescripcion.MaxLength = 150;

            AgregarFila("Monto (S/)", 165, nudMonto);
            nudMonto.DecimalPlaces = 2;
            nudMonto.Maximum = 10000000;
            nudMonto.ThousandsSeparator = true;

            var btn = new Button
            {
                Text = "Registrar Gasto",
                Location = new Point(441, 150),
                Size = new Size(110, 38)
            };
            btn.Click += BtnRegistrar_Click;
            Controls.Add(btn);

            Controls.Add(new Label
            {
                Text = "Gastos registrados",
                AutoSize = true,
                Location = new Point(60, 215)
            });

            lstGastos.Location = new Point(63, 235);
            lstGastos.Size = new Size(617, 220);
            lstGastos.HorizontalScrollbar = true;
            Controls.Add(lstGastos);

            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(60, 465);
            lblTotal.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            Controls.Add(lblTotal);

            Actualizar();
        }

        private void AgregarFila(string texto, int y, Control campo)
        {
            Controls.Add(new Label
            {
                Text = texto,
                AutoSize = true,
                Location = new Point(60, y + 3)
            });

            campo.Location = new Point(211, y);
            campo.Width = 200;
            Controls.Add(campo);
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                var gasto = gestor.RegistrarGasto(
                    dtpFecha.Value,
                    cmbCategoria.SelectedItem as string,
                    txtDescripcion.Text,
                    nudMonto.Value
                );

                txtDescripcion.Clear();
                nudMonto.Value = 0;
                cmbCategoria.SelectedIndex = -1;

                Actualizar();

                MessageBox.Show(
                    "Gasto " + gasto.Codigo +
                    " registrado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar el gasto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        public void Actualizar()
        {
            var todos = gestor.Gastos.ObtenerTodos();

            lstGastos.Items.Clear();

            foreach (var gasto in todos)
                lstGastos.Items.Add(gasto.ToString());

            decimal total = todos.Sum(g => g.Monto);

            lblTotal.Text =
                "Total gastos registrados: S/ " +
                total.ToString("N2", new CultureInfo("es-PE"));
        }
    }
}