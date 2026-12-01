using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ComercialAndina.ComercialAndina.Forms;
using ComercialAndina.ComercialAndina.Maestros;
using ComercialAndina.ComercialAndina.Servicios;
using ComercialAndina.ComercialAndina.Validaciones;
using System.Globalization;

namespace ComercialAndina
{
    public partial class Form1 : Form
    {
        private readonly GestorComercial gestor = new GestorComercial();
        private bool generandoCodigo = false;

        public Form1()
        {
            InitializeComponent();

            txtCodigoVenta.ReadOnly = true;

            CargarDesplegables();
            AgregarPestanasNuevas();

            tabPrincipal.SelectedIndexChanged +=
                tabPrincipal_SelectedIndexChanged;

            txtCodigoVenta_TextChanged(null, EventArgs.Empty);
        }

        // ---------- DESPLEGABLES ----------

        private void CargarDesplegables()
        {
            DocumentoUI.LlenarTipos(cmbTipoDocVenta);
            DocumentoUI.LlenarTipos(cmbTipoDocSolicitud);

            DocumentoUI.SoloDigitos(txtNumDocVenta);
            DocumentoUI.SoloDigitos(txtNumDocSolicitud);

            cmbTipoSolicitud.Items.Clear();

            foreach (string tipo in Catalogos.TiposSolicitud)
                cmbTipoSolicitud.Items.Add(tipo);

            cmbCargoSupervisor.Items.Clear();

            foreach (Cargo cargo in Catalogos.Cargos)
                cmbCargoSupervisor.Items.Add(cargo);
        }

        // ---------- PESTAÑAS NUEVAS ----------

        private void AgregarPestanasNuevas()
        {
            AgregarPestana("Gastos", new GastosControl(gestor));
            AgregarPestana("Informes", new InformesControl(gestor));
            AgregarPestana("Dashboard", new DashboardControl(gestor));
            AgregarPestana("Datos Maestros", new MaestrosControl(gestor));
        }

        private void AgregarPestana(string titulo, Control control)
        {
            control.Dock = DockStyle.Fill;

            TabPage pagina = new TabPage(titulo);
            pagina.UseVisualStyleBackColor = true;
            pagina.Controls.Add(control);

            tabPrincipal.TabPages.Add(pagina);
        }

        private void tabPrincipal_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (tabPrincipal.SelectedTab == null)
                return;

            IActualizable actualizable =
                tabPrincipal.SelectedTab.Controls
                    .OfType<IActualizable>()
                    .FirstOrDefault();

            if (actualizable != null)
                actualizable.Actualizar();
        }

        // ---------- EVENTOS AUXILIARES ----------

        private void Form1_Load(object sender, EventArgs e) { }

        private void tabPage2_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void nudPrecio_ValueChanged(object sender, EventArgs e) { }

        // ---------- TIPO DE DOCUMENTO ----------

