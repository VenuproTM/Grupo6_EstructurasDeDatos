using System;
using System.Collections.Generic;
using System.Linq;
using ComercialAndina.ComercialAndina.Models;

namespace ComercialAndina.ComercialAndina.Estructuras
{
    /// <summary>
    /// Administra el historial de reversas comerciales mediante
    /// una pila LIFO (Last In, First Out).
    /// </summary>
    public sealed class PilaReversas
    {
        // Almacena las reversas registradas.
        private readonly Stack<Reversa> elementos =
            new Stack<Reversa>();

        /// <summary>
        /// Cantidad de reversas almacenadas.
        /// </summary>
        public int Cantidad
        {
            get { return elementos.Count; }
        }

        /// <summary>
        /// Agrega una reversa a la cima de la pila.
        /// </summary>
        public void Apilar(Reversa reversa)
        {
            if (reversa == null)
                throw new ArgumentNullException(nameof(reversa));

            elementos.Push(reversa);
        }

        /// <summary>
        /// Consulta la última reversa registrada
        /// sin eliminarla de la pila.
        /// </summary>
        public Reversa VerUltima()
        {
            if (elementos.Count == 0)
                return null;

            return elementos.Peek();
        }

        /// <summary>
        /// Obtiene una copia del historial de reversas,
        /// desde la más reciente hasta la más antigua.
        /// </summary>
        public List<Reversa> ObtenerHistorial()
        {
            return elementos.ToList();
        }
    }
}