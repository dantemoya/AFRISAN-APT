# Módulo de gráficos de AFRISAN

**Decisión D-51 (28/11/2026):** el módulo Power BI se reemplaza por gráficos propios dentro de
la aplicación. La API agrega los registros en PostgreSQL y la web los dibuja con componentes SVG
hechos para AFRISAN. No se usa Power BI, ni una biblioteca de gráficos, ni ningún servicio externo.

| Antes (Power BI, G08) | Ahora (gráficos propios) |
| --- | --- |
| Informe PBIP que había que actualizar y guardar en Power BI Desktop, y publicar con una licencia que la cuenta gratuita no tiene | Gráficos en `/graficos`, siempre con los datos del momento |
| Token de 30 días escrito dentro del proyecto descargado (riesgo aceptado en D-32) | Sesión normal de 2 horas; los tokens antiguos de Power BI se rechazan |
| Exportación de siete tablas con filas (ZIP con CSV o JSON) | La API entrega solo totales agregados; no sale ninguna fila |
| Demostración con un enlace público de Microsoft dentro de un `iframe` | Sin `iframe`: la CSP de la web ya no permite marcos de `app.powerbi.com` |

## Uso

Menú **Gráficos**, para **Administrador** y **Jefatura**, en la instalación con PostgreSQL (como
Costos y Límites). Las direcciones anteriores `/power-bi`, `/power-bi/operativo` y
`/power-bi/demo` llevan a `/graficos`.

Los filtros van en una sola fila, arriba de todo, y se aplican a **todos** los gráficos:
período (con atajos de 7, 30 y 90 días y 12 meses), sucursal, refrigerante y técnico. Sin fechas
se muestran los últimos 30 días hasta hoy, en hora de Chile.

| Sección | Contenido |
| --- | --- |
| Indicadores | Cilindros al corte (y sin pesaje), OT abiertas (con cerradas y anuladas), kg instalados, retirados pendientes de recepción, incidencias abiertas (y registradas) y costo del refrigerante en CLP |
| Actividad en el período | Columnas por día, semana o mes para una medida a la vez: kg instalados, OT creadas, incidencias o costo CLP |
| Inventario al corte | Cilindros por estado, por ubicación y por refrigerante |
| Órdenes de trabajo | OT por estado, por sucursal y por técnico |
| Refrigerante | Kg solicitados, autorizados e instalados por refrigerante |
| Consumo por sucursal | Kg instalados por sucursal, con un color por empresa cliente, junto a los kg solicitados; por semana o por mes (D-45) |
| Valoración de refrigerante | Kg valorados, operaciones valoradas, valoraciones sin conversión a CLP y costo CLP por refrigerante |

La agrupación de la serie se sugiere según el largo del período: por día hasta 31 días, por
semana hasta 26 semanas y por mes desde ahí. Se puede cambiar; «Día» solo se ofrece hasta 92
días. Un período que empieza o termina a mitad de semana o de mes se informa con sus días reales.

## Definiciones

Son las mismas reglas de la vista previa de Power BI, que se conservan sin cambios.

| Indicador | Regla |
| --- | --- |
| Cilindros | Estado actual al corte, con los filtros de sucursal, gas y técnico custodio. No usa las fechas |
| OT abiertas, cerradas y anuladas | Estado actual de las OT creadas en el período. Una OT `Anulada` no es abierta ni cerrada (D-44) |
| Kg instalados | Peso neto del cilindro al instalarlo, en operaciones `Registrada` confirmadas en el período |
| Retirados pendientes | Reemplazos confirmados en el período cuyo cilindro retirado aún no tiene recepción de Bodega |
| Incidencias | Registradas en el período; abiertas son las que no tienen revisión. Con filtro de gas, cuentan las OT que pidieron ese gas |
| Kg solicitados y autorizados | Detalle de las OT no anuladas creadas en el período |
| Consumo por sucursal (D-45) | Kg instalados por fecha de confirmación (la regla de los límites) y kg solicitados por fecha de creación de la OT; semanas de lunes a domingo |
| Costo CLP | Suma del total en CLP guardado en cada valoración de refrigerante del período. Las valoraciones sin conversión a CLP no suman y se cuentan aparte. No representa facturación |

Los pesos usan `PesajeVigente`: si una corrección de peso se aprobó, vale el peso corregido. Las
marcas horarias se guardan en UTC y los días se cuentan en hora de Chile. Los estados y los
pendientes son los del momento de la consulta; no se reconstruyen a una fecha pasada.

## API

`GET /api/v1/graficos?desde=yyyy-MM-dd&hasta=yyyy-MM-dd&sucursalId=…&refrigeranteId=…&tecnicoId=…`

