using System;
using System.Collections.Generic;
using System.Linq;

namespace ComercialAndina.ComercialAndina.Maestros
{
    /// <summary>
    /// DATA MAESTRA de clientes.
    /// Utiliza un diccionario (tabla hash) para identificar
    /// clientes mediante el tipo y número de documento.
    /// Un documento no puede registrarse con dos nombres distintos.
    /// </summary>
    public sealed class MaestroClientes
    {
        private readonly Dictionary<string, Cliente> porClave =
            new Dictionary<string, Cliente>(
                StringComparer.OrdinalIgnoreCase);

        public int Cantidad
        {
            get { return porClave.Count; }
        }

        // Genera la clave única de identificación del cliente.
        private static string Clave(
            TipoDocumento tipo,
            string numero)
        {
            if (tipo == null)
                throw new ArgumentNullException(nameof(tipo));

            string numeroValidado = tipo.ValidarNumero(numero);

            return tipo.Codigo + "|" + numeroValidado;
        }
        // Busca un cliente por tipo y número de documento.
        public Cliente Buscar(
            TipoDocumento tipo,
            string numero)
        {
            string clave = Clave(tipo, numero);

            Cliente cliente;

            return porClave.TryGetValue(clave, out cliente)
                ? cliente
                : null;
        }

        /// <summary>
        /// Devuelve el cliente existente o registra uno nuevo.
        /// </summary>
        public Cliente ObtenerORegistrar(
            TipoDocumento tipo,
            string numero,
            string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException(
                    "El nombre del cliente es obligatorio.");

            nombre = nombre.Trim();

            string clave = Clave(tipo, numero);

            Cliente existente = Buscar(tipo, numero);

            if (existente != null)
            {
                if (!string.Equals(
                    existente.Nombre,
                    nombre,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "El " + tipo.Nombre + " " + numero +
                        " ya está registrado a nombre de \"" +
                        existente.Nombre + "\".");
                }

                return existente;
            }

            // Registrar un cliente nuevo.
            Cliente nuevo = new Cliente(
                tipo,
                numero.Trim(),
                nombre);

            porClave[clave] = nuevo;

            return nuevo;
        }

        // Devuelve todos los clientes ordenados por nombre.
        public List<Cliente> ObtenerTodos()
        {
            return porClave.Values
                .OrderBy(c => c.Nombre)
                .ToList();
        }
    }
}