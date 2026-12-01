using System;
using System.Linq;
using System.Windows.Forms;
using ComercialAndina.ComercialAndina.Maestros;

namespace ComercialAndina.ComercialAndina.Forms
{
    /// <summary>
    /// Administra los controles de tipo y número de documento.
    /// </summary>
    internal static class DocumentoUI
    {
        public static void LlenarTipos(ComboBox combo)
        {
            if (combo == null)
                throw new ArgumentNullException(nameof(combo));

            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Items.Clear();

            foreach (TipoDocumento tipo in Catalogos.TiposDocumento)
                combo.Items.Add(tipo);

            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        public static void AplicarTipo(
            ComboBox combo,
            TextBox numero,
            Label etiqueta)
        {
            if (combo == null)
                throw new ArgumentNullException(nameof(combo));

            if (numero == null)
                throw new ArgumentNullException(nameof(numero));

            if (etiqueta == null)
                throw new ArgumentNullException(nameof(etiqueta));

            TipoDocumento tipo = combo.SelectedItem as TipoDocumento;

            numero.Clear();

            if (tipo == null)
            {
                numero.MaxLength = 0;
                etiqueta.Text = "N° de documento:";
                return;
            }

            numero.MaxLength = tipo.Longitud;

            etiqueta.Text =
                "N° de " + tipo.Nombre +
                " (" + tipo.Longitud + " dígitos):";
        }

        public static void SoloDigitos(TextBox txt)
        {
            if (txt == null)
                throw new ArgumentNullException(nameof(txt));

            txt.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) &&
                    (e.KeyChar < '0' || e.KeyChar > '9'))
                {
                    e.Handled = true;
                }
            };

            txt.TextChanged += (s, e) =>
            {
                string limpio = new string(
                    txt.Text.Where(c => c >= '0' && c <= '9').ToArray());

                if (limpio != txt.Text)
                {
                    int posicion = txt.SelectionStart;

                    txt.Text = limpio;

                    txt.SelectionStart =
                        Math.Min(posicion, limpio.Length);
                }
            };
        }
    }
}