- Solo **Administrador** y **Jefatura** (403 para los demás roles, 401 sin sesión). Responde
  `Cache-Control: no-store`.
- Todos los parámetros son opcionales. Un rango invertido o un identificador menor que 1
  responden 400.
- La respuesta (`GraficosResponse`) trae los indicadores, los grupos de cada gráfico, los totales
  por día (`porDia`, solo días con registros), el consumo por sucursal y las opciones de los filtros.
- Las consultas corren en una sola transacción `REPEATABLE READ, READ ONLY` con el rol
  `afrisan_api` y los permisos que ya tenía: no hace falta una migración nueva.
- En modo memoria la ruta no se publica.

Diagnóstico sin iniciar HTTP ni modificar datos (muestra solo totales):

```powershell
dotnet run --project AFRISAN_NUEVO/03_CODIGO/Afrisan.Nuevo.Api --launch-profile http -- --verificar-graficos
```

## Cómo está hecho

| Pieza | Archivo |
| --- | --- |
| Contratos y cálculos de las series y del eje | `Afrisan.Nuevo.Contratos/Graficos.cs` (`GraficosCalculo`) |
| Consultas SQL | `Afrisan.Nuevo.Api/Graficos/PgGraficos.cs` |
| Ruta de la API | `Afrisan.Nuevo.Api/Graficos/GraficosEndpoints.cs` |
| Página | `Afrisan.Nuevo.Web/Pages/Graficos.razor` |
| Componentes | `Afrisan.Nuevo.Web/Shared/`: `GraficoBarras`, `GraficoBarrasAgrupadas`, `GraficoSerie` y `GraficoConsumoSucursal` |
| Ancho real y teclado | `Afrisan.Nuevo.Web/wwwroot/js/graficos.js` |

- **Sin estilos en línea.** La geometría va en atributos SVG y los colores en clases de `app.css`,
  así la CSP puede quedar en `style-src 'self'` (plan de mitigación de la CSP). La prueba
  `SinEstilosEnLineaTests` revisa también los componentes nuevos.
- **Columnas en píxeles reales.** `graficos.js` informa el ancho del contenedor con un
  `ResizeObserver`; el texto del eje no se deforma y las columnas no pasan de 24 px.
- **Colores validados** con la guía de visualización (contraste, separación para daltonismo y
  croma): una paleta de ocho colores para las empresas cliente, que se asignan siempre en el
  mismo orden; un color para las series únicas; y una rampa de un solo tono, de claro a oscuro,
  para solicitado, autorizado e instalado.
- **Accesible.** Cada barra escribe su nombre y su valor; la serie de tiempo tiene una tabla de
  datos, se recorre con las flechas y anuncia el período elegido. El valor nunca depende solo del
  color ni del puntero.

## Qué se retiró

- Rutas `/api/v1/power-bi/*`: resumen, paquete ZIP, token de 30 días, tablas para Power BI,
  proyecto conectado y demostración con enlace público.
- El proyecto PBIP (`PowerBI/`), los datos simulados y su generador, `Configurar-PowerBI.ps1`, las
  pantallas `/power-bi*` y `js/power-bi.js`.
- La configuración `PowerBi__ReportId`, `PowerBi__TenantId` y `PowerBiDemo__*`: si queda definida
  en un servidor, se ignora.
- Un token de Power BI emitido antes (claim `alcance=powerbi`) se rechaza con 401 aunque siga
  vigente. Sin esa regla, al quitar el middleware que lo limitaba a leer tablas, habría valido
  como una sesión completa hasta su vencimiento.

La versión anterior está en el historial de Git (commit `79f93f0`) y sus evidencias siguen en
`04_SEGUIMIENTO/POWER_BI_2026_11_02`, `POWER_BI_2026_11_15` y `MODULOS_2026_11_08`.

## Validación

- `dotnet test AFRISAN.slnx`: 503 pruebas al 29/11/2026 (482 al 28/11), entre ellas las de las series, el eje, el rechazo de
  los tokens antiguos y la ausencia de las rutas de Power BI.
- `node AFRISAN_NUEVO/04_SEGUIMIENTO/GRAFICOS_2026_11_28/validar_graficos.mjs`: API real con
  PostgreSQL embebido y un recorrido conocido; 55 comprobaciones
  ([evidencia](../04_SEGUIMIENTO/GRAFICOS_2026_11_28/README.md)).
- Revisión en el navegador el 28/11/2026, en escritorio y a 375 px de ancho.

**Pendiente:** probar con los datos de Supabase y publicar la API y la web en Azure. Hay que
publicarlas juntas: la web nueva usa `/api/v1/graficos`, que la API publicada todavía no tiene.
