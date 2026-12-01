using System;

namespace ComercialAndina.ComercialAndina.Models
{
    /// <summary>
    /// Representa una solicitud comercial relacionada con una venta.
    /// Registra sus datos, fecha de recepción y estado de atención.
    /// </summary>
    public sealed class Solicitud
    {
        public string CodigoOperacion { get; }
        public string IdentificadorCliente { get; }
        public string Tipo { get; }
        public string Detalle { get; }
        public DateTime FechaRecepcion { get; }

        /// <summary>
        /// Indica si la solicitud ya fue atendida.
        /// </summary>
        public bool Atendida { get; private set; }

        /// <summary>
        /// Fecha y hora en que se atendió la solicitud.
        /// Es null mientras permanezca pendiente.
        /// </summary>
        public DateTime? FechaAtencion { get; private set; }

        public Solicitud(
            string codigo,
            string cliente,
            string tipo,
            string detalle)
        {
            CodigoOperacion = codigo;
            IdentificadorCliente = cliente;
            Tipo = tipo;
            Detalle = detalle;
            FechaRecepcion = DateTime.Now;

            Atendida = false;
            FechaAtencion = null;
        }

        /// <summary>
        /// Marca la solicitud como atendida y registra la fecha.
        /// </summary>
        public void MarcarAtendida()
        {
            if (Atendida)
                return;

            Atendida = true;
            FechaAtencion = DateTime.Now;
        }

        public override string ToString()
        {
            string estado = Atendida ? "Atendida" : "Pendiente";

            return $"{FechaRecepcion:HH:mm:ss} | {Tipo} | " +
                   $"Operación: {CodigoOperacion} | " +
                   $"Cliente: {IdentificadorCliente} | " +
                   $"{Detalle} | Estado: {estado}";
        }
    }
}