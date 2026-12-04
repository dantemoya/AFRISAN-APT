# AFRISAN (`AFRISAN_NUEVO`) · Núcleo Técnico del Proyecto

## Estado al 29/11/2026

Todo lo que sigue está implementado y probado en el equipo local. Las migraciones
SQL `08` a `10` quedaron aplicadas en Supabase el 09/11/2026
([registro](04_SEGUIMIENTO/SUPABASE_2026_11_09.md)), la `11` el 15/11 y la `12` el 17/11.
La API y la web están publicadas en Azure con HTTPS desde el 15/11
([guía](03_CODIGO/DESPLIEGUE.md)); falta publicar lo corregido desde el 18/11
(D-51, DEF-07, DEF-08, DEF-15, DEF-16 y DEF-17).

| Incremento del 08/11 | Detalle |
| --- | --- |
| Usuarios, trabajo sin conexión, correcciones de peso (P05) y fuentes de Power BI | [MODULOS_2026_11_08](04_SEGUIMIENTO/MODULOS_2026_11_08/README.md) |
| Mantenedores y bajas de cilindros (migración `09`) | [MANTENEDORES_Y_BAJAS.md](03_CODIGO/MANTENEDORES_Y_BAJAS.md) |
| Precios, costos y límites por gas (migración `10`) | [COSTOS_Y_LIMITES.md](03_CODIGO/COSTOS_Y_LIMITES.md) |
| Gráficos de gestión (`/graficos`); desde el 28/11 reemplazan a Power BI (D-51) | [GRAFICOS.md](03_CODIGO/GRAFICOS.md) |
| Seguridad (HTTPS, Swagger solo en desarrollo, límite de inicio de sesión), xUnit e integración continua | [DESPLIEGUE.md](03_CODIGO/DESPLIEGUE.md) · `03_CODIGO/Afrisan.Nuevo.Pruebas` |
| Manual de usuario por rol | [MANUAL_USUARIO.md](03_CODIGO/MANUAL_USUARIO.md) |

- **Reglas sin validar:** las de correcciones de peso, costos y límites, y las del recorrido del 14/11 (D-39 a D-43), las aprobó el responsable del proyecto; falta validarlas con AFRISAN.
- **Diferidos:** disposición, certificados y Defontana.
- **Gráficos (28/11, D-51):** reemplazan al módulo Power BI; falta probarlos con los datos de Supabase y publicarlos en Azure.

Responsable e integrante único actual: **Dante Moya** · Corte actualizado: **29 de noviembre de 2026**.

Esta carpeta concentra la definición operativa del negocio, el modelo de datos en PostgreSQL/Supabase, el código fuente en `.NET 8` y las baterías de validación ejecutadas.

---

## 1. Organización de `AFRISAN_NUEVO`

| Carpeta | Contenido vigente al `29/11/2026` |
| --- | --- |
| [`01_NEGOCIO`](01_NEGOCIO/README.md) | Reglas e invariantes del negocio: catálogo de refrigerantes y cilindros (`PN-01`), consulta de inventario y QR (`PN-02`), órdenes de trabajo por reemplazo o agregado físico, retiro por el Técnico con peso y foto, recepción y aprobación de Bodega previa a la revisión del Autorizador, jerarquía de límites (`Bodega → Autorizador → Jefatura`) y módulo de gráficos (D-51), sin emisiones de carbono. |
| [`02_BASE_DATOS`](02_BASE_DATOS/README.md) | Esquema único **`afrisan`** en PostgreSQL 16 (Supabase) con **32 tablas y 9 vistas operativas** instaladas (`05_Crear_Afrisan_Sin_Emisiones.sql`, `06_Reemplazar_Esquemas_Por_Afrisan.sql`, `07_Habilitar_Persistencia.sql` y las migraciones `08` a `12`: `08` a `10` aplicadas el 09/11/2026, `11` el 15/11 y `12` el 17/11), [diccionario de datos](02_BASE_DATOS/DICCIONARIO_ESQUEMA_AFRISAN.md) generado desde el SQL y pruebas de validación SQL. |
| [`03_CODIGO`](03_CODIGO/README.md) | Solución [AFRISAN.slnx](../AFRISAN.slnx) en `.NET 8` (`Afrisan.Nuevo.Contratos`, `Afrisan.Nuevo.Api`, `Afrisan.Nuevo.Web`, `Afrisan.Nuevo.WebHost` y `Afrisan.Nuevo.Pruebas`) con persistencia PostgreSQL, Supabase Storage privado (`afrisan-evidencias`), borradores locales en `IndexedDB`, módulos de operación, control y gráficos, [guía de despliegue](03_CODIGO/DESPLIEGUE.md) y [manual de usuario](03_CODIGO/MANUAL_USUARIO.md). |
| [`04_SEGUIMIENTO`](04_SEGUIMIENTO/DECISIONES_Y_PENDIENTES.md) | Registro de decisiones (`D-01` a `D-52`) y evidencias verificables, incluidas las del 08/11 (`USUARIOS_2026_11_08`, `MODULOS_2026_11_08`, `MANTENEDORES_BAJAS_2026_11_08` y `COSTOS_LIMITES_2026_11_08`) y la aplicación de las migraciones del 09/11 ([`SUPABASE_2026_11_09.md`](04_SEGUIMIENTO/SUPABASE_2026_11_09.md)): [`SUPABASE_2026_11_02.md`](04_SEGUIMIENTO/SUPABASE_2026_11_02.md), [`PERSISTENCIA_2026_11_02`](04_SEGUIMIENTO/PERSISTENCIA_2026_11_02/README.md) (37 pruebas), [`STORAGE_2026_11_02`](04_SEGUIMIENTO/STORAGE_2026_11_02/README.md) (55 pruebas), [`POWER_BI_2026_11_02`](04_SEGUIMIENTO/POWER_BI_2026_11_02/README.md) (100 pruebas) y [`FLUJO_TERRENO_2026_10_25`](04_SEGUIMIENTO/FLUJO_TERRENO_2026_10_25/README.md) (274 pruebas). |

---

## 2. Documentación Académica Sincronizada (`Fase 1` y `Fase 2`)

- **[`Fase 1/Documentación del proyecto`](<../Fase 1/Documentación del proyecto>):** Acta de Constitución (`00`), Product Backlog (`01`), Sprint Backlog (`02`), Plan de Trabajo e Hitos (`03`), Carta Gantt (`04`), Informe de Fase 1 (`05`), Plan de Comunicación (`06`), Entrevista (`07`), Matriz RACI (`08`), Retrospectivas (`09`), `Sprint 0/` y `Arquitectura/`.
- **[`Fase 2/Evidencias Proyecto/Evidencias de documentación`](<../Fase 2/Evidencias Proyecto/Evidencias de documentación>):** Plan de Trabajo y Backlog de Fase 2 (`01`), Informe de Avance de Fase 2 (`02`), Monitoreo y Ajustes (`03`), Evidencias y Pendientes (`05`), documentos `06` a `16` (pruebas, requisitos, implantación, riesgos, datos personales, cierre, costos, visión, UML y línea base) y Anexo de Arquitectura y Modelo de Datos (`ANEXOS/01_Arquitectura_y_Modelo_de_Datos_Afrisan_DM.docx`). El informe final, antes `04`, está en `Fase 2/Evidencias Grupales/` desde el 14/11.
