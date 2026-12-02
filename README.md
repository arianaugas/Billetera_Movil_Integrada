# Billetera Móvil integrada

Proyecto WinForms independiente y modular. La interfaz está en `Interfaz/`, el puente entre interfaz y lógica en `Adaptador/`, y las estructuras y reglas de negocio en `Logica/`.
`Program.cs` crea una `AplicacionBilletera` compartida y abre `FormLogin`. Después de autenticar,
`FormSistema` muestra los módulos por rol. Ventas reutiliza `FormPrincipal` y el adaptador a `PuntoDeCobro`.
Caja, Pagos y consultas, Pagos pendientes e Historial se abren directamente desde
la barra lateral, sin una cabecera de pestañas comerciales arriba.
`Interfaz/FormPrincipal.resx` contiene los recursos del formulario; `Billetera_Movil_Integrada.csproj` permite compilarlo y ejecutarlo.

Abrir `Billetera_Movil_Integrada.slnx` en Visual Studio, o ejecutar:

```powershell
dotnet run --project Billetera_Movil_Integrada.csproj
```

Requiere Windows y .NET 10. La carga de simulación CSV no está expuesta en este formulario.

## Árbol agregado, sin reemplazar las estructuras

`Logica/Estructuras/ArbolBinarioBusqueda.cs` y `NodoArbol.cs` implementan un ABB manual
por código. `RegistroOperaciones` inserta cada operación una sola vez y consulta el
índice para búsquedas por código, incluidas consultas, reversas y unicidad.

La lista simple conserva el registro cronológico, los acumulados y los indicadores.
La cola FIFO, pila LIFO, lista circular de reintentos y lista doble del historial
mantienen sus responsabilidades. Lista e índice guardan la misma transacción;
completar, rechazar o revertir no requiere reinsertarla.

La inserción rechaza códigos duplicados y nulos/blancos antes de alterar la lista
y su última fecha. Esto endurece las llamadas directas al registro; el flujo normal
ya valida la unicidad con V7. Las consultas conservan `Trim` y comparación ordinal
sin distinguir mayúsculas.

La estructura y la comparación por ramas se basan en `tema a agregar/arboles/`.
Se usan bucles en inserción y búsqueda para evitar recursión profunda. Es un ABB
simple, no AVL: operaciones O(h), O(log n) con altura logarítmica y O(n) en el peor
caso. Los códigos consecutivos pueden degenerarlo; no se garantiza una mejora de
velocidad. No se añadieron eliminación, balanceo, rangos ni recorridos adicionales.

## Consulta inmediata en «Pagos y consultas»

El botón «Consultar operación» llama a `ConsultarOperacion` del adaptador y a
`ConsultarPorCodigo` de la lógica. La búsqueda usa el ABB y muestra código,
cliente, medio, monto, estado y reintentos en la misma pestaña. Es una instantánea
con fecha/hora de lectura: se vuelve a consultar para ver un estado posterior.
Cambiar el código o fallar la búsqueda elimina los datos anteriores.

Esta lectura no crea una transacción, consume códigos, encola, registra ni altera
indicadores, acumulados, conexión, tiempos de espera, pila, historial o reintentos.
Puede consultar pagos en cualquier estado; códigos blancos, inexistentes o de
operaciones que no sean pagos producen una respuesta de error sin registrar nada.

Pagos y reversas conservan la atención FIFO; la reversa sigue respetando el tope
de la pila. Por compatibilidad, las APIs anteriores `Recibir`/`RegistrarOperacion`
todavía permiten consultas auditadas encoladas. Solo esas consultas incrementan
los contadores de operaciones y consultas del flujo antiguo; el botón ya no las
genera. La interfaz no accede a nodos ni recibe la transacción mutable: el
adaptador entrega una nueva `OperacionVista`.

## Solicitar reversa del último abono

«Revertir último abono» obtiene una lectura nueva de la pila y propone su primer
elemento, sin utilizar el código escrito para consultar ni la fila seleccionada.
Confirma código, cliente e importe; la respuesta predeterminada es No.
Pila vacía, No o cerrar la confirmación no crean una solicitud ni consumen códigos.

Aceptar envía una solicitud a Caja con el código del pago mostrado, no aplica
la reversa inmediatamente. La referencia queda fija desde antes del diálogo:
al atender se vuelve a comprobar que ese pago siga siendo el tope. Si otro pago
se completó antes, se rechaza sin revertir ese otro pago ni cambiar la referencia.
Dos solicitudes del mismo abono pueden encolarse: después de ejecutar la primera,
la segunda se rechaza. Para revertir el siguiente abono, solicitarlo después de
atender la primera reversa.

