using System;

namespace ComercialAndina.ComercialAndina.Maestros
{
    /// <summary>
    /// Representa un cargo dentro del sistema comercial
    /// y determina si puede autorizar anulaciones.
    /// </summary>
    public sealed class Cargo
    {
        public string Nombre { get; }

        public bool PuedeAutorizarAnulaciones { get; }

        public Cargo(
            string nombre,
            bool puedeAutorizarAnulaciones)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException(
                    "El nombre del cargo es obligatorio.",
                    nameof(nombre));

            Nombre = nombre.Trim();
            PuedeAutorizarAnulaciones = puedeAutorizarAnulaciones;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}