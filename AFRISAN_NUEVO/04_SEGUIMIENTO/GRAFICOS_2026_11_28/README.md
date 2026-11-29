# Módulo de gráficos propio · 28/11/2026 (D-51)

Evidencia del reemplazo del módulo Power BI por gráficos implementados en la aplicación.
Descripción del módulo y reglas de cada indicador: [GRAFICOS.md](../../03_CODIGO/GRAFICOS.md).

## Qué se probó

| Prueba | Cómo | Resultado |
| --- | --- | --- |
| Unitarias e integración HTTP (xUnit) | `dotnet test AFRISAN.slnx` | 482 pruebas aprobadas. Incluyen las series por día, semana y mes, las marcas del eje, los textos de los períodos, que las rutas `/api/v1/power-bi/*` ya no existan y que un token de Power BI vigente se rechace |
| API real con PostgreSQL embebido | `node AFRISAN_NUEVO/04_SEGUIMIENTO/GRAFICOS_2026_11_28/validar_graficos.mjs` | 55 de 55 comprobaciones ([resultados](resultados_graficos.json)) |
| Pantalla en el navegador | Web local contra la API del guion (`--mantener`), cuenta de Jefatura de prueba | Correcta en escritorio y a 375 px de ancho |

### Guion sobre PostgreSQL embebido

Aplica los scripts `05` y `07` a `12` sobre una base vacía (no hay migración nueva) y arma un
recorrido conocido con la API real: dos empresas con una sucursal cada una, dos gases, una OT
cerrada (agregado de 4,95 kg), una OT abierta (reemplazo de 2,95 kg sin recepción y con una
incidencia), una OT anulada y dos valoraciones (CLP y USD con cambio manual). Después comprueba:

- acceso: Administrador y Jefatura 200, Bodega, Autorizador y Técnico 403, sin sesión 401, y
  respuesta `no-store`;
- cada indicador con su valor esperado: 4 cilindros (1 sin pesaje), 1 OT abierta, 1 cerrada y
  1 anulada, 7,9 kg instalados, 1 retirado pendiente, 1 incidencia abierta y 105.550 CLP;
- inventario y OT por estado comparados con los listados de la API; OT por sucursal y técnico;
  kg solicitados, autorizados e instalados por gas sin la OT anulada; costo por gas; serie diaria;
  consumo por sucursal por mes y por semana (D-45);
- filtros por sucursal, gas y técnico (en el inventario, el técnico es el custodio), un período
  sin actividad, y los rechazos 400 de un rango invertido y de un identificador inválido;
- que las siete rutas de Power BI respondan 404, que un token de Power BI vigente y bien firmado
  se rechace (401) y que el mismo token sin ese alcance sí entre;
- que `--verificar-graficos` responda `CORRECTO` sin iniciar HTTP.

### Revisión en el navegador

- Los indicadores, los gráficos y las tablas muestran los mismos valores que el guion.
- Al pasar el puntero sobre una columna aparece su valor y su período; con las flechas se recorren
  los períodos y la lectura se anuncia. La tabla de datos de la serie tiene todos los valores.
- Cambiar la medida (kg, OT, incidencias, costo) y la agrupación (día, semana, mes) redibuja la
  serie; en los conteos el eje solo usa números enteros.
- A 375 px no hay desplazamiento horizontal: el gráfico mide el ancho real de su contenedor
  (301 px) y espacia los rótulos de las fechas.
- `/power-bi` lleva a `/graficos`. La consola del navegador no muestra errores.

## Lo que no se pudo probar

- **Datos de Supabase:** el 27/11 Supabase pausó el proyecto por inactividad (plan gratuito), y la
  API publicada en Azure responde 503 en `/health/ready`. Al reactivarlo, falta repetir la
  consulta con los datos reales y publicar la API y la web nuevas juntas.
- **Baterías del 08/11 (`Validar-Modulos.ps1`):** sus comprobaciones de Power BI en
  `validar_rectificaciones.mjs` y `validar_control.mjs` ahora consultan `/api/v1/graficos`, y el
  ejecutor ya no corre las validaciones del PBIP. No se pudieron ejecutar: desde D-48 (16/11) la
  API exige foto en el pesaje inicial y el alta de cilindros de `validar_api.mjs` no la envía, así
  que esas baterías fallan al inicio desde entonces, antes de este cambio.
  **Actualización 29/11:** las baterías se repararon y pasan completas, incluidas esas comprobaciones de
  gráficos ([`BATERIAS_2026_11_28`](../BATERIAS_2026_11_28/README.md)).
