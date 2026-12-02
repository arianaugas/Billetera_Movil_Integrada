using System.Drawing;

namespace BilleteraMovil
{
    /// <summary>
    /// Paleta de la interfaz: azul, rojo y blanco (indicación del docente).
    /// Usar estos mismos códigos HEX en el prototipo de Figma para que coincidan.
    /// </summary>
    public static class Paleta
    {
        public static readonly Color AzulOscuro = ColorTranslator.FromHtml("#163A75"); // encabezado, títulos
        public static readonly Color Azul = ColorTranslator.FromHtml("#1F4E9C");       // botones principales
        public static readonly Color AzulClaro = ColorTranslator.FromHtml("#EAF1FB");  // encabezados de tabla, barras
        public static readonly Color RojoVivo = ColorTranslator.FromHtml("#E8303C");   // inicio del degradado del encabezado
        public static readonly Color Rojo = ColorTranslator.FromHtml("#C62828");       // alertas, rechazos, pendientes
        public static readonly Color Blanco = Color.White;                             // fondo general
        public static readonly Color Texto = ColorTranslator.FromHtml("#1B1B1B");      // texto de lectura
        public static readonly Color Amarillo = ColorTranslator.FromHtml("#FFC20E");   // solo el nombre ALEXANDRA OIL
        public static readonly Color Gris = ColorTranslator.FromHtml("#5B6B82");       // textos de ayuda
    }
}