        private void cmbTipoDocVenta_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            DocumentoUI.AplicarTipo(
                cmbTipoDocVenta,
                txtNumDocVenta,
                lblNumDocVenta);
        }

        private void cmbTipoDocSolicitud_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            DocumentoUI.AplicarTipo(
                cmbTipoDocSolicitud,
                txtNumDocSolicitud,
                lblNumDocSolicitud);
        }

        // ---------- ACTUALIZAR LISTAS ----------

        private void RefrescarListaVentas()
        {
            lstVentas.Items.Clear();

            foreach (var venta in gestor.Ventas.ObtenerTodas())
                lstVentas.Items.Add(venta.ToString());
        }

        private void RefrescarListaSolicitudes()
        {
            lstSolicitudes.Items.Clear();

            foreach (var solicitud in gestor.Solicitudes.ObtenerPendientes())
            {
                lstSolicitudes.Items.Add(
                    solicitud.CodigoOperacion +
                    " | Cliente: " + solicitud.IdentificadorCliente +
                    " | Tipo: " + solicitud.Tipo +
                    " | Detalle: " + solicitud.Detalle);
            }
        }

        private void RefrescarListaAnulaciones()
        {
            lstReversas.Items.Clear();

            var historial = gestor.Reversas.ObtenerHistorial();

            lstReversas.Items.Add(
                "Total de anulaciones: " + historial.Count);

            foreach (var reversa in historial)
            {
                lstReversas.Items.Add(reversa.ToString());
            }
        }

        private void Aviso(
            string mensaje,
            string titulo,
            MessageBoxIcon icono)
        {
            MessageBox.Show(
                mensaje,
                titulo,
                MessageBoxButtons.OK,
                icono);
        }

        // ---------- REGISTRAR VENTAS ----------

        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            try
            {
                var venta = gestor.RegistrarVenta(
                    txtCodigoVenta.Text,
                    cmbTipoDocVenta.SelectedItem as TipoDocumento,
                    txtNumDocVenta.Text,
                    txtNombreClienteVenta.Text,
                    txtProductos.Text,
                    (int)nudCantidad.Value,
                    nudPrecio.Value,
                    dtpFechaVenta.Value);

                RefrescarListaVentas();

                Aviso(
                    "Venta registrada correctamente.\nTotal: S/ " +
                    venta.Total.ToString("N2"),
                    "Registro exitoso",
                    MessageBoxIcon.Information);

                GenerarCodigoVenta();
                txtNumDocVenta.Clear();
                txtNombreClienteVenta.Clear();
                txtProductos.Clear();

                nudCantidad.Value = 1;
                nudPrecio.Value = 0;
            }
            catch (Exception ex)
            {
                Aviso(
                    ex.Message,
                    "No se pudo registrar",
                    MessageBoxIcon.Warning);
            }
        }

        // ---------- CONSULTAR VENTAS ----------

        private void btnConsultarVenta_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = Validador.Codigo(
                    txtCodigoConsulta.Text,
                    "código de operación");

                var venta = gestor.IndicePorCodigo.Buscar(codigo);

                lstResultadoConsulta.Items.Clear();

                if (venta == null)
                {
                    lstResultadoConsulta.Items.Add(
                        "No se encontró la operación: " + codigo);
                    return;
                }

                lstResultadoConsulta.Items.Add(
                    "===== REGISTRO ENCONTRADO =====");

                lstResultadoConsulta.Items.Add(
                    "Código: " + venta.CodigoOperacion);

                lstResultadoConsulta.Items.Add(
                    "Cliente: " + venta.Cliente.Nombre);

                lstResultadoConsulta.Items.Add(
                    "Documento: " + venta.Cliente.Tipo.Nombre +
                    " " + venta.Cliente.NumeroDocumento);

                lstResultadoConsulta.Items.Add(
                    "Productos: " + venta.Productos);

                lstResultadoConsulta.Items.Add(
                    "Cantidad: " + venta.Cantidad);

                lstResultadoConsulta.Items.Add(
                    "Precio unitario: S/ " +
                    venta.PrecioUnitario.ToString("N2"));

                lstResultadoConsulta.Items.Add(
                    "Total: S/ " + venta.Total.ToString("N2"));

                lstResultadoConsulta.Items.Add(
                    "Fecha: " + venta.Fecha.ToShortDateString());

                lstResultadoConsulta.Items.Add(
                    "Estado: " + venta.Estado);
            }
            catch (Exception ex)
            {
                Aviso(
                    ex.Message,
                    "Dato no válido",
                    MessageBoxIcon.Warning);
            }
        }

        // ---------- REGISTRAR SOLICITUDES ----------

        private void btnRegistrarSolicitud_Click(object sender, EventArgs e)
        {
            try
            {
                gestor.RegistrarSolicitud(
                    txtCodigoSolicitud.Text,
                    cmbTipoDocSolicitud.SelectedItem as TipoDocumento,
                    txtNumDocSolicitud.Text,
                    cmbTipoSolicitud.SelectedItem as string,
                    txtDetalleSolicitud.Text);

                RefrescarListaSolicitudes();

                Aviso(
                    "Solicitud registrada correctamente.",
                    "Registro exitoso",
                    MessageBoxIcon.Information);

                txtCodigoSolicitud.Clear();
                txtNumDocSolicitud.Clear();
                txtDetalleSolicitud.Clear();

                cmbTipoSolicitud.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Aviso(
                    ex.Message,
                    "Error al registrar solicitud",
                    MessageBoxIcon.Warning);
            }
        }

        // ---------- ATENDER SOLICITUDES ----------

        private void btnAtenderSolicitud_Click(object sender, EventArgs e)
        {
            try
            {
                var solicitud = gestor.AtenderSiguienteSolicitud();

                if (solicitud == null)
                {
                    Aviso(
                        "No hay solicitudes pendientes para atender.",
                        "Cola vacía",
                        MessageBoxIcon.Information);
                    return;
                }

                RefrescarListaSolicitudes();

                Aviso(
                    "Solicitud atendida:\nCódigo: " +
                    solicitud.CodigoOperacion +
                    "\nCliente: " + solicitud.IdentificadorCliente +
                    "\nTipo: " + solicitud.Tipo,
                    "Atención de solicitud",
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Aviso(
                    ex.Message,
                    "Error al atender solicitud",
                    MessageBoxIcon.Warning);
            }
        }

        // ---------- ANULAR VENTAS ----------

        private void btnAutorizarReversa_Click(object sender, EventArgs e)
        {
            try
            {
                gestor.AnularVenta(
                    txtCodigoReversa.Text,
                    txtMotivoReversa.Text,
                    txtSupervisor.Text,
                    cmbCargoSupervisor.SelectedItem as Cargo);

                RefrescarListaAnulaciones();
                RefrescarListaVentas();

                Aviso(
                    "Venta anulada y registrada en el historial.",
                    "Operación exitosa",
                    MessageBoxIcon.Information);

                txtCodigoReversa.Clear();
                txtMotivoReversa.Clear();
                txtSupervisor.Clear();

                cmbCargoSupervisor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Aviso(
                    ex.Message,
                    "Error al anular la venta",
                    MessageBoxIcon.Warning);
            }
        }

        private void btnVerHistorialReversas_Click(object sender, EventArgs e)
        {
            var historial = gestor.Reversas.ObtenerHistorial();

            using (HistorialAnulacionesForm ventana =
                new HistorialAnulacionesForm(historial))
            {
                ventana.ShowDialog(this);
            }
        }

        // ---------- GENERAR CÓDIGO AUTOMÁTICO ----------

        private void txtCodigoVenta_TextChanged(object sender, EventArgs e)
        {
            if (!generandoCodigo)
                GenerarCodigoVenta();
        }
        private void GenerarCodigoVenta()
        {
            if (generandoCodigo)
                return;

            generandoCodigo = true;

            try
            {
                var ventas = gestor.Ventas.ObtenerTodas();
                int siguiente = 1;

                foreach (var venta in ventas)
                {
                    string codigo = venta.CodigoOperacion;

                    if (codigo.StartsWith(
                        "V-", StringComparison.OrdinalIgnoreCase) &&
                        int.TryParse(codigo.Substring(2), out int numero))
                    {
                        siguiente = Math.Max(siguiente, numero + 1);
                    }
                }

                txtCodigoVenta.Text = "V-" + siguiente.ToString("D3");
            }
            finally
            {
                generandoCodigo = false;
            }
        }

        // ---------- REPORTE COMERCIAL ORIGINAL ----------

        private void btnRegistrarReporte_Click(object sender, EventArgs e)
        {
            var ventas = gestor.Ventas.ObtenerTodas();
            var solicitudes = gestor.Solicitudes.ObtenerPendientes();
            var reversas = gestor.Reversas.ObtenerHistorial();

            StringBuilder reporte = new StringBuilder();

            reporte.AppendLine("======================================");
            reporte.AppendLine("       REPORTE COMERCIAL");
            reporte.AppendLine("       COMERCIAL ANDINA S.A.C.");
            reporte.AppendLine("======================================");
            reporte.AppendLine("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
            reporte.AppendLine();

            reporte.AppendLine("1. RESUMEN DE VENTAS");
            reporte.AppendLine("--------------------------------------");
            reporte.AppendLine("Total de operaciones: " + ventas.Count);
            reporte.AppendLine(
                "Ventas vigentes: " + ventas.Count(v => !v.EstaAnulada));
            reporte.AppendLine(
                "Ventas anuladas: " + ventas.Count(v => v.EstaAnulada));

            reporte.AppendLine(
               "Importe de ventas vigentes: S/ " +
               ventas.Where(v => !v.EstaAnulada)
                    .Sum(v => v.Total)
                    .ToString("N2", new CultureInfo("es-PE")));

            reporte.AppendLine();
            reporte.AppendLine("2. VENTAS POR CLIENTE");
            reporte.AppendLine("--------------------------------------");

            foreach (var grupo in ventas.GroupBy(v => v.IdentificadorCliente))
            {
                var ventasVigentes = grupo
                    .Where(v => !v.EstaAnulada)
                    .ToList();

                reporte.AppendLine(
                    "Cliente: " + grupo.Key +
                    " | Operaciones vigentes: " + ventasVigentes.Count +
                    " | Importe: S/ " +
                    ventasVigentes.Sum(v => v.Total)
                        .ToString("N2", new CultureInfo("es-PE")));
            }

            reporte.AppendLine();
            reporte.AppendLine("3. SOLICITUDES PENDIENTES");
            reporte.AppendLine("--------------------------------------");
            reporte.AppendLine("Cantidad: " + solicitudes.Count);

            foreach (var solicitud in solicitudes)
                reporte.AppendLine(solicitud.ToString());

            reporte.AppendLine();
            reporte.AppendLine("4. HISTORIAL DE ANULACIONES");
            reporte.AppendLine("--------------------------------------");
            reporte.AppendLine("Cantidad: " + reversas.Count);

            foreach (var reversa in reversas)
                reporte.AppendLine(reversa.ToString());

            reporte.AppendLine();
            reporte.AppendLine("======================================");
            reporte.AppendLine("          FIN DEL REPORTE");
            reporte.AppendLine("======================================");

            MostrarReporte(reporte.ToString());
        }

        private void MostrarReporte(string contenido)
        {
            Form ventana = new Form();

            ventana.Text = "Reporte Comercial";
            ventana.StartPosition = FormStartPosition.CenterParent;
            ventana.Size = new System.Drawing.Size(750, 600);
            ventana.MinimizeBox = false;

            TextBox texto = new TextBox();

            texto.Multiline = true;
            texto.ReadOnly = true;
            texto.ScrollBars = ScrollBars.Both;
            texto.WordWrap = false;
            texto.Dock = DockStyle.Fill;
            texto.Font = new System.Drawing.Font(
                "Consolas", 10);

            texto.Text = contenido;

            ventana.Controls.Add(texto);
            ventana.ShowDialog(this);
        }
    }
}