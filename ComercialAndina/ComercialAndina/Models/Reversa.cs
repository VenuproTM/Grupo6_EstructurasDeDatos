using System;

namespace ComercialAndina.ComercialAndina.Models
{
    /// <summary>
    /// Representa el registro de una anulación de una operación comercial.
    /// </summary>
    public sealed class Reversa
    {
        public string CodigoOperacion { get; }
        public string Motivo { get; }
        public string Supervisor { get; }
        public string Cargo { get; }
        public DateTime FechaAutorizacion { get; }

        public Reversa(
            string codigo,
            string motivo,
            string supervisor,
            string cargo)
        {
            CodigoOperacion = codigo;
            Motivo = motivo;
            Supervisor = supervisor;
            Cargo = cargo;
            FechaAutorizacion = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{FechaAutorizacion:dd/MM/yyyy HH:mm:ss} | " +
                   $"Operación: {CodigoOperacion} | " +
                   $"Supervisor: {Supervisor} | " +
                   $"Cargo: {Cargo} | Motivo: {Motivo}";
        }
    }
}
