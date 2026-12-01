using System;
using ComercialAndina.ComercialAndina.Estructuras;
using ComercialAndina.ComercialAndina.Maestros;
using ComercialAndina.ComercialAndina.Models;
using ComercialAndina.ComercialAndina.Validaciones;

namespace ComercialAndina.ComercialAndina.Procesos
{
    /// <summary>
    /// PROCESO: registro de ventas.
    /// Administra la validación y el almacenamiento de las ventas.
    /// </summary>
    public sealed class ProcesoVentas
    {
        private readonly MaestroClientes clientes;

        public ListaEnlazadaVentas Ventas { get; } =
            new ListaEnlazadaVentas();

        public ArbolBinarioBusqueda IndicePorCodigo { get; } =
            new ArbolBinarioBusqueda();

        public ProcesoVentas(MaestroClientes clientes)
        {
            this.clientes = clientes ??
                throw new ArgumentNullException(nameof(clientes));
        }

        public Venta Registrar(
            string codigo,
            TipoDocumento tipoDocumento,
            string numeroDocumento,
            string nombreCliente,
            string productos,
            int cantidad,
            decimal precio,
            DateTime fecha)
        {
            // 1. Validar todos los datos antes de modificar las estructuras.

            codigo = Validador.Codigo(
                codigo, "código de operación");

            if (tipoDocumento == null)
                throw new ArgumentException(
                    "Seleccione el tipo de documento.");

            numeroDocumento =
                tipoDocumento.ValidarNumero(numeroDocumento);

            nombreCliente = Validador.NombrePersona(
                nombreCliente, "nombre del cliente");

            productos = Validador.Texto(
                productos, "el producto", 3, 100);

            cantidad = Validador.Cantidad(
                cantidad, 100000);

            precio = Validador.Monto(
                precio, "precio unitario", 1000000m);

            fecha = Validador.FechaNoFutura(
                fecha, "fecha de venta");

            if (IndicePorCodigo.Buscar(codigo) != null)
                throw new ArgumentException(
                    "El código de operación ya existe.");

            // 2. Registrar o recuperar el cliente.

            Cliente cliente = clientes.ObtenerORegistrar(
                tipoDocumento,
                numeroDocumento,
                nombreCliente);

            // 3. Crear la venta asociada al objeto Cliente.

            Venta venta = new Venta(
                codigo,
                cliente,
                productos,
                cantidad,
                precio,
                fecha);

            // 4. Almacenar la venta en ambas estructuras.

            Ventas.Agregar(venta);
            IndicePorCodigo.Insertar(venta);

            return venta;
        }
    }
}
