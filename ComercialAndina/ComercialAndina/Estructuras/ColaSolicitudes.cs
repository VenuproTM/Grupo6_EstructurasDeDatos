using System;
using System.Collections.Generic;
using System.Linq;
using ComercialAndina.ComercialAndina.Models;

namespace ComercialAndina.ComercialAndina.Estructuras
{
    /// <summary>
    /// Administra las solicitudes comerciales mediante una cola FIFO.
    /// La primera solicitud que ingresa es la primera que se atiende.
    /// </summary>
    public sealed class ColaSolicitudes
    {
        // Almacena las solicitudes pendientes de atención.
        private readonly Queue<Solicitud> elementos =
            new Queue<Solicitud>();

        /// <summary>
        /// Cantidad de solicitudes pendientes.
        /// </summary>
        public int Cantidad
        {
            get { return elementos.Count; }
        }

        /// <summary>
        /// Agrega una solicitud al final de la cola.
        /// </summary>
        public void Encolar(Solicitud solicitud)
        {
            if (solicitud == null)
                throw new ArgumentNullException(nameof(solicitud));

            if (solicitud.Atendida)
                throw new InvalidOperationException(
                    "No se puede agregar una solicitud que ya fue atendida.");

            elementos.Enqueue(solicitud);
        }

        /// <summary>
        /// Retira y devuelve la primera solicitud pendiente.
        /// Devuelve null si la cola está vacía.
        /// </summary>
        public Solicitud AtenderSiguiente()
        {
            if (elementos.Count == 0)
                return null;

            return elementos.Dequeue();
        }

        /// <summary>
        /// Obtiene una copia de las solicitudes pendientes
        /// sin modificar la cola original.
        /// </summary>
        public List<Solicitud> ObtenerPendientes()
        {
            return elementos.ToList();
        }
    }
}