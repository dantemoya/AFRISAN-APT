# Baterías de integración del 08/11 · reparación del 28 y 29/11/2026

Resultados de las baterías del 08/11 (`MODULOS_2026_11_08/Validar-Modulos.ps1` y
`PERSISTENCIA_2026_11_02/validar_api.mjs` con sus seis suites), puestas al día con los cambios del 15 al
28/11. Los resultados y capturas del 08/11 se conservan sin cambios en sus carpetas; los de esta
ejecución están aquí.

## Por qué fallaban

Desde D-48 (16/11) la API exige la foto de la balanza en todo pesaje. `validar_api.mjs` daba de alta
cilindros con `pesoInicialGr` y sin `foto`, y la API respondía `400 Adjunta la foto de la balanza con el
peso inicial.`, así que todas las suites se detenían antes de su primera comprobación propia.

## Qué se cambió en las baterías

| Cambio | Motivo | Archivos |
| --- | --- | --- |
| La base embebida aplica también las migraciones 11 y 12 | La API actual usa sus columnas, secuencias y disparadores | `validar_api.mjs` |
| Foto de la balanza en toda alta con peso y en cada recepción de Bodega | D-48 | `validar_api.mjs`, `validar_local.mjs`, `validar_mantenedores.mjs`, `MANTENEDORES_BAJAS_2026_11_08/validar_pantallas.mjs`, `validar_control.mjs` |
| Solicitante, prioridad y fecha programada (mañana en Chile) al crear cada OT | D-49 | `validar_api.mjs`, `validar_local.mjs`, `validar_mantenedores.mjs`, `validar_control.mjs` |
| La rectificación pendiente se resuelve antes de que Bodega apruebe, y se comprueba ese rechazo (409); el bloqueo del Autorizador se prueba con la rectificación siguiente | D-41 (15/11, migración 11): Bodega ya no aprueba con rectificaciones pendientes | `validar_rectificaciones.mjs`, `validar_api.mjs` |
| El socket de PGlite admite 4 conexiones en vez de 1 | Con 1, una conexión nueva que llegaba antes de que se procesara el cierre de la anterior se cortaba (HTTP 503 intermitente) | `validar_api.mjs` |
| Se retiró `AFRISAN_TEST_POWERBI` | D-51: ya no existe el módulo Power BI | `validar_api.mjs` |
| `AFRISAN_CARPETA_RESULTADOS` (opcional): informes y capturas a otra carpeta | Generar esta carpeta sin reemplazar la evidencia del 08/11 | `validar_api.mjs`, `validar_local.mjs`, los dos `validar_pantallas.mjs`, `GRAFICOS_2026_11_28/validar_graficos.mjs` |
| `AFRISAN_NAVEGADOR` (opcional): ruta de un navegador Chromium | En este PC no está el Chromium de Playwright | `validar_local.mjs` y los dos `validar_pantallas.mjs` |

Los códigos cortos (D-47) no requirieron cambios: las baterías usan los códigos que devuelve la API.
Las comprobaciones que el 28/11 pasaron de Power BI a `GET /api/v1/graficos` (en `validar_rectificaciones.mjs`
y `validar_control.mjs`) se ejecutaron por primera vez y pasan.

PGlite sigue atendiendo una consulta a la vez: la cola de pglite-socket no mezcla las transacciones de
conexiones distintas.

## Defecto encontrado y corregido: DEF-17

La suite sin conexión (`AFRISAN_TEST_LOCAL`) encontró un defecto real de la web. Desde la reconexión automática
del 12/11, al volver la red la web llevaba a `/acceso` a quien trabajaba sin conexión, aunque su sesión
siguiera vigente. `SesionService.InicializarAsync` aplicaba primero una sesión vacía, y las rutas protegidas
redirigían en ese instante.

- **Corrección:** la sesión resultante se aplica una sola vez, al final
  (`03_CODIGO/Afrisan.Nuevo.Web/Services/SesionService.cs`).
- **Prueba de regresión:** `ReconexionSesionTests` (dos pruebas xUnit). Con el código anterior, la prueba de
  reconexión falla; con la corrección pasan las 484 de la solución.
- **Reproducción aislada** con la API real, la web publicada y Edge: antes de la corrección, la pestaña pasaba
  de `/ordenes` a `/acceso` 1,2 s después de volver la red. Después se queda en `/ordenes`, aunque la web sí
  reconecta (hubo 3 consultas a `/entorno`).
