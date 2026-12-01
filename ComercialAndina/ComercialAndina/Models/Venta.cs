using System;
using ComercialAndina.ComercialAndina.Maestros;

namespace ComercialAndina.ComercialAndina.Models
{
    /// <summary>
    /// Representa una venta registrada en el sistema comercial.
    /// </summary>
    public sealed class Venta
    {
        public string CodigoOperacion { get; }
        public Cliente Cliente { get; }
        public string IdentificadorCliente
        {
            get { return Cliente.Identificador; }
        }

        public string Productos { get; }
        public int Cantidad { get; }
        public decimal PrecioUnitario { get; }
        public decimal Total => Cantidad * PrecioUnitario;
        public DateTime Fecha { get; }

        public string Estado { get; private set; } = "Registrada";

        public bool EstaAnulada
        {
            get { return Estado == "Anulada"; }
        }

        public Venta(
            string codigo,
            Cliente cliente,
            string productos,
            int cantidad,
            decimal precio,
            DateTime fecha)
        {
            CodigoOperacion = codigo;
            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
            Productos = productos;
            Cantidad = cantidad;
            PrecioUnitario = precio;
            Fecha = fecha;
        }

        public void MarcarAnulada()
        {
            Estado = "Anulada";
        }

        public override string ToString()
        {
            return $"{CodigoOperacion} | Cliente: {Cliente.Nombre} | " +
                   $"{Productos} | Cantidad: {Cantidad} | " +
                   $"Total: S/ {Total:F2} | Fecha: {Fecha:dd/MM/yyyy HH:mm} | " +
                   $"Estado: {Estado}";
        }
    }
}
