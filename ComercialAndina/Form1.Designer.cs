namespace ComercialAndina
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnRegistrarReporte = new System.Windows.Forms.Button();
            this.tabPrincipal = new System.Windows.Forms.TabControl();
            this.tabVentas = new System.Windows.Forms.TabPage();
            this.lblTipoDocVenta = new System.Windows.Forms.Label();
            this.cmbTipoDocVenta = new System.Windows.Forms.ComboBox();
            this.lblNumDocVenta = new System.Windows.Forms.Label();
            this.txtNumDocVenta = new System.Windows.Forms.TextBox();
            this.nudPrecio = new System.Windows.Forms.NumericUpDown();
            this.lstVentas = new System.Windows.Forms.ListBox();
            this.dtpFechaVenta = new System.Windows.Forms.DateTimePicker();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRegistrarVenta = new System.Windows.Forms.Button();
            this.txtProductos = new System.Windows.Forms.TextBox();
            this.lblFechaVenta = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblProductos = new System.Windows.Forms.Label();
            this.txtNombreClienteVenta = new System.Windows.Forms.TextBox();
            this.lblNombreClienteVenta = new System.Windows.Forms.Label();
            this.txtCodigoVenta = new System.Windows.Forms.TextBox();
            this.lblCodigoVenta = new System.Windows.Forms.Label();
            this.lblTituloVentas = new System.Windows.Forms.Label();
            this.tabConsultas = new System.Windows.Forms.TabPage();
            this.lstResultadoConsulta = new System.Windows.Forms.ListBox();
            this.btnConsultarVenta = new System.Windows.Forms.Button();
            this.txtCodigoConsulta = new System.Windows.Forms.TextBox();
            this.lblCodigoConsulta = new System.Windows.Forms.Label();
            this.tabSolicitudes = new System.Windows.Forms.TabPage();
            this.lblTipoDocSolicitud = new System.Windows.Forms.Label();
            this.cmbTipoDocSolicitud = new System.Windows.Forms.ComboBox();
            this.lstSolicitudes = new System.Windows.Forms.ListBox();
            this.btnAtenderSolicitud = new System.Windows.Forms.Button();
            this.btnRegistrarSolicitud = new System.Windows.Forms.Button();
            this.txtDetalleSolicitud = new System.Windows.Forms.TextBox();
            this.lblDetalleSolicitud = new System.Windows.Forms.Label();
            this.cmbTipoSolicitud = new System.Windows.Forms.ComboBox();
            this.lblTipoSolicitud = new System.Windows.Forms.Label();
            this.txtNumDocSolicitud = new System.Windows.Forms.TextBox();
            this.lblNumDocSolicitud = new System.Windows.Forms.Label();
            this.txtCodigoSolicitud = new System.Windows.Forms.TextBox();
            this.lblCodigoSolicitud = new System.Windows.Forms.Label();
            this.tabReversas = new System.Windows.Forms.TabPage();
            this.lblCargoSupervisor = new System.Windows.Forms.Label();
            this.cmbCargoSupervisor = new System.Windows.Forms.ComboBox();
            this.lstReversas = new System.Windows.Forms.ListBox();
            this.btnVerHistorialReversas = new System.Windows.Forms.Button();
            this.btnAutorizarReversa = new System.Windows.Forms.Button();
            this.txtSupervisor = new System.Windows.Forms.TextBox();
            this.txtMotivoReversa = new System.Windows.Forms.TextBox();
            this.lblSupervisor = new System.Windows.Forms.Label();
            this.lblMotivoReversa = new System.Windows.Forms.Label();
            this.txtCodigoReversa = new System.Windows.Forms.TextBox();
            this.lblCodigoReversa = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tabPrincipal.SuspendLayout();
            this.tabVentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.tabConsultas.SuspendLayout();
            this.tabSolicitudes.SuspendLayout();
            this.tabReversas.SuspendLayout();
            this.SuspendLayout();
            //
            // tabPrincipal
            //
            this.tabPrincipal.CausesValidation = false;
            this.tabPrincipal.Controls.Add(this.tabVentas);
            this.tabPrincipal.Controls.Add(this.tabConsultas);
            this.tabPrincipal.Controls.Add(this.tabSolicitudes);
            this.tabPrincipal.Controls.Add(this.tabReversas);
            this.tabPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tabPrincipal.Name = "tabPrincipal";
            this.tabPrincipal.SelectedIndex = 0;
            this.tabPrincipal.Size = new System.Drawing.Size(720, 566);
            this.tabPrincipal.TabIndex = 0;
            //
            // tabVentas
            //
            this.tabVentas.Controls.Add(this.btnRegistrarReporte);
            this.tabVentas.Controls.Add(this.lblTipoDocVenta);
            this.tabVentas.Controls.Add(this.cmbTipoDocVenta);
            this.tabVentas.Controls.Add(this.lblNumDocVenta);
            this.tabVentas.Controls.Add(this.txtNumDocVenta);
            this.tabVentas.Controls.Add(this.nudPrecio);
            this.tabVentas.Controls.Add(this.lstVentas);
            this.tabVentas.Controls.Add(this.dtpFechaVenta);
            this.tabVentas.Controls.Add(this.nudCantidad);
            this.tabVentas.Controls.Add(this.label1);
            this.tabVentas.Controls.Add(this.btnRegistrarVenta);
            this.tabVentas.Controls.Add(this.txtProductos);
            this.tabVentas.Controls.Add(this.lblFechaVenta);
            this.tabVentas.Controls.Add(this.txtPrecio);
            this.tabVentas.Controls.Add(this.lblCantidad);
            this.tabVentas.Controls.Add(this.lblProductos);
            this.tabVentas.Controls.Add(this.txtNombreClienteVenta);
            this.tabVentas.Controls.Add(this.lblNombreClienteVenta);
            this.tabVentas.Controls.Add(this.txtCodigoVenta);
            this.tabVentas.Controls.Add(this.lblCodigoVenta);
            this.tabVentas.Controls.Add(this.lblTituloVentas);
            this.tabVentas.Location = new System.Drawing.Point(4, 22);
            this.tabVentas.Name = "tabVentas";
            this.tabVentas.Padding = new System.Windows.Forms.Padding(3);
            this.tabVentas.Size = new System.Drawing.Size(712, 540);
            this.tabVentas.TabIndex = 0;
            this.tabVentas.Text = "Registrar Ventas";
            this.tabVentas.UseVisualStyleBackColor = true;
            //
            // lblTipoDocVenta
            //
            this.lblTipoDocVenta.AutoSize = true;
            this.lblTipoDocVenta.Location = new System.Drawing.Point(60, 94);
            this.lblTipoDocVenta.Name = "lblTipoDocVenta";
            this.lblTipoDocVenta.Size = new System.Drawing.Size(99, 13);
            this.lblTipoDocVenta.TabIndex = 20;
            this.lblTipoDocVenta.Text = "Tipo de documento";
            //
            // cmbTipoDocVenta
            //
            this.cmbTipoDocVenta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoDocVenta.FormattingEnabled = true;
            this.cmbTipoDocVenta.Location = new System.Drawing.Point(211, 90);
            this.cmbTipoDocVenta.Name = "cmbTipoDocVenta";
            this.cmbTipoDocVenta.Size = new System.Drawing.Size(200, 21);
            this.cmbTipoDocVenta.TabIndex = 21;
            this.cmbTipoDocVenta.SelectedIndexChanged += new System.EventHandler(this.cmbTipoDocVenta_SelectedIndexChanged);
            //
            // lblNumDocVenta
            //
            this.lblNumDocVenta.AutoSize = true;
            this.lblNumDocVenta.Location = new System.Drawing.Point(60, 128);
            this.lblNumDocVenta.Name = "lblNumDocVenta";
            this.lblNumDocVenta.Size = new System.Drawing.Size(90, 13);
            this.lblNumDocVenta.TabIndex = 22;
            this.lblNumDocVenta.Text = "N° de documento";
            //
            // txtNumDocVenta
            //
            this.txtNumDocVenta.Location = new System.Drawing.Point(211, 124);
            this.txtNumDocVenta.Name = "txtNumDocVenta";
            this.txtNumDocVenta.Size = new System.Drawing.Size(200, 20);
            this.txtNumDocVenta.TabIndex = 23;
            //
            // btnRegistrarReporte
            //
            this.btnRegistrarReporte.Location = new System.Drawing.Point(540, 260);
            this.btnRegistrarReporte.Name = "btnRegistrarReporte";
            this.btnRegistrarReporte.Size = new System.Drawing.Size(110, 38);
            this.btnRegistrarReporte.TabIndex = 24;
            this.btnRegistrarReporte.Text = "Generar Reporte";
            this.btnRegistrarReporte.UseVisualStyleBackColor = true;
            this.btnRegistrarReporte.Click += new System.EventHandler(this.btnRegistrarReporte_Click);
            //
            // nudPrecio
            //
            this.nudPrecio.DecimalPlaces = 2;
            this.nudPrecio.Location = new System.Drawing.Point(211, 260);
            this.nudPrecio.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPrecio.Name = "nudPrecio";
            this.nudPrecio.Size = new System.Drawing.Size(200, 20);
            this.nudPrecio.TabIndex = 19;
            this.nudPrecio.ThousandsSeparator = true;
            this.nudPrecio.ValueChanged += new System.EventHandler(this.nudPrecio_ValueChanged);
            //
            // lstVentas
            //
            this.lstVentas.FormattingEnabled = true;
            this.lstVentas.Location = new System.Drawing.Point(63, 350);
            this.lstVentas.Name = "lstVentas";
            this.lstVentas.Size = new System.Drawing.Size(617, 147);
            this.lstVentas.TabIndex = 18;
            //
            // dtpFechaVenta
            //
            this.dtpFechaVenta.Location = new System.Drawing.Point(211, 294);
            this.dtpFechaVenta.Name = "dtpFechaVenta";
            this.dtpFechaVenta.Size = new System.Drawing.Size(200, 20);
            this.dtpFechaVenta.TabIndex = 17;
            //
            // nudCantidad
            //
            this.nudCantidad.Location = new System.Drawing.Point(211, 226);
            this.nudCantidad.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(200, 20);
            this.nudCantidad.TabIndex = 16;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(60, 330);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "Ventas registradas";
            //
            // btnRegistrarVenta
            //
            this.btnRegistrarVenta.Location = new System.Drawing.Point(441, 260);
            this.btnRegistrarVenta.Name = "btnRegistrarVenta";
            this.btnRegistrarVenta.Size = new System.Drawing.Size(90, 38);
            this.btnRegistrarVenta.TabIndex = 13;
            this.btnRegistrarVenta.Text = "Registrar Venta";
            this.btnRegistrarVenta.UseVisualStyleBackColor = true;
            this.btnRegistrarVenta.Click += new System.EventHandler(this.btnRegistrarVenta_Click);
            //
            // txtProductos
            //
            this.txtProductos.Location = new System.Drawing.Point(211, 192);
            this.txtProductos.Name = "txtProductos";
            this.txtProductos.Size = new System.Drawing.Size(200, 20);
            this.txtProductos.TabIndex = 9;
            this.txtProductos.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            //
            // lblFechaVenta
            //
            this.lblFechaVenta.AutoSize = true;
            this.lblFechaVenta.Location = new System.Drawing.Point(60, 298);
            this.lblFechaVenta.Name = "lblFechaVenta";
            this.lblFechaVenta.Size = new System.Drawing.Size(82, 13);
            this.lblFechaVenta.TabIndex = 8;
            this.lblFechaVenta.Text = "Fecha de venta";
            //
            // txtPrecio
            //
            this.txtPrecio.AutoSize = true;
            this.txtPrecio.Location = new System.Drawing.Point(60, 264);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(95, 13);
            this.txtPrecio.TabIndex = 7;
            this.txtPrecio.Text = "Precio unitario (S/)";
            //
            // lblCantidad
            //
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(61, 230);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(49, 13);
            this.lblCantidad.TabIndex = 6;
            this.lblCantidad.Text = "Cantidad";
            //
            // lblProductos
            //
            this.lblProductos.AutoSize = true;
            this.lblProductos.Location = new System.Drawing.Point(61, 196);
            this.lblProductos.Name = "lblProductos";
            this.lblProductos.Size = new System.Drawing.Size(61, 13);
            this.lblProductos.TabIndex = 5;
            this.lblProductos.Text = "Producto(s)";
            //
            // txtNombreClienteVenta
            //
            this.txtNombreClienteVenta.Location = new System.Drawing.Point(211, 158);
            this.txtNombreClienteVenta.Name = "txtNombreClienteVenta";
            this.txtNombreClienteVenta.Size = new System.Drawing.Size(200, 20);
            this.txtNombreClienteVenta.TabIndex = 4;
            //
            // lblNombreClienteVenta
            //
            this.lblNombreClienteVenta.AutoSize = true;
            this.lblNombreClienteVenta.Location = new System.Drawing.Point(60, 162);
            this.lblNombreClienteVenta.Name = "lblNombreClienteVenta";
            this.lblNombreClienteVenta.Size = new System.Drawing.Size(95, 13);
            this.lblNombreClienteVenta.TabIndex = 3;
            this.lblNombreClienteVenta.Text = "Nombre del cliente";
            //
            // txtCodigoVenta
            //
            this.txtCodigoVenta.Location = new System.Drawing.Point(211, 56);
            this.txtCodigoVenta.Name = "txtCodigoVenta";
            this.txtCodigoVenta.Size = new System.Drawing.Size(200, 20);
            this.txtCodigoVenta.TabIndex = 2;
            this.txtCodigoVenta.TextChanged += new System.EventHandler(this.txtCodigoVenta_TextChanged);
            //
            // lblCodigoVenta
            //
            this.lblCodigoVenta.AutoSize = true;
            this.lblCodigoVenta.Location = new System.Drawing.Point(61, 59);
            this.lblCodigoVenta.Name = "lblCodigoVenta";
            this.lblCodigoVenta.Size = new System.Drawing.Size(105, 13);
            this.lblCodigoVenta.TabIndex = 1;
            this.lblCodigoVenta.Text = "Código de operación";
            //
            // lblTituloVentas
            //
            this.lblTituloVentas.AutoSize = true;
            this.lblTituloVentas.Location = new System.Drawing.Point(166, 29);
            this.lblTituloVentas.Name = "lblTituloVentas";
            this.lblTituloVentas.Size = new System.Drawing.Size(127, 13);
            this.lblTituloVentas.TabIndex = 0;
            this.lblTituloVentas.Text = "REGISTRO DE VENTAS";
            //
            // tabConsultas
            //
            this.tabConsultas.Controls.Add(this.lstResultadoConsulta);
            this.tabConsultas.Controls.Add(this.btnConsultarVenta);
            this.tabConsultas.Controls.Add(this.txtCodigoConsulta);
            this.tabConsultas.Controls.Add(this.lblCodigoConsulta);
            this.tabConsultas.Location = new System.Drawing.Point(4, 22);
            this.tabConsultas.Name = "tabConsultas";
            this.tabConsultas.Padding = new System.Windows.Forms.Padding(3);
            this.tabConsultas.Size = new System.Drawing.Size(712, 540);
            this.tabConsultas.TabIndex = 1;
            this.tabConsultas.Text = "Consultar Operación";
            this.tabConsultas.UseVisualStyleBackColor = true;
            this.tabConsultas.Click += new System.EventHandler(this.tabPage2_Click);
            //
            // lstResultadoConsulta
            //
            this.lstResultadoConsulta.FormattingEnabled = true;
            this.lstResultadoConsulta.HorizontalScrollbar = true;
            this.lstResultadoConsulta.IntegralHeight = false;
            this.lstResultadoConsulta.Location = new System.Drawing.Point(195, 55);
            this.lstResultadoConsulta.Name = "lstResultadoConsulta";
            this.lstResultadoConsulta.Size = new System.Drawing.Size(450, 250);
            this.lstResultadoConsulta.TabIndex = 4;
            //
            // btnConsultarVenta
            //
            this.btnConsultarVenta.Location = new System.Drawing.Point(79, 133);
            this.btnConsultarVenta.Name = "btnConsultarVenta";
            this.btnConsultarVenta.Size = new System.Drawing.Size(75, 23);
            this.btnConsultarVenta.TabIndex = 2;
            this.btnConsultarVenta.Text = "Consultar";
            this.btnConsultarVenta.UseVisualStyleBackColor = true;
            this.btnConsultarVenta.Click += new System.EventHandler(this.btnConsultarVenta_Click);
            //
            // txtCodigoConsulta
            //
            this.txtCodigoConsulta.Location = new System.Drawing.Point(70, 93);
            this.txtCodigoConsulta.Name = "txtCodigoConsulta";
            this.txtCodigoConsulta.Size = new System.Drawing.Size(100, 20);
            this.txtCodigoConsulta.TabIndex = 1;
            //
            // lblCodigoConsulta
            //
            this.lblCodigoConsulta.AutoSize = true;
            this.lblCodigoConsulta.Location = new System.Drawing.Point(67, 66);
            this.lblCodigoConsulta.Name = "lblCodigoConsulta";
            this.lblCodigoConsulta.Size = new System.Drawing.Size(108, 13);
            this.lblCodigoConsulta.TabIndex = 0;
            this.lblCodigoConsulta.Text = "Código de operación:";
            //
            // tabSolicitudes
            //
            this.tabSolicitudes.Controls.Add(this.lblTipoDocSolicitud);
            this.tabSolicitudes.Controls.Add(this.cmbTipoDocSolicitud);
            this.tabSolicitudes.Controls.Add(this.lstSolicitudes);
            this.tabSolicitudes.Controls.Add(this.btnAtenderSolicitud);
            this.tabSolicitudes.Controls.Add(this.btnRegistrarSolicitud);
            this.tabSolicitudes.Controls.Add(this.txtDetalleSolicitud);
            this.tabSolicitudes.Controls.Add(this.lblDetalleSolicitud);
            this.tabSolicitudes.Controls.Add(this.cmbTipoSolicitud);
            this.tabSolicitudes.Controls.Add(this.lblTipoSolicitud);
            this.tabSolicitudes.Controls.Add(this.txtNumDocSolicitud);
            this.tabSolicitudes.Controls.Add(this.lblNumDocSolicitud);
            this.tabSolicitudes.Controls.Add(this.txtCodigoSolicitud);
            this.tabSolicitudes.Controls.Add(this.lblCodigoSolicitud);
            this.tabSolicitudes.Location = new System.Drawing.Point(4, 22);
            this.tabSolicitudes.Name = "tabSolicitudes";
            this.tabSolicitudes.Size = new System.Drawing.Size(712, 540);
            this.tabSolicitudes.TabIndex = 2;
            this.tabSolicitudes.Text = "Solicitudes";
            this.tabSolicitudes.UseVisualStyleBackColor = true;
            //
            // lblTipoDocSolicitud
            //
            this.lblTipoDocSolicitud.AutoSize = true;
            this.lblTipoDocSolicitud.Location = new System.Drawing.Point(79, 107);
            this.lblTipoDocSolicitud.Name = "lblTipoDocSolicitud";
            this.lblTipoDocSolicitud.Size = new System.Drawing.Size(102, 13);
            this.lblTipoDocSolicitud.TabIndex = 11;
            this.lblTipoDocSolicitud.Text = "Tipo de documento:";
            //
            // cmbTipoDocSolicitud
            //
            this.cmbTipoDocSolicitud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoDocSolicitud.FormattingEnabled = true;
            this.cmbTipoDocSolicitud.Location = new System.Drawing.Point(82, 123);
            this.cmbTipoDocSolicitud.Name = "cmbTipoDocSolicitud";
            this.cmbTipoDocSolicitud.Size = new System.Drawing.Size(121, 21);
            this.cmbTipoDocSolicitud.TabIndex = 12;
            this.cmbTipoDocSolicitud.SelectedIndexChanged += new System.EventHandler(this.cmbTipoDocSolicitud_SelectedIndexChanged);
            //
            // lstSolicitudes
            //
            this.lstSolicitudes.FormattingEnabled = true;
            this.lstSolicitudes.Location = new System.Drawing.Point(245, 57);
            this.lstSolicitudes.Name = "lstSolicitudes";
            this.lstSolicitudes.Size = new System.Drawing.Size(396, 147);
            this.lstSolicitudes.TabIndex = 10;
            //
            // btnAtenderSolicitud
            //
            this.btnAtenderSolicitud.Location = new System.Drawing.Point(326, 225);
            this.btnAtenderSolicitud.Name = "btnAtenderSolicitud";
            this.btnAtenderSolicitud.Size = new System.Drawing.Size(75, 42);
            this.btnAtenderSolicitud.TabIndex = 9;
            this.btnAtenderSolicitud.Text = "Atender Siguiente";
            this.btnAtenderSolicitud.UseVisualStyleBackColor = true;
            this.btnAtenderSolicitud.Click += new System.EventHandler(this.btnAtenderSolicitud_Click);
            //
            // btnRegistrarSolicitud
            //
            this.btnRegistrarSolicitud.Location = new System.Drawing.Point(245, 225);
            this.btnRegistrarSolicitud.Name = "btnRegistrarSolicitud";
            this.btnRegistrarSolicitud.Size = new System.Drawing.Size(75, 42);
            this.btnRegistrarSolicitud.TabIndex = 8;
            this.btnRegistrarSolicitud.Text = "Registrar Solicitud";
            this.btnRegistrarSolicitud.UseVisualStyleBackColor = true;
            this.btnRegistrarSolicitud.Click += new System.EventHandler(this.btnRegistrarSolicitud_Click);
            //
            // txtDetalleSolicitud
            //
            this.txtDetalleSolicitud.Location = new System.Drawing.Point(82, 252);
            this.txtDetalleSolicitud.Name = "txtDetalleSolicitud";
            this.txtDetalleSolicitud.Size = new System.Drawing.Size(121, 20);
            this.txtDetalleSolicitud.TabIndex = 7;
            //
            // lblDetalleSolicitud
            //
            this.lblDetalleSolicitud.AutoSize = true;
            this.lblDetalleSolicitud.Location = new System.Drawing.Point(79, 236);
            this.lblDetalleSolicitud.Name = "lblDetalleSolicitud";
            this.lblDetalleSolicitud.Size = new System.Drawing.Size(43, 13);
            this.lblDetalleSolicitud.TabIndex = 6;
            this.lblDetalleSolicitud.Text = "Detalle:";
            //
            // cmbTipoSolicitud
            //
            this.cmbTipoSolicitud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoSolicitud.FormattingEnabled = true;
            this.cmbTipoSolicitud.Location = new System.Drawing.Point(82, 209);
            this.cmbTipoSolicitud.Name = "cmbTipoSolicitud";
            this.cmbTipoSolicitud.Size = new System.Drawing.Size(121, 21);
            this.cmbTipoSolicitud.TabIndex = 5;
            //
            // lblTipoSolicitud
            //
            this.lblTipoSolicitud.AutoSize = true;
            this.lblTipoSolicitud.Location = new System.Drawing.Point(79, 193);
            this.lblTipoSolicitud.Name = "lblTipoSolicitud";
            this.lblTipoSolicitud.Size = new System.Drawing.Size(87, 13);
            this.lblTipoSolicitud.TabIndex = 4;
            this.lblTipoSolicitud.Text = "Tipo de solicitud:";
            //
            // txtNumDocSolicitud
            //
            this.txtNumDocSolicitud.Location = new System.Drawing.Point(82, 166);
            this.txtNumDocSolicitud.Name = "txtNumDocSolicitud";
            this.txtNumDocSolicitud.Size = new System.Drawing.Size(121, 20);
            this.txtNumDocSolicitud.TabIndex = 3;
            //
            // lblNumDocSolicitud
            //
            this.lblNumDocSolicitud.AutoSize = true;
            this.lblNumDocSolicitud.Location = new System.Drawing.Point(79, 150);
            this.lblNumDocSolicitud.Name = "lblNumDocSolicitud";
            this.lblNumDocSolicitud.Size = new System.Drawing.Size(93, 13);
            this.lblNumDocSolicitud.TabIndex = 2;
            this.lblNumDocSolicitud.Text = "N° de documento:";
            //
            // txtCodigoSolicitud
            //
            this.txtCodigoSolicitud.Location = new System.Drawing.Point(82, 80);
            this.txtCodigoSolicitud.Name = "txtCodigoSolicitud";
            this.txtCodigoSolicitud.Size = new System.Drawing.Size(121, 20);
            this.txtCodigoSolicitud.TabIndex = 1;
            //
            // lblCodigoSolicitud
            //
            this.lblCodigoSolicitud.AutoSize = true;
            this.lblCodigoSolicitud.Location = new System.Drawing.Point(79, 64);
            this.lblCodigoSolicitud.Name = "lblCodigoSolicitud";
            this.lblCodigoSolicitud.Size = new System.Drawing.Size(108, 13);
            this.lblCodigoSolicitud.TabIndex = 0;
            this.lblCodigoSolicitud.Text = "Código de operación:";
            //
            // tabReversas
            //
            this.tabReversas.Controls.Add(this.lblCargoSupervisor);
            this.tabReversas.Controls.Add(this.cmbCargoSupervisor);
            this.tabReversas.Controls.Add(this.lstReversas);
            this.tabReversas.Controls.Add(this.btnVerHistorialReversas);
            this.tabReversas.Controls.Add(this.btnAutorizarReversa);
            this.tabReversas.Controls.Add(this.txtSupervisor);
            this.tabReversas.Controls.Add(this.txtMotivoReversa);
            this.tabReversas.Controls.Add(this.lblSupervisor);
            this.tabReversas.Controls.Add(this.lblMotivoReversa);
            this.tabReversas.Controls.Add(this.txtCodigoReversa);
            this.tabReversas.Controls.Add(this.lblCodigoReversa);
            this.tabReversas.Location = new System.Drawing.Point(4, 22);
            this.tabReversas.Name = "tabReversas";
            this.tabReversas.Size = new System.Drawing.Size(712, 540);
            this.tabReversas.TabIndex = 3;
            this.tabReversas.Text = "Anular Ventas";
            this.tabReversas.UseVisualStyleBackColor = true;
            //
            // lblCargoSupervisor
            //
            this.lblCargoSupervisor.AutoSize = true;
            this.lblCargoSupervisor.Location = new System.Drawing.Point(67, 232);
            this.lblCargoSupervisor.Name = "lblCargoSupervisor";
            this.lblCargoSupervisor.Size = new System.Drawing.Size(38, 13);
            this.lblCargoSupervisor.TabIndex = 9;
            this.lblCargoSupervisor.Text = "Cargo:";
            //
            // cmbCargoSupervisor
            //
            this.cmbCargoSupervisor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCargoSupervisor.FormattingEnabled = true;
            this.cmbCargoSupervisor.Location = new System.Drawing.Point(70, 248);
            this.cmbCargoSupervisor.Name = "cmbCargoSupervisor";
            this.cmbCargoSupervisor.Size = new System.Drawing.Size(150, 21);
            this.cmbCargoSupervisor.TabIndex = 10;
            //
            // lstReversas
            //
            this.lstReversas.FormattingEnabled = true;
            this.lstReversas.Location = new System.Drawing.Point(257, 76);
            this.lstReversas.Name = "lstReversas";
            this.lstReversas.Size = new System.Drawing.Size(385, 108);
            this.lstReversas.TabIndex = 8;
            //
            // btnVerHistorialReversas
            //
            this.btnVerHistorialReversas.Location = new System.Drawing.Point(356, 210);
            this.btnVerHistorialReversas.Name = "btnVerHistorialReversas";
            this.btnVerHistorialReversas.Size = new System.Drawing.Size(75, 36);
            this.btnVerHistorialReversas.TabIndex = 7;
            this.btnVerHistorialReversas.Text = "Ver historial";
            this.btnVerHistorialReversas.UseVisualStyleBackColor = true;
            this.btnVerHistorialReversas.Click += new System.EventHandler(this.btnVerHistorialReversas_Click);
            //
            // btnAutorizarReversa
            //
            this.btnAutorizarReversa.Location = new System.Drawing.Point(257, 210);
            this.btnAutorizarReversa.Name = "btnAutorizarReversa";
            this.btnAutorizarReversa.Size = new System.Drawing.Size(90, 36);
            this.btnAutorizarReversa.TabIndex = 6;
            this.btnAutorizarReversa.Text = "Anular Venta";
            this.btnAutorizarReversa.UseVisualStyleBackColor = true;
            this.btnAutorizarReversa.Click += new System.EventHandler(this.btnAutorizarReversa_Click);
            //
            // txtSupervisor
            //
            this.txtSupervisor.Location = new System.Drawing.Point(70, 201);
            this.txtSupervisor.Name = "txtSupervisor";
            this.txtSupervisor.Size = new System.Drawing.Size(150, 20);
            this.txtSupervisor.TabIndex = 5;
            //
            // txtMotivoReversa
            //
            this.txtMotivoReversa.Location = new System.Drawing.Point(70, 129);
            this.txtMotivoReversa.Multiline = true;
            this.txtMotivoReversa.Name = "txtMotivoReversa";
            this.txtMotivoReversa.Size = new System.Drawing.Size(150, 46);
            this.txtMotivoReversa.TabIndex = 4;
            //
            // lblSupervisor
            //
            this.lblSupervisor.AutoSize = true;
            this.lblSupervisor.Location = new System.Drawing.Point(67, 185);
            this.lblSupervisor.Name = "lblSupervisor";
            this.lblSupervisor.Size = new System.Drawing.Size(122, 13);
            this.lblSupervisor.TabIndex = 3;
            this.lblSupervisor.Text = "Autorizado por (nombre):";
            //
            // lblMotivoReversa
            //
            this.lblMotivoReversa.AutoSize = true;
            this.lblMotivoReversa.Location = new System.Drawing.Point(67, 113);
            this.lblMotivoReversa.Name = "lblMotivoReversa";
            this.lblMotivoReversa.Size = new System.Drawing.Size(117, 13);
            this.lblMotivoReversa.TabIndex = 2;
            this.lblMotivoReversa.Text = "Motivo de la anulación:";
            //
            // txtCodigoReversa
            //
            this.txtCodigoReversa.Location = new System.Drawing.Point(70, 76);
            this.txtCodigoReversa.Name = "txtCodigoReversa";
            this.txtCodigoReversa.Size = new System.Drawing.Size(150, 20);
            this.txtCodigoReversa.TabIndex = 1;
            //
            // lblCodigoReversa
            //
            this.lblCodigoReversa.AutoSize = true;
            this.lblCodigoReversa.Location = new System.Drawing.Point(67, 60);
            this.lblCodigoReversa.Name = "lblCodigoReversa";
            this.lblCodigoReversa.Size = new System.Drawing.Size(108, 13);
            this.lblCodigoReversa.TabIndex = 0;
            this.lblCodigoReversa.Text = "Código de operación:";
            //
            // contextMenuStrip1
            //
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            //
            // contextMenuStrip2
            //
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 566);
            this.Controls.Add(this.tabPrincipal);
            this.Name = "Form1";
            this.RightToLeftLayout = true;
            this.Text = "Comercial Andina S.A.C.";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabPrincipal.ResumeLayout(false);
            this.tabVentas.ResumeLayout(false);
            this.tabVentas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.tabConsultas.ResumeLayout(false);
            this.tabConsultas.PerformLayout();
            this.tabSolicitudes.ResumeLayout(false);
            this.tabSolicitudes.PerformLayout();
            this.tabReversas.ResumeLayout(false);
            this.tabReversas.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabPrincipal;
        private System.Windows.Forms.TabPage tabConsultas;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TabPage tabVentas;
        private System.Windows.Forms.TabPage tabSolicitudes;
        private System.Windows.Forms.TabPage tabReversas;
        private System.Windows.Forms.Label lblFechaVenta;
        private System.Windows.Forms.Label txtPrecio;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblProductos;
        private System.Windows.Forms.TextBox txtNombreClienteVenta;
        private System.Windows.Forms.Label lblNombreClienteVenta;
        private System.Windows.Forms.TextBox txtCodigoVenta;
        private System.Windows.Forms.Label lblCodigoVenta;
        private System.Windows.Forms.Label lblTituloVentas;
        private System.Windows.Forms.TextBox txtProductos;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRegistrarVenta;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.DateTimePicker dtpFechaVenta;
        private System.Windows.Forms.ListBox lstVentas;
        private System.Windows.Forms.NumericUpDown nudPrecio;
        private System.Windows.Forms.Button btnConsultarVenta;
        private System.Windows.Forms.TextBox txtCodigoConsulta;
        private System.Windows.Forms.Label lblCodigoConsulta;
        private System.Windows.Forms.ComboBox cmbTipoSolicitud;
        private System.Windows.Forms.Label lblTipoSolicitud;
        private System.Windows.Forms.TextBox txtNumDocSolicitud;
        private System.Windows.Forms.Label lblNumDocSolicitud;
        private System.Windows.Forms.TextBox txtCodigoSolicitud;
        private System.Windows.Forms.Label lblCodigoSolicitud;
        private System.Windows.Forms.ListBox lstSolicitudes;
        private System.Windows.Forms.Button btnAtenderSolicitud;
        private System.Windows.Forms.Button btnRegistrarSolicitud;
        private System.Windows.Forms.TextBox txtDetalleSolicitud;
        private System.Windows.Forms.Label lblDetalleSolicitud;
        private System.Windows.Forms.Label lblMotivoReversa;
        private System.Windows.Forms.TextBox txtCodigoReversa;
        private System.Windows.Forms.Label lblCodigoReversa;
        private System.Windows.Forms.ListBox lstReversas;
        private System.Windows.Forms.Button btnVerHistorialReversas;
        private System.Windows.Forms.Button btnAutorizarReversa;
        private System.Windows.Forms.TextBox txtSupervisor;
        private System.Windows.Forms.TextBox txtMotivoReversa;
        private System.Windows.Forms.Label lblSupervisor;
        private System.Windows.Forms.Label lblTipoDocVenta;
        private System.Windows.Forms.ComboBox cmbTipoDocVenta;
        private System.Windows.Forms.Label lblNumDocVenta;
        private System.Windows.Forms.TextBox txtNumDocVenta;
        private System.Windows.Forms.Label lblTipoDocSolicitud;
        private System.Windows.Forms.ComboBox cmbTipoDocSolicitud;
        private System.Windows.Forms.Label lblCargoSupervisor;
        private System.Windows.Forms.ComboBox cmbCargoSupervisor;
        private System.Windows.Forms.ListBox lstResultadoConsulta;
        private System.Windows.Forms.Button btnRegistrarReporte;
    }
}

