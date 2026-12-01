using System;
using System.Globalization;

namespace Desafio_Estructura
{

    // Filtro de entrada del punto de cobro: revisa las validaciones V1 a V8 y devuelve un Resultado.
    // No guarda ni modifica nada. Consulta el registro para V5 (límite diario), V6 (hora) y V7 (código único).
    // V9 (conexión) y V10 (código de referencia) no están aquí: las aplica PuntoDeCobro al atender.
    public class Validador
    {
        public const decimal TopeBilletera = 500m;
        public const decimal TopeEfectivoTarjeta = 1000m;
        public const decimal LimiteDiarioBilletera = 2000m;

        // V4 en notación postfija: (monto > 0) Y (monto <= tope)
        private const string ReglaMontoPostfija = "monto 0 > monto tope <= Y";

        private readonly RegistroOperaciones registro;
        private readonly EvaluadorPostfijo evaluador = new EvaluadorPostfijo();

        public Validador(RegistroOperaciones registro)
        {
            if (registro == null)
                throw new ArgumentNullException(nameof(registro));

            this.registro = registro;
        }

        // V1, V2, V8, V3, V4 y V5 sobre lo que llega de la interfaz. Se aplica ANTES de crear la Transaccion.
        public Resultado ValidarSolicitud(SolicitudOperacion s, DateTime fecha)
        {
            if (s == null)
                return Resultado.Error("V8", "La solicitud está vacía.");

            // V1: tipo de operación válido
            if (!Enum.IsDefined(typeof(TipoOperacion), s.Tipo))
                return Resultado.Error("V1", "Tipo de operación no reconocido.");

            // Reversa y consulta solo exigen el código del pago referido (V8)
            if (s.Tipo != TipoOperacion.Pago)
            {
                if (string.IsNullOrWhiteSpace(s.CodigoReferencia))
                    return Resultado.Error("V8", "Falta el código del pago referido.");

                return Resultado.Ok("Solicitud válida.");
            }

            // V2: medio de pago autorizado
            if (!Enum.IsDefined(typeof(MedioPago), s.Medio))
                return Resultado.Error("V2", "Medio de pago no autorizado.");

            // V8: datos completos
            if (string.IsNullOrWhiteSpace(s.Pagador))
                return Resultado.Error("V8", "Falta la identificación del cliente.");

            // V3: formato del identificador del pagador
            string pagador = s.Pagador.Trim();
            if (!EsIdentificadorValido(pagador))
                return Resultado.Error("V3", "La identificación debe ser un celular de 9 dígitos que empiece con 9, o un DNI de 8 dígitos.");

            // V4: monto mayor a cero y dentro del tope
            Resultado monto = ValidarMonto(s.Medio, s.Monto);
            if (!monto.Exito) return monto;

            // V5: límite acumulado diario
            return ValidarLimite(pagador, s.Medio, s.Monto, fecha);
        }

        // V6 y V7 sobre la Transaccion ya creada (necesitan su código y su hora). Se aplica antes de registrarla.
        public Resultado ValidarMarcaYCodigo(Transaccion t)
        {
            // V6: marca de tiempo presente y en orden cronológico
            if (t.FechaHoraLlegada == default(DateTime))
                return Resultado.Error("V6", "La operación no tiene marca de tiempo.", t);

            if (registro.UltimaLlegada.HasValue && t.FechaHoraLlegada < registro.UltimaLlegada.Value)
                return Resultado.Error("V6", "La hora de llegada es anterior a la de la última operación registrada.", t);

            // V7: código único
            if (registro.ExisteCodigo(t.Codigo))
                return Resultado.Error("V7", "El código " + t.Codigo + " ya existe en el registro.", t);

            return Resultado.Ok("Marca de tiempo y código válidos.", t);
        }

        // V5 otra vez, sobre una operación ya registrada (al completarla o al reintentarla)
        public Resultado ValidarLimiteDiario(Transaccion t)
        {
            return ValidarLimite(t.Pagador, t.Medio, t.Monto, t.FechaHoraLlegada);
        }



        private Resultado ValidarMonto(MedioPago medio, decimal monto)
        {
            decimal tope = medio.EsBilletera() ? TopeBilletera : TopeEfectivoTarjeta;

            // Se reemplazan "monto" y "tope" por sus valores y se evalúa la postfija con la pila
            string expresion = ReglaMontoPostfija.Replace("monto", monto.ToString())
                                                 .Replace("tope", tope.ToString());

            if (evaluador.Evaluar(expresion))
                return Resultado.Ok("Monto válido.");

            if (monto <= 0m)
                return Resultado.Error("V4", "El monto debe ser mayor a cero.");

            return Resultado.Error("V4", "El monto supera el tope de S/ " + tope.ToString("F0") + " por operación.");
        }

        private Resultado ValidarLimite(string pagador, MedioPago medio, decimal monto, DateTime fecha)
        {
            if (!medio.EsBilletera())
                return Resultado.Ok("Este medio no tiene límite diario.");

            decimal acumulado = registro.AcumuladoDiario(pagador, fecha);

            if (acumulado + monto > LimiteDiarioBilletera)
                return Resultado.Error("V5", "Supera el límite diario de S/ " + LimiteDiarioBilletera.ToString("F0")
                    + " en billeteras (acumulado: S/ " + acumulado.ToString("F2") + ").");

            return Resultado.Ok("Límite diario respetado.");
        }

        private static bool EsIdentificadorValido(string valor)
        {
            if (!SoloDigitos(valor)) return false;

            if (valor.Length == 9) return valor[0] == '9'; // celular
            return valor.Length == 8; // DNI
        }

        private static bool SoloDigitos(string valor)
        {
            if (valor.Length == 0) return false;

            foreach (char c in valor)
            {
                if (c < '0' || c > '9') return false;
            }
            return true;
        }
    }
}