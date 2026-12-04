# Procesos del negocio

Último acuerdo, 25/10/2026:
[retiro del Técnico, cambio, confirmación de Bodega y revisión del Autorizador](12_FLUJO_TERRENO_DESPACHO_Y_REVISION.md).
Prevalece sobre las propuestas previas de despacho y orden de revisión.

Responsable: Dante Moya. Fecha: 19 de octubre de 2026.

**Estado al 29/11/2026:** los procesos de esta carpeta están implementados sobre PostgreSQL
en Supabase; los gráficos (D-51) aún no se publican en Azure. Las reglas que definió el
responsable del proyecto falta validarlas con AFRISAN, cuya contraparte no está disponible
desde el 11/11 (D-36). Los documentos conservan cómo se acordó cada proceso; el estado de
cada requisito está en la
[especificación de requisitos](<../../Fase 2/Evidencias Proyecto/Evidencias de documentación/08_Especificacion_de_Requisitos_Afrisan_DM.docx>).

Los documentos distinguen **acuerdos expresos**, **propuestas en revisión** y
**pendientes**. No son evidencia de implementación ni aceptación del cliente.

Alcance inicial: PN-01 y PN-02. El 20 de octubre Dante autorizó programar los
procesos del técnico; su entrega en memoria y pendientes están en
[TRABAJO_TECNICO.md](../03_CODIGO/TRABAJO_TECNICO.md). Los demás procesos se
mantienen en revisión. La explicación nueva de la OT está en
[Definición de Dante](07_OT_DEFINICION_DANTE.md), con las preguntas abiertas.

La última distribución de responsabilidades está registrada en
[Responsables de procesos](08_RESPONSABLES_PROCESOS.md): Autorizador es un rol
nuevo, el proceso 4 corresponde al técnico y la numeración ya fue confirmada.
Los detalles de acciones y la regla de jerarquía de límites siguen diferenciados.

El recorrido del técnico está en [Procesos del técnico](09_PROCESOS_TECNICO.md).
La versión programada no constituye aprobación de sus pasos pendientes.

El recorrido del Autorizador está en
[Procesos del Autorizador](10_PROCESOS_AUTORIZADOR.md): solicitud y creación,
autorización y asignación, revisión y cierre, excesos y correcciones. Distingue
los acuerdos, los detalles pendientes y el alcance del prototipo actual.

También forma parte del alcance el [Módulo de gráficos](11_MODULO_GRAFICOS.md),
recordado expresamente por Dante el 20/10/2026. Desde el 28/11/2026 son gráficos propios de
la aplicación, en reemplazo de Power BI (D-51).

| ID | Proceso | Estado |
| --- | --- | --- |
| PN-01 | [Registro de refrigerantes y cilindros](01_REGISTRO_REFRIGERANTES_Y_CILINDROS.md) | Implementado sobre Supabase: catálogo, alta con código `AF-00001`, pesaje inicial con foto y recarga (D-43, D-47 y D-48); reglas sin validar con AFRISAN. |
| PN-02 | [Consulta de inventario](02_CONSULTA_INVENTARIO.md) | Implementado: inventario, ficha, historial, pesajes con fotos e identificación por código, dirección o serie (QR opcional, D-52); aceptación pendiente. |
| PN-03 | [OT: definición de Dante](07_OT_DEFINICION_DANTE.md) | Implementada según el [flujo vigente](12_FLUJO_TERRENO_DESPACHO_Y_REVISION.md), con datos del pedido (D-49), devolución (D-39) y anulación (D-40). La propuesta anterior de OT/guía se conserva como antecedente. |
| PN-04 | [Despacho de cilindros](05_DESPACHO_CILINDROS.md) | Reemplazado por el retiro del Técnico con peso y foto del [flujo vigente](12_FLUJO_TERRENO_DESPACHO_Y_REVISION.md), implementado (RF-02). |
| PN-05 | [Pendientes de devolución](06_SEGUIMIENTO_CUSTODIA.md) | Custodia y retornos implementados y verificados (RF-07); reglas sin validar con AFRISAN. |
| Siguientes | [Despacho, terreno, retorno y demás procesos](03_PROCESOS_PENDIENTES.md) | Despacho, terreno y retorno implementados según el flujo vigente; disposición, certificados (RF-08) y Defontana, diferidos. |

Antes de alterar el MER o programar un proceso, registrar aquí sus cambios de
actores, entradas, pasos, reglas y resultados. Las decisiones comunes están en
[Contexto y acuerdos](00_CONTEXTO_Y_ACUERDOS.md).
