# Justificación de Red de agencias

## Problema y alcance

El desafío exige modelar rutas de sincronización entre agencias con conectividad
intermitente (II.A, p. 1) y conexiones ponderadas con rutas mínimas (Tema 7, p. 3).
La caja comercial existente se interpreta como un punto LOCAL. AGENCIA-B y
CORRESPONSAL son nodos de tránsito simulados; CENTRAL es una receptora de registros.
No se afirma que existan varias sucursales observadas en campo ni ventas/stock por
agencia. La aplicación no es una red bancaria real.

Al confirmar un pago o una reversa se prepara un aviso con contenido congelado.
El pago puede estar Completado mientras el aviso espera una ruta o un acuse.
Enviar información no significa ejecutar otra venta, cobro o reposición de stock.

## Entradas, procesos y salidas

| Entradas | Procesos | Salidas |
| --- | --- | --- |
| Origen y destino | Dijkstra sobre enlaces disponibles | Ruta y suma de tiempos, o sin ruta |
| Enlace seleccionado, tiempo positivo y disponibilidad | Validación y actualización de las dos aristas | Red coherente actualizada |
| Confirmación efectiva de pago/reversa | Preparación y registro de aviso | SYNC asociado al OP original |
| Solicitud de procesamiento y simulación opcional de acuse perdido | Ronda FIFO acotada, ruta vigente, deduplicación y acuse | Recibido o pendiente conservado |

## Por qué un grafo

Una lista de agencias puede guardar sus datos, pero no representa por sí sola
conexiones ni calcula caminos alternativos. Un grafo expresa esas relaciones.
Las listas de adyacencia manuales almacenan los enlaces existentes: O(V + E),
frente al espacio O(V²) de una matriz de todos los pares. La elección principal
responde a la fidelidad al ejemplo manual del profesor. Esta demostración tiene
cinco de las seis conexiones posibles entre cuatro puntos: no se presenta como
una red dispersa ni como prueba de ahorro frente a matrices. Esa ventaja espacial
es relevante en redes con muchas agencias y pocas conexiones, no en todos los casos.

Se conserva la estructura del ejemplo de Semana 14: vértices enlazados con primera
arista, siguiente vértice, distancia, visitado y predecesor; aristas enlazadas con
peso y referencia directa al destino. Se usa una única representación editable
para evitar inconsistencias entre lista y matriz.

## Por qué Dijkstra

El objetivo es minimizar la suma de tiempos positivos, no solo el número de saltos.
BFS no minimiza pesos distintos; DFS no garantiza un mínimo. Prim minimiza un árbol
de conexiones, no el camino entre origen y destino. Floyd para todos los pares no
es necesario en este alcance.

Dijkstra reproduce la selección lineal y relajaciones de `Program.cs`, líneas
328–371. Su tiempo aquí es O(V² + E), no el de una variante con cola de prioridad.
Se utiliza `long`, suma comprobada y resultado explícito para destinos inalcanzables.
El camino se invierte con una pila manual y se presenta en orden origen-destino.

```text
Validar origen y destino
Reiniciar distancias a infinito, visitas y predecesores
Distancia[origen] = 0
Mientras exista un vértice no visitado con distancia finita:
    Elegir linealmente el de menor distancia
    Marcarlo visitado
    Si es el destino, terminar
    Para cada arista disponible hacia un destino no visitado:
        Si costo acumulado mejora su distancia:
            Actualizar distancia y predecesor
Si destino es inalcanzable: devolver "sin ruta"
Apilar predecesores desde destino; desapilar para mostrar el camino
```

## Coherencia de sincronización

El aviso captura SYNC, OP, referencia del pago en reversas, tipo, importe firmado,
autor, fecha, origen LOCAL y destino CENTRAL. No contiene una transacción mutable.
Dos nodos exclusivos lo incorporan al diario y a la cola de envío. Se preparan
antes de retirar solicitudes o aplicar efectos financieros, siguiendo el patrón
local ya existente. Un fallo de preparación no consume un intento de pago ni
desapila o repone stock parcialmente.

En modo integrado, los pagos sin productos utilizan ahora la misma preparación.
Sus reintentos registran también el contador de ciclo y última atención, conservando
la primera atención. El constructor standalone sin catálogo mantiene su ruta previa.

```text
Fijar límite = cantidad pendiente al comenzar
Hasta ese límite:
    Observar frente sin retirarlo
    Calcular su ruta vigente y preparar recepción/valores
    Sin ruta: registrar intento, conservar frente y terminar
    CENTRAL crea una recepción si no existe el SYNC
    Sin acuse simulado: conservar frente y terminar
    Con acuse: marcar recibido y retirar frente
```

FIFO estricto garantiza que la reversa no adelante al aviso del pago previo.
También implica bloqueo de los posteriores cuando falla el primero; es una
decisión explícita, no un requisito literal impuesto por el docente. No hay
temporizador ni circular adicional; la circular de pagos permanece independiente.

La central deduplica por identificador mediante lista manual, con búsqueda O(n).
Cada recepción conserva la referencia al aviso inmutable, no una nueva transacción
ni una copia mutable del pago. El aislamiento se apoya en ese contenido congelado.
No se implementaron replicación financiera, concurrencia, protocolos externos ni
recuperación durable. No se atribuye a este módulo una mejora global de rendimiento.

## Demostración

1. En Ruta mínima, LOCAL→CENTRAL: **5 ms**, pasando por AGENCIA-B.
2. Desactivar AGENCIA-B↔CENTRAL: **8 ms**, pasando por CORRESPONSAL.
3. Desactivar también CORRESPONSAL↔CENTRAL: directa de **9 ms**.
4. Desactivar LOCAL↔CENTRAL: **sin ruta**.
5. Confirmar una venta en Caja: el pago queda Completado y se genera un aviso.
6. Procesar envíos: el aviso queda pendiente y los efectos de caja no cambian.
7. Restaurar un enlace y reintentar: CENTRAL recibe el aviso.
8. Simular pérdida de acuse y volver a intentar: una sola recepción por SYNC.

## Evidencias y límites

`Pruebas/RedAgencias` comprueba lógica/adaptador, caminos simples como oráculo
independiente en 32 combinaciones de enlaces, emisión, FIFO, deduplicación,
permisos, preparación fallida y recuperación. Las 32 combinaciones son las máscaras
de disponibilidad de los cinco enlaces fijos con sus pesos iniciales; no todas las
topologías o pesos posibles. `Pruebas/RedAgenciasUI` ejecuta
eventos WinForms y genera capturas fechadas. Los registros están en
`Evidencias/RedAgencias`, junto a la regresión y compilación correspondientes.

Los datos son sintéticos. No sustituyen bitácora de campo, diagramas del informe
final, aportes del equipo, declaración de IA o sustentación EF. La red reside en
memoria: cambiar de sesión conserva datos, terminar el proceso los elimina.
Las comprobaciones de ventana mínima no cubren todos los DPI ni teclado físico.
El diagrama dibuja enlaces/pesos/disponibilidad procedentes de la misma red; sus
cuatro identificadores y posiciones están fijados en la interfaz. No es un
visualizador general. Los ms son pesos estimados: no ejecutan retardos ni miden latencia.