La UI nunca hace `Pop`: el motor mantiene FIFO, validación LIFO, importe negativo,
historial, reposición de stock y aviso de reversa. La consulta sigue usando el ABB.
La lectura existente `ObtenerPila` materializa O(n) vistas; este cambio de interfaz
no convierte esa lectura en una consulta O(1) ni cambia las estructuras.

## Cancelar una solicitud todavía en cola

En Caja, selecciona una fila y pulsa «Cancelar seleccionada». La lógica busca
por el código de esa solicitud en el ABB y exige `EnCola` o `EnRevision`. Marca
`Cancelada` sin generar otro código, borrar registros, tomar hora de atención
ni modificar montos, pila, historial o reintentos.

Cancelar una solicitud de reversa deja intacto el pago referido. Los pagos
completados requieren reversa; los pendientes de conexión no son cancelables
en esta versión. Una segunda cancelación o un código inexistente produce error.

«Por atender» cuenta solo solicitudes EnCola. En la interfaz comercial,
Caja también muestra filas EnRevision identificadas, sin contarlas como cola activa.
La cola física
conserva los nodos cancelados hasta que una llamada a `AtenderSiguiente` los
retira por el frente y continúa con la siguiente activa. Esto mantiene FIFO,
sin eliminación de nodos intermedios. Puede haber nodos cancelados al final
hasta una futura atención; no se promete liberación inmediata de su memoria.
Retirar ese nodo de cola no libera la transacción conservada en registro y ABB.

El registro y el ABB conservan las solicitudes canceladas. Los totales recibidos
—incluido «Pagos»— no disminuyen; no representan solo pagos completados.
Canceladas no suman acumulados, confirmados ni rechazados. Una cancelación
antes de atender no aporta espera; si se cancela desde EnRevision, se conserva
la primera atención ya registrada y su métrica histórica de espera. Un pago
cancelado puede consultarse y muestra `Cancelada`; la consulta inmediata sigue
limitada a pagos, no a solicitudes de reversa o consultas auditadas.

## Integración comercial de SistemApp

La aplicación final y su diseño lateral están en esta carpeta. SistemApp se
conserva como fuente; no se importó su motor SQL ni se modificó su base.
Por decisión del usuario, TODO se almacena en memoria, sin SQLite. Cerrar sesión
conserva la caja mientras la aplicación siga abierta; cerrar el proceso elimina
usuarios creados, productos, operaciones y stock de esta demostración.

Credenciales ficticias iniciales:

| Usuario | Contraseña demo | Acceso |
| --- | --- | --- |
| `admin` | `Admin123*` | Dashboard, Usuarios, Productos, Inventario, Caja, Pagos y consultas, Pagos pendientes, Historial y Red de agencias |
| `ventas` | `Ventas123*` | Caja, Pagos y consultas, Pagos pendientes e Historial compartido |
| `almacen` | `Almacen123*` | Registrar productos e Inventario |

Las contraseñas se protegen con PBKDF2-SHA256, salt aleatorio y comparación en
tiempo constante, de .NET y expresamente autorizados. Son cuentas de pruebas,
no credenciales adecuadas para un despliegue real. Los servicios comprueban
sesión vigente, usuario activo y rol; esconder botones no es la autorización.
Editar/desactivar productos y gestionar usuarios corresponde al administrador.
El alcance administrativo incluye crear/listar/activar usuarios y registrar
productos. El administrador puede editar nombre, marca, categoría, precio y
stock mínimo; activar/desactivar conserva esos datos. No se incorporó edición
de roles/contraseñas.

Seleccionar un producto carga sus datos y muestra el stock actual bloqueado.
Mientras se edita, Registrar está deshabilitado. «Salir de edición», junto a
Editar, limpia los campos y la selección, y habilita Stock inicial para una
nueva alta. Almacén puede consultar la selección y salir para registrar, pero
no editar. Las existencias actuales se ajustan mediante Inventario, no mediante
la edición de metadatos. Refrescar conserva la identidad del producto en edición.
Refrescar, navegar o activar/desactivar recarga los datos guardados y descarta
cambios aún no guardados; volver a clicar la misma fila no sobrescribe el borrador.

Al registrar desde Productos se exige completar nombre, marca y categoría,
y que precio, stock inicial y stock mínimo sean mayores que cero, según
autorización del usuario. Un dato incompleto muestra una alerta y no consume
un código ni crea un producto. Esta vía de alta completa conserva las APIs
anteriores y los ejemplos sin migrarlos; no modifica las reglas de edición.

Las tablas de Red de agencias permiten arrastrar los bordes de columnas para
ajustar su ancho y disponen de scroll horizontal. Los anchos se conservan al
refrescar dentro de la misma sesión del módulo; no se guardan entre reinicios.
Solo cambia la presentación: registros y algoritmos de red no se editan.

### Productos y boletas

