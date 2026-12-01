using System.Collections.Generic;

namespace ComercialAndina.ComercialAndina.Maestros
{
    /// <summary>
    /// DATA MAESTRA:
    /// Centraliza los tipos de documentos, cargos,
    /// solicitudes y categorías de gastos.
    /// </summary>
    public static class Catalogos
    {
        // Tipos de documentos de identidad.
        public static readonly IReadOnlyList<TipoDocumento> TiposDocumento =
            new List<TipoDocumento>
            {
                new TipoDocumento("DNI", "DNI", 8),
                new TipoDocumento("CE", "Carné de extranjería", 9)
            }.AsReadOnly();

        // El segundo parámetro indica si el cargo
        // puede autorizar anulaciones de ventas.
        public static readonly IReadOnlyList<Cargo> Cargos =
            new List<Cargo>
            {
                new Cargo("Administrador", true),
                new Cargo("Gerente General", true),
                new Cargo("Jefe de Ventas", true),
                new Cargo("Supervisor", true),

                new Cargo("Vendedor", false),
                new Cargo("Cajero", false),
                new Cargo("Almacenero", false),
                new Cargo("Contador", false),
                new Cargo("Atención al Cliente", false)
            }.AsReadOnly();

        // Tipos de solicitudes que puede registrar un cliente.
        public static readonly IReadOnlyList<string> TiposSolicitud =
            new List<string>
            {
                "Consulta",
                "Reclamo",
                "Devolución",
                "Garantía"
            }.AsReadOnly();

        // Categorías disponibles para registrar gastos.
        public static readonly IReadOnlyList<string> CategoriasGasto =
            new List<string>
            {
                "Alquiler",
                "Servicios (luz, agua, internet)",
                "Planilla y sueldos",
                "Compra de mercadería",
                "Transporte y logística",
                "Marketing",
                "Impuestos y tasas",
                "Mantenimiento",
                "Otros"
            }.AsReadOnly();
    }
}