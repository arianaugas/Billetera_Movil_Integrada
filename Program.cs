using System;
using System.Windows.Forms;

namespace BilleteraMovil
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // El estado compartido vive fuera de los formularios y de las sesiones.
            var aplicacion = new Desafio_Estructura.AplicacionBilletera();
            Application.Run(new FormLogin(aplicacion));
        }
    }
}
