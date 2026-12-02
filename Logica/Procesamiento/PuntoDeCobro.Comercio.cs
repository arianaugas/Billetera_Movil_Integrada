using System;

namespace Desafio_Estructura
{
    public partial class PuntoDeCobro
    {
        private sealed class PlanComercial
        {
            internal readonly EstadoOperacion Estado;
            internal readonly Resultado Respuesta;
            internal readonly DateTime Fecha;
            internal readonly string Actor;
            internal PlanStock? Stock;
            internal NodoDoble<Transaccion>? Historial;
            internal Nodo<Transaccion>? Pila;
            internal Nodo<Transaccion>? Circular;
            internal Transaccion? Original;
            internal ServicioRedAgencias.PlanAviso? Aviso;
            internal string Motivo = "";
            internal PlanComercial(EstadoOperacion estado, Resultado respuesta, DateTime fecha, string actor)
            { Estado = estado; Respuesta = respuesta; Fecha = fecha; Actor = actor; }
        }
        private PlanComercial? PrepararComercial(Transaccion t)
        {
            if (catalogo == null) return null;
            if (t.Tipo == TipoOperacion.Pago)
            {
                bool conectado = !t.Medio.RequiereConexion() || conexion.HayConexion(t);
                return PrepararPagoComercial(t, reloj.Ahora(), conectado);
            }
            if (t.Tipo != TipoOperacion.Reversa) return null; // Las consultas auditadas no emiten avisos.
            DateTime fecha = reloj.Ahora();
            if (!registro.BuscarPorCodigo(t.CodigoReferencia, out Transaccion original) || original.Tipo != TipoOperacion.Pago)
                return new PlanComercial(EstadoOperacion.Rechazada,
                    Resultado.Error("V10", "No existe un pago con el código " + t.CodigoReferencia + ".", t), fecha, ActorActual)
                    { Motivo = "No existe un pago con el código " + t.CodigoReferencia + "." };
            if (original.Estado != EstadoOperacion.Completada || !abonos.Top(out Transaccion tope) || tope != original)
                return new PlanComercial(EstadoOperacion.Rechazada,
                    Resultado.Error("V10", "Solo se puede revertir el último abono completado.", t), fecha, ActorActual)
                    { Motivo = "Solo se puede revertir el último abono completado." };
            if (original.Venta != null && (!original.Venta.StockAplicado || original.Venta.StockRepuesto))
                throw new InvalidOperationException("La venta no tiene una salida reversible.");
            _ = checked(historial.Cantidad + 1);
            return new PlanComercial(EstadoOperacion.Completada,
                Resultado.Ok("Reversa " + t.Codigo + ": el pago " + original.Codigo + " queda Revertido.", t), fecha, ActorActual)
            {
                Original = original,
                Stock = original.Venta == null ? null : catalogo.Preparar(original.Venta, true, t.Codigo, ActorActual, fecha),
                Historial = new NodoDoble<Transaccion>(t),
                Aviso = red?.PrepararAviso(t, fecha, original)
            };
        }
        private PlanComercial PrepararPagoComercial(Transaccion t, DateTime fecha, bool conectado)
        {
            if (!conectado)
            {
                _ = checked(reintentos.Cantidad + 1);
                return new PlanComercial(EstadoOperacion.Pendiente,
                    Resultado.Ok(t.Codigo + ": sin señal, queda pendiente para reintento.", t), fecha, ActorActual)
                { Circular = new Nodo<Transaccion>(t) };
            }
            Resultado limite = validador.ValidarLimiteDiario(t);
            if (!limite.Exito) return new PlanComercial(EstadoOperacion.Rechazada,
                Resultado.Error(limite.Regla, limite.Mensaje, t), fecha, ActorActual) { Motivo = limite.Mensaje };
            if (t.Venta != null && !catalogo!.Disponible(t.Venta, out string motivo))
                return new PlanComercial(EstadoOperacion.EnRevision,
                    Resultado.Ok(t.Codigo + ": " + motivo, t), fecha, ActorActual) { Motivo = motivo };
            if (t.Venta != null && t.Venta.StockAplicado) throw new InvalidOperationException("La venta ya descontó existencias.");
            if (abonos.EstaLlena()) throw new InvalidOperationException("La pila está llena.");
            _ = checked(historial.Cantidad + 1); _ = checked(abonos.Cantidad + 1);
            return new PlanComercial(EstadoOperacion.Completada,
                Resultado.Ok(t.Codigo + " completado (" + t.Medio + ", S/ " + t.Monto.ToString("F2") + ").", t),
                fecha, ActorActual)
            {
                Stock = t.Venta == null ? null : catalogo!.Preparar(t.Venta, false, t.Codigo, ActorActual, fecha),
                Historial = new NodoDoble<Transaccion>(t),
                Pila = new Nodo<Transaccion>(t),
                Aviso = red?.PrepararAviso(t, fecha)
            };
        }
        private void AplicarComercial(Transaccion t, PlanComercial plan)
        {
            // Compromiso: valores y nodos ya preparados, sin E/S, reservas de memoria o callbacks.
            if (t.FechaHoraInicioAtencion == null) t.FechaHoraInicioAtencion = plan.Fecha;
            t.FechaHoraUltimaAtencion = plan.Fecha; t.AtendidoPor = plan.Actor;
            if (plan.Original != null)
            {
                abonos.Pop(out _);
                Transaccion original = plan.Original;
                original.Estado = EstadoOperacion.Revertida;
                if (original.Venta != null) original.Venta.StockRepuesto = true;
                t.Pagador = original.Pagador; t.Medio = original.Medio; t.Monto = -original.Monto;
            }
            plan.Stock?.Aplicar();
            t.Estado = plan.Estado;
            t.MotivoRevision = plan.Estado == EstadoOperacion.EnRevision ? plan.Motivo : "";
            if (plan.Estado == EstadoOperacion.Rechazada) t.MotivoRechazo = plan.Motivo;
            if (plan.Historial != null) historial.AgregarNodoPreparado(plan.Historial);
            if (plan.Pila != null) abonos.ApilarNodoPreparado(plan.Pila);
            if (plan.Circular != null) reintentos.AgregarNodoPreparado(plan.Circular);
            if (plan.Stock != null && t.Venta != null) t.Venta.StockAplicado = true;
            if (plan.Aviso != null) red!.AplicarAviso(plan.Aviso);
        }
    }
}