- **Pendiente:** publicarla en Azure.

## Resultados (29/11/2026, 17:54 a 17:57)

`Validar-Modulos.ps1 -OmitirDependencias` terminó con «Validación completa. No se usaron datos ni
credenciales de Supabase.» (203 s, incluida la compilación).

| Suite | 08/11 | 29/11 | Informe |
| --- | --- | --- | --- |
| Usuarios | 60 | 60 | [resultados_usuarios.json](resultados_usuarios.json) |
| Rectificaciones | 67 | 70 (1 rechazo y 2 comprobaciones nuevas por D-41) | [resultados_rectificaciones.json](resultados_rectificaciones.json) |
| Trabajo sin conexión y pantallas de rectificación | 50 | 50 | [resultados_local.json](resultados_local.json) |
| Storage y migración de evidencias | 56 | 56 | [resultados_storage.json](resultados_storage.json) |
| Mantenedores y bajas, con pantallas | 126 | 126 | [resultados_mantenedores.json](resultados_mantenedores.json) |
| Costos y límites, con pantallas | 137 | 136 (3 de Power BI menos, 2 de gráficos más) | [resultados_control.json](resultados_control.json) |
| Módulo de gráficos (`validar_graficos.mjs`) | — | 55 | [resultados_graficos.json](resultados_graficos.json) |
| Pruebas xUnit (`dotnet test AFRISAN.slnx`) | — | 484 | — |

Capturas: [trabajo sin conexión sincronizado](offline_sincronizado.png),
[rectificación aprobada](rectificacion_aprobada.png), [mantenedores](mantenedores_administrador.png),
[bajas](bajas_administrador.png), [costos](costos_administrador.png), [límites de Bodega](limites_bodega.png)
y [límites en el celular](limites_movil.png).

Antes, cada suite se ejecutó por separado con `node`, y Rectificaciones tres veces seguidas para confirmar
que el corte de conexiones no se repetía.

## Cómo repetir

Desde la raíz del repositorio, después de `dotnet build AFRISAN.slnx`:

```powershell
$env:AFRISAN_CARPETA_RESULTADOS = 'AFRISAN_NUEVO\04_SEGUIMIENTO\BATERIAS_2026_11_28'
$env:AFRISAN_NAVEGADOR = 'C:\Program Files (x86)\Microsoft\EdgeCore\156.0.4314.58\msedge.exe'
& .\AFRISAN_NUEVO\04_SEGUIMIENTO\MODULOS_2026_11_08\Validar-Modulos.ps1 -OmitirDependencias
```

- Sin `AFRISAN_CARPETA_RESULTADOS`, los informes y capturas reemplazan los del 08/11 en sus carpetas fechadas.
- `AFRISAN_NAVEGADOR` solo hace falta si no está el Chromium de Playwright. Sin `-OmitirDependencias`, el
  ejecutor lo instala (descarga). La ruta de EdgeCore cambia cuando Edge se actualiza.
- Una suite sola, por ejemplo: `$env:AFRISAN_TEST_RECTIFICACIONES = '1'` y luego
  `node AFRISAN_NUEVO/04_SEGUIMIENTO/PERSISTENCIA_2026_11_02/validar_api.mjs` (con `dotnet` en el PATH).
- Si el resultado del ejecutor se redirige dentro de PowerShell 5.1 (`*>`), la salida de error de node se
  vuelve un error que lo detiene. Para guardarla en un archivo, ejecutarlo con
  `powershell.exe -File … > archivo 2>&1`.

## Lo que no se probó

- **Chromium de Playwright:** no está instalado en este PC, y descargarlo requiere autorización. Las pantallas
  se probaron con Edge 156 (EdgeCore), también basado en Chromium.
- **Supabase:** el proyecto está pausado desde el 27/11. Todo corrió en PostgreSQL embebido (PGlite), que
  atiende una consulta a la vez y no reemplaza una prueba de concurrencia con PostgreSQL real.
- **Azure:** la corrección de DEF-17 aún no se publica.
- `DEFECTOS_2026_11_16/validar_defectos.mjs` y `GRAFICOS_2026_11_28/validar_graficos.mjs` siguen con el socket
  de una conexión. Esta vez pasaron, pero pueden sufrir el mismo corte intermitente.
- El 28/11, el PC se suspendió durante una corrida de Storage (00:53 a 12:47). El token de 2 horas venció y la
  corrida falló con 401; repetida, pasó.