El catálogo, carrito y detalles utilizan listas enlazadas manuales. El carrito
permite cantidades y número variable de productos; quitar una línea utiliza
eliminación por enlaces. El total se calcula en lógica. El OP identifica el
pago/venta; cada producto conserva un código distinto y estable.

Los detalles aceptados congelan código, nombre, cantidad, precio y subtotal.
Editar el catálogo no modifica esos detalles, incluso si el pago está pendiente;
el carrito aún no aceptado y las ventas nuevas utilizan los datos vigentes.
El historial mantiene su lista doble, añade autor y ejecutor y presenta todos
los productos de la boleta seleccionada. Una reversa muestra el detalle del pago
original y repone sus cantidades sobre el stock actual, sin reactivar productos.

### Stock y revisión manual

No hay reservas de stock. Al confirmar o reintentar tras recuperar conexión se
consulta el catálogo local compartido actual, en memoria. Si alguna línea no
tiene stock o está inactiva, la venta pasa a `EnRevision`: sin descuentos,
historial financiero ni abono.
La venta sale de pendientes y aparece en Caja, separada de `Por atender`.

Selecciona la fila `EnRevision` y pulsa «Reaprobar seleccionada» cuando el stock
sea suficiente, o «Cancelar seleccionada». Reaprobar conserva OP, detalle,
llegada y autor; vuelve al final de FIFO sin duplicar registro ni ABB. Vuelve a
validar stock al atender: no garantiza disponibilidad mientras espera.
Cancelar sigue sin permitirse para pagos `Pendiente` por conexión.

La primera hora de atención se conserva para la espera original; se registran
la reaprobación y la última atención por separado. Los reintentos acumulados se
conservan y los del ciclo se reinician al reaprobar; cada ciclo admite tres
fallos de conexión. Los pagos sin productos conservan sus reglas financieras.
En modo integrado ahora preparan avisos y registran también reintentos de ciclo
y última atención; solo el modo standalone conserva la ruta anterior sin red.

### Coordinación local

Las ventas y reversas preparan primero valores, resultados y nodos distintos
para movimientos, historial y pila. Solo después retiran la
solicitud y aplican enlaces/asignaciones, sin E/S ni callbacks. Un fallo de
preparación conserva cola/circular e intentos. Las primitivas internas de nodos
preparados no están disponibles para UI; sus métodos públicos anteriores siguen
creando nodos y conservan FIFO/LIFO/capacidad.

Esto es coherencia local en una ejecución secuencial, no persistencia ni una
transacción distribuida. No garantiza recuperación ante terminación del proceso,
concurrencia externa o un fallo fatal de memoria.

### Grafos: Red de agencias reincorporada con autorización

El administrador tiene un acceso lateral **Red de agencias**, separado del Dashboard.
Es una simulación de comunicación: LOCAL representa la caja actual, AGENCIA-B y
CORRESPONSAL son puntos de tránsito, y CENTRAL registra avisos. No hay stock,
usuarios ni cajas independientes por agencia, servidor real o comunicación bancaria.

`Logica/Estructuras/GrafoAgencias.cs` conserva vértices y aristas enlazados manualmente
según `tema a agregar/grafos/7. Grafos/Grafos/Program.cs`. La red es no dirigida;
cada enlace tiene dos aristas coherentes, tiempo positivo de 1 a 1.000.000 ms y
disponibilidad separada. Se pueden editar tiempos/disponibilidad, no agregar o
eliminar agencias desde la interfaz. Los tiempos iniciales son sintéticos.

Dijkstra selecciona linealmente el mínimo no visitado y relaja aristas disponibles,
con referencias directas a sus destinos. Reinicia distancias, visitas y predecesores
por consulta. Una pila manual invierte los predecesores para presentar origen→destino.
Tiempo **O(V² + E)** y representación **O(V + E)**; no se utiliza cola de prioridad
ni se atribuye la complejidad de una implementación optimizada distinta.

El módulo tiene Conexiones (diagrama/tabla), Ruta mínima, Avisos y reintentos y
Recibidos en CENTRAL. La red inicial calcula LOCAL→AGENCIA-B→CENTRAL en 5 ms,
frente a la directa de 9 ms. Si cae B↔CENTRAL, utiliza CORRESPONSAL en 8 ms.
Si CENTRAL queda aislada, informa sin ruta.

Pagos y reversas confirmados, incluidos pagos sin productos y confirmados mediante
reintento, generan un aviso identificado SYNC. Registro en cola, consulta, rechazo,
cancelación y revisión no generan confirmaciones. El contenido (OP, referencia
original, tipo, importe, autor, fecha, origen y destino) se captura inmutable;
los estados/intentos de envío se conservan por separado.

