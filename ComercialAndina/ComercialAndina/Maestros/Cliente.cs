using System;

namespace ComercialAndina.ComercialAndina.Maestros
{
    /// <summary>
    /// Representa a un cliente registrado en el sistema comercial.
    /// </summary>
    public sealed class Cliente
    {
        public TipoDocumento Tipo { get; }
        public string NumeroDocumento { get; }
        public string Nombre { get; }
        public DateTime FechaAlta { get; }

        /// <summary>
        /// Identificador compuesto por el tipo y número de documento.
        /// </summary>
        public string Identificador
        {
            get { return Tipo.Codigo + " " + NumeroDocumento; }
        }

        public Cliente(
            TipoDocumento tipo,
            string numero,
            string nombre)
        {
            if (tipo == null)
                throw new ArgumentNullException(nameof(tipo));

            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException(
                    "El número de documento es obligatorio.",
                    nameof(numero));

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException(
                    "El nombre del cliente es obligatorio.",
                    nameof(nombre));

            Tipo = tipo;
            NumeroDocumento = tipo.ValidarNumero(numero);
            Nombre = nombre.Trim();
            FechaAlta = DateTime.Now;
        }

        public override string ToString()
        {
            return Identificador + " | " + Nombre;
        }
    }
}