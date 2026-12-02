using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilleteraMovil
{
    internal sealed class DashboardControl : UserControl, IModuloComercio
    {
        private readonly ProcesadorTransacciones servicio;
        private readonly ResumenDashboardControl resumen = new ResumenDashboardControl();
        internal DashboardControl(ProcesadorTransacciones servicio)
        {
            this.servicio = servicio; Dock = DockStyle.Fill; BackColor = Color.White;
            var acciones = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White,
                FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8, 2, 8, 0) };
            acciones.Controls.Add(UiComercio.Boton("Actualizar indicadores", Actualizar));
            Controls.Add(resumen);
            Controls.Add(acciones);
            Controls.Add(UiComercio.Titulo("Dashboard · Resumen de ventas e inventario"));
            Actualizar();
        }
        public void Actualizar()
        {
            resumen.Mostrar(servicio.ObtenerResumenDashboard());
        }
    }
}