Historial/pila/stock y los dos nodos exclusivos del aviso se preparan antes del
compromiso. Un fallo técnico de preparación conserva la solicitud/pendiente sin
efectos parciales. La caída de enlaces no impide confirmar localmente un pago.
El envío ocurre solo al pulsar **Procesar envíos / Reintentar**: no durante el cobro.

Una cola manual independiente conserva FIFO. Cada ronda se limita a los pendientes
iniciales y se detiene si falla el frente; los posteriores quedan bloqueados hasta
su acuse. No rota ni descarta avisos tras tres fallos. No utiliza la circular de
pagos, que conserva su función anterior. CENTRAL deduplica por SYNC usando una
lista manual: no ejecuta cobros ni repone existencias. Una casilla simula la pérdida
del primer acuse; el aviso queda pendiente hasta otro intento, sin duplicar recepción.
La deduplicación es lineal: no se declara optimización global ni tolerancia durable.

La autorización se verifica en el adaptador mediante el servicio de usuarios, no
solo ocultando el menú. Ventas genera avisos automáticamente al confirmar, pero no
administra la red. Cerrar sesión conserva red/pendientes; cerrar el proceso los pierde.

La integración responde a `Desafio/Desafio_CIIN1190P.pdf`, II.A, p. 1 y II.C/Tema 7,
p. 3. Implementar este módulo no certifica toda la EF ni sustituye campo/informe final.
Justificación, pseudocódigo y demostración: `Documentacion/RedAgencias.md`.
Pruebas reproducibles desde la raíz:

```powershell
dotnet run --project Pruebas/RedAgencias/RedAgencias.csproj
dotnet run --project Pruebas/RedAgenciasUI/RedAgenciasUI.csproj -- Evidencias/RedAgencias
```

## Evidencias de pruebas

`../Evidencias/Fusion/` conserva resultados fechados, capturas, fuentes de los
auxiliares y manifest de versión. La comparación ilustrativa de ABB/lista puede
repetirse desde la raíz:

```powershell
dotnet run --project Pruebas/ComparacionEstructuras/ComparacionEstructuras.csproj -c Release
```

Los códigos consecutivos pueden degradar el ABB; las mediciones no permiten
declarar la solución globalmente optimizada. Las pruebas técnicas no sustituyen
observación de campo, informe, diagramas o sustentación EF.

## Navegación y colores

Administrador tiene nueve accesos laterales: Dashboard, Usuarios, Productos,
Inventario, Caja, Pagos y consultas, Pagos pendientes, Historial y Red de agencias. Ventas tiene
los cuatro accesos comerciales; Almacén conserva Productos e Inventario.
No existe un botón intermedio «Ventas» que obligue a usar pestañas superiores.

Las cuatro páginas originales se conservan en la misma instancia del formulario.
El contenedor recorta solo sus encabezados, respetando resumen y actividad.
Cambiar entre esas secciones no crea otro carrito ni procesa operaciones.
Inventario conserva sus pestañas internas. Dashboard muestra solamente su
resumen comercial, sin la antigua pestaña de red.
La nueva simulación se abre únicamente desde Red de agencias.

Las superficies comerciales son blancas. Las tablas nuevas no marcan
automáticamente la primera fila: al seleccionar una fila se usa un azul claro
visible. Las acciones sobre filas requieren selección visible, no solo CurrentRow.
La carga de Productos no rellena campos automáticamente con un registro distinto.

El fondo blanco no significa que una función esté activada o desactivada.
Los permisos, los controles de solo lectura y el total calculado permanecen
como antes. Las pruebas de este ajuste están en `../Evidencias/Navegacion/`.

## Resumen del Dashboard

La página Resumen muestra ocho tarjetas: pagos recibidos, confirmados vigentes,
revertidos, solicitudes en cola, pendientes de conexión, revisión manual,
importe neto y productos activos con stock bajo. Son indicadores relacionados,
no una partición exhaustiva del total recibido.

El importe neto suma el historial financiero completo: original positivo y
reversa negativa una sola vez. Las alertas incluyen productos activos con
`Stock <= Minimo`, mostrando código, nombre, stock y mínimo; si no hay alertas
se presenta un mensaje de estado normal.

`DashboardVista` entrega copias de lectura para la interfaz. El método de texto
`ResumenDashboard()` continúa disponible con el mismo formato. No se cambiaron
reglas, permisos, importes, stock ni operaciones al rediseñar estas tarjetas.
La página es adaptable a cuatro o dos columnas y dispone de desplazamiento.

Las evidencias de `../Evidencias/Dashboard/` corresponden al rediseño previo.
La retirada posterior fue una etapa histórica documentada en `../Evidencias/RetiroGrafos/`.
Ahora la red se reincorporó como módulo lateral independiente: `../Evidencias/RedAgencias/`.
El Dashboard sigue sin red y mantiene tarjetas, alertas y desplazamiento.
