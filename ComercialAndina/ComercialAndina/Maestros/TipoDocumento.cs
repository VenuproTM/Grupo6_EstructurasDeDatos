using System;

namespace ComercialAndina.ComercialAndina.Maestros
{
    /// <summary>
    /// Define un tipo de documento de identidad
    /// y las reglas para validar su número.
    /// </summary>
    public sealed class TipoDocumento
    {
        public string Codigo { get; }
        public string Nombre { get; }
        public int Longitud { get; }

        public TipoDocumento(
            string codigo,
            string nombre,
            int longitud)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException(
                    "El código del documento es obligatorio.");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException(
                    "El nombre del documento es obligatorio.");

            if (longitud <= 0)
                throw new ArgumentException(
                    "La longitud del documento debe ser mayor que cero.");

            Codigo = codigo.Trim().ToUpperInvariant();
            Nombre = nombre.Trim();
            Longitud = longitud;
        }

        /// <summary>
        /// Valida el número según el tipo de documento
        /// y devuelve el número sin espacios.
        /// </summary>
        public string ValidarNumero(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException(
                    "Ingrese el número de " + Nombre + ".");

            string n = numero.Trim();

            // Comprobar que todos los caracteres sean dígitos.
            foreach (char c in n)
            {
                if (c < '0' || c > '9')
                    throw new ArgumentException(
                        "El " + Nombre + " solo admite números.");
            }

            // Comprobar la longitud exacta.
            if (n.Length != Longitud)
                throw new ArgumentException(
                    "El " + Nombre + " debe tener exactamente " +
                    Longitud + " dígitos.");

            // Rechazar números formados únicamente por ceros
            // o por un mismo dígito repetido.
            if (n.Trim('0').Length == 0 ||
                n == new string(n[0], n.Length))
            {
                throw new ArgumentException(
                    "El número de " + Nombre + " no es válido.");
            }

            return n;
        }

        /// <summary>
        /// Texto que aparece en los ComboBox.
        /// </summary>
        public override string ToString()
        {
            return Nombre;
        }
    }
}