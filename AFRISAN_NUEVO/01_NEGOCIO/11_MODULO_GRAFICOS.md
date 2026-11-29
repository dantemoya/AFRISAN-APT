# Módulo de gráficos

Fecha: 20 de octubre de 2026.
Última actualización de alcance: **28 de noviembre de 2026** (D-51).

## Alcance confirmado

Dante recordó expresamente que la aplicación debe incluir un módulo de gráficos. Al principio se
preparó con Power BI (02/11/2026). El **28/11/2026** decidió reemplazar Power BI por gráficos
propios dentro de la aplicación, implementados por el proyecto: la API calcula los totales y la
web los dibuja, sin cuentas, licencias ni servicios de Microsoft. Las reglas de los indicadores no
cambian. Detalle técnico en [GRAFICOS.md](../03_CODIGO/GRAFICOS.md).

El 02/11/2026 Dante dejó las emisiones de carbono como módulo opcional futuro. La entrega actual
no depende de cálculos, factores ni gráficos de emisiones o CO₂e.

## Indicadores

Propuesta inicial de indicadores y su estado al 28/11/2026:

| Indicador propuesto | Estado |
| --- | --- |
| Inventario de cilindros por refrigerante, estado y ubicación | Incluido |
| Kilos solicitados, autorizados e instalados por sucursal, refrigerante y período | Incluido: por refrigerante, y por sucursal en el consumo (instalados y solicitados) |
| Comparación con límites semanales y mensuales | Pendiente; el módulo de límites muestra su propio avance |
| OT por estado, sucursal y técnico | Incluido |
| Cilindros retirados pendientes de recepción y diferencias registradas | Pendientes de recepción incluidos; las diferencias de peso entre etapas, pendientes |
| Costos históricos según las cantidades y precios aplicados a cada operación | Incluido: costo CLP por refrigerante y por período |

Filtros: fechas, sucursal, refrigerante y técnico. El estado de la OT se ve en su propio gráfico.

## Módulo opcional futuro: emisiones de carbono

Los indicadores ambientales de CO₂e, las fórmulas de emisiones y los factores GWP quedan
diferidos. No son requisitos de implementación ni de aceptación de la entrega actual. Si se
retoman, deberán acordarse masa, factores, fuentes y metodología; los kilos de cilindros
reemplazados no equivalen automáticamente a emisiones reales.

## Datos y acceso

Consultan el módulo Administrador y Jefatura, con alcance global de gestión y autorización en la
API. Otros roles no acceden. Confirmar cualquier ampliación y el aislamiento por sucursal antes
de abrirlo a otros roles.

Los gráficos se calculan con los registros operativos y conservan el historial de
autorizaciones, precios y pesos corregidos. La API entrega solo totales: no exporta filas, claves
de usuario ni fotografías de pesaje.

## Estado actual

Implementado el 28/11/2026 en `/graficos` y probado con PostgreSQL embebido y en el navegador.
Falta probarlo con los datos de Supabase, publicarlo en Azure y validar los indicadores con
AFRISAN.
