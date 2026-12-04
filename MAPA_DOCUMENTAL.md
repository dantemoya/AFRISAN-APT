# Mapa documental del proyecto AFRISAN

Índice de toda la documentación del proyecto, ordenada por las áreas del ciclo de
vida de un proyecto de software. Corte: **29/11/2026**. Responsable: Dante Moya.

## Cómo se armó este mapa

Se comparó la documentación del repositorio con la que suelen exigir los proyectos
de software reales:

- **Gestión del proyecto:** los artefactos de la guía PMBOK (acta, registros de
  interesados, riesgos, cambios y lecciones aprendidas, informes de avance y de cierre).
- **Ingeniería de software:** los elementos de información de ISO/IEC/IEEE 15289,
  que define el contenido de la documentación de los procesos de ISO/IEC/IEEE 12207.
  En particular: especificación de requisitos (ISO/IEC/IEEE 29148), descripción de
  arquitectura (ISO/IEC/IEEE 42010), documentación de pruebas (ISO/IEC/IEEE 29119-3),
  descripción de interfaces, procedimiento de transición, documentación de usuario
  y de operación.
- **Cumplimiento:** el registro de tratamiento de datos personales que pide la
  Ley 21.719 de Chile (vigencia prevista el 01/12/2026; hay un proyecto en el
  Congreso para postergarla).

Cada documento indica su estado: **Existente**, **Nuevo (fecha)** si se agregó en las
revisiones desde el 11/11, o **Pendiente** si depende de un hecho que todavía no ocurre.

## 1. Inicio y gestión del proyecto

| Documento | Ubicación | Estado |
| --- | --- | --- |
| Acta de constitución (objetivos, alcance, RF, RNF, riesgos iniciales, gobernanza) | `Fase 1/Documentación del proyecto/00_Acta_de_Constitucion_Afrisan_DM.docx` | Existente |
| Product backlog con criterios de aceptación | `Fase 1/Documentación del proyecto/01_Product_Backlog_Afrisan_DM.xlsx` | Existente |
| Sprint backlog | `Fase 1/Documentación del proyecto/02_Sprint_Backlog_Afrisan_DM.xlsx` | Existente |
| Plan de trabajo e hitos | `Fase 1/Documentación del proyecto/03_Plan_de_Trabajo_e_Hitos_Afrisan_DM.xlsx` | Existente; mismo desfase de una semana que la carta Gantt |
| Carta Gantt | `Fase 1/Documentación del proyecto/04_Carta_Gantt_Afrisan_DM.xlsx` | Existente; las semanas cuentan desde el 06/08, una antes que el calendario oficial (ver la línea base) |
| **Línea base de planificación con el calendario oficial** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/16_Linea_Base_de_Planificacion_Afrisan_DM.md` | Nuevo (14/11) |
| **Visión del producto, definición de hecho (DoD) y retrospectivas de la Fase 2** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/14_Vision_DoD_y_Retrospectivas_Afrisan_DM.md` | Nuevo (14/11) |
| Estructura de desglose del trabajo (EDT) | `Fase 1/Documentación del proyecto/Arquitectura/AFRISAN_03_EDT_3_NIVELES.png` | Existente |
| Plan de comunicación y registro de interesados | `Fase 1/Documentación del proyecto/06_Plan_de_Comunicacion_Afrisan_DM.docx` | Existente |
| Matriz RACI | `Fase 1/Documentación del proyecto/08_Matriz_RACI_Afrisan_DM.docx` | Existente |
| Registro de decisiones y cambios (D-01 a D-52) | `AFRISAN_NUEVO/04_SEGUIMIENTO/DECISIONES_Y_PENDIENTES.md` | Existente |
| Tablero de seguimiento por sprints | `AFRISAN_NUEVO/04_SEGUIMIENTO/TRELLO_2026_11_19/Tablero_AFRISAN.md` (corte del 19/11; los anteriores, en `TRELLO_2026_11_18/`, `TRELLO_2026_11_08/` y `TRELLO_2026_10_29/`) | Existente |
| Informes de Fase 1, avance y monitoreo | `Fase 1/…/05_…`, `Fase 2/Evidencias Proyecto/Evidencias de documentación/02_` y `03_` | Existente |
| **Informe final del Proyecto APT** | `Fase 2/Evidencias Grupales/Informe_Final_Proyecto_APT_Afrisan_DM.docx` | Existente; movido el 14/11 a la carpeta que pide el docente, actualizado al 15/11 (recorrido completo y correcciones D-39 a D-43) y revisado el 29/11 (gráficos propios, D-51, y correcciones del 29/11) |
| **Presentación final de Fase 2** | `Fase 2/Evidencias Grupales/Presentacion_Final_Fase_2_Afrisan_DM.pptx` (y `.pdf`) | Nuevo (19/11); expuesta ese día. Reemplaza a `Fase 2/Evidencias Proyecto/Presentación Proyecto.pptx` (08/11) |
| **Registro de riesgos, supuestos y lecciones aprendidas** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/10_Registro_de_Riesgos_y_Lecciones_Afrisan_DM.xlsx` | Nuevo (11/11) |
| **Acta de cierre del proyecto** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/12_Acta_de_Cierre_del_Proyecto_Afrisan_DM.docx` | Nuevo (11/11), se firma al cierre |
| **Estimación de costos de desarrollo y operación** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/13_Estimacion_de_Costos_Afrisan_DM.xlsx` | Nuevo (11/11); falta la tarifa por hora |
| **Licencia del código** | `LICENSE` | Nuevo (11/11) |

## 2. Requisitos

| Documento | Ubicación | Estado |
| --- | --- | --- |
| Entrevista técnica con AFRISAN | `Fase 1/Documentación del proyecto/07_Pauta_y_Registro_de_Entrevista_Afrisan_DM.docx` | Existente |
| Reglas de negocio por proceso (PN-01 a PN-05 y flujo vigente) | `AFRISAN_NUEVO/01_NEGOCIO/` | Existente; estado de cada proceso actualizado al 29/11 |
| **Especificación de requisitos de software (ERS)** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/08_Especificacion_de_Requisitos_Afrisan_DM.docx` | Nuevo (11/11); actualizado al 29/11 |

## 3. Diseño

| Documento | Ubicación | Estado |
| --- | --- | --- |
| Arquitectura 4+1 y modelo de datos | `Fase 1/Documentación del proyecto/Arquitectura/01_Arquitectura_y_Modelo_de_Datos_Afrisan_DM.docx` | Existente |
| Evaluación de arquitectura ATAM | `Fase 1/Documentación del proyecto/Arquitectura/AFRISAN_ATAM_Fase_1_Arquitectura_Propuesta.docx` | Existente |
| Diagramas de despliegue y componentes, MER y mockups | `Fase 1/Documentación del proyecto/Sprint 0/` | Existente (diseño de la Fase 1, modelo de recarga) |
| **Diagramas UML vigentes (casos de uso, componentes, secuencia) y MER del esquema actual** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/15_Diagramas_UML_y_Modelo_de_Datos_Afrisan_DM.md` | Nuevo (14/11); actualizado al 29/11 (gráficos propios, devolución, anulación, recarga y QR opcional) |
| Diccionario de datos | `AFRISAN_NUEVO/02_BASE_DATOS/DICCIONARIO_ESQUEMA_AFRISAN.md` | Existente |
| Scripts de base de datos (modelo `05`, `07` y migraciones `08` a `12`) | `AFRISAN_NUEVO/02_BASE_DATOS/` | Existente |
| **Especificación de la API (interfaces)** | `AFRISAN_NUEVO/03_CODIGO/API.md` | Nuevo (11/11) |

## 4. Construcción

| Documento | Ubicación | Estado |
| --- | --- | --- |
| Guía técnica del código | `AFRISAN_NUEVO/03_CODIGO/README.md` | Existente |
| Persistencia, Storage, Supabase y gráficos | `AFRISAN_NUEVO/03_CODIGO/PERSISTENCIA.md`, `STORAGE.md`, `CONEXION_SUPABASE.md`, `GRAFICOS.md` (reemplaza a `POWER_BI.md` desde el 28/11/2026) | Existente |
| Módulos (trabajo técnico, mantenedores, costos y límites) | `AFRISAN_NUEVO/03_CODIGO/TRABAJO_TECNICO.md`, `MANTENEDORES_Y_BAJAS.md`, `COSTOS_Y_LIMITES.md` | Existente |
| **Guía de contribución y estándares** | `CONTRIBUTING.md` | Nuevo (11/11) |
| **Notas de versión** | `CHANGELOG.md` | Nuevo (11/11) |

## 5. Pruebas

| Documento | Ubicación | Estado |
| --- | --- | --- |
| Plan de pruebas | `Fase 2/Evidencias Proyecto/Evidencias de documentación/06_Plan_de_Pruebas_Afrisan_DM.docx` | Existente (versión 1.4 del 29/11, con el recorrido del 14/11 y D-51) |
| Matriz de casos, aceptación, satisfacción, trazabilidad y defectos | `Fase 2/Evidencias Proyecto/Evidencias de documentación/07_Matriz_de_Casos_de_Prueba_Afrisan_DM.xlsx` | Existente (29/11: 72 casos y 17 defectos) |
| Pruebas automatizadas (xUnit) | `AFRISAN_NUEVO/03_CODIGO/Afrisan.Nuevo.Pruebas/` y `.github/workflows/ci.yml` | Existente |
| Evidencias de validación por incremento | `AFRISAN_NUEVO/04_SEGUIMIENTO/` | Existente |
| Informe de resultados de pruebas | Se incorpora al informe final | Pendiente: después de ejecutar despliegue, terreno y aceptación |

## 6. Transición, operación y uso

| Documento | Ubicación | Estado |
| --- | --- | --- |
| Guía de despliegue | `AFRISAN_NUEVO/03_CODIGO/DESPLIEGUE.md` | Existente |
| Manual de usuario por rol | `AFRISAN_NUEVO/03_CODIGO/MANUAL_USUARIO.md` | Existente |
| **Manual de operación (respaldo, recuperación, secretos, incidentes)** | `AFRISAN_NUEVO/03_CODIGO/MANUAL_OPERACION.md` | Nuevo (11/11) |
| **Plan de implantación y capacitación** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/09_Plan_de_Implantacion_y_Capacitacion_Afrisan_DM.docx` | Nuevo (11/11) |
| **Registro de tratamiento de datos personales** | `Fase 2/Evidencias Proyecto/Evidencias de documentación/11_Registro_de_Tratamiento_de_Datos_Afrisan_DM.docx` | Nuevo (11/11) |
| Acta de aceptación del cliente | Plantilla en el anexo A del plan de pruebas | Pendiente: se firma en la sesión de aceptación |

## 7. Decisiones del responsable del proyecto

- **Licencia del código (decidida el 11/11/2026).** El código es propiedad del autor,
  con todos los derechos reservados ([LICENSE](LICENSE)). AFRISAN necesita un acuerdo
  por escrito para usarlo en su operación.
- **Costo del proyecto (11/11/2026).** La estimación de costos (documento 13) calcula
  las horas de desarrollo y el costo mensual de operar en Azure (East US) y Supabase
  (us-east-1). Falta la tarifa por hora, que no aparece en ningún documento.
- **Acuerdo de nivel de servicio.** No aplica mientras no exista un contrato de soporte
  con AFRISAN; el plan de implantación define el soporte durante la implantación.

## 8. Situación de la contraparte

Al 11/11/2026 la contraparte de AFRISAN no está disponible. Por eso no hay revisión
del sprint con el cliente y quedan abiertos la aceptación, la marcha blanca y los datos
que solo AFRISAN puede definir (registro de tratamiento de datos). El plan de
implantación (sección 3.1) describe cómo sigue el proyecto sin ella.

## Referencias

- International Organization for Standardization. (2019). *ISO/IEC/IEEE 15289:2019 Systems and software engineering — Content of life-cycle information items (documentation)*.
- International Organization for Standardization. (2018). *ISO/IEC/IEEE 29148:2018 Systems and software engineering — Life cycle processes — Requirements engineering*.
- International Organization for Standardization. (2021). *ISO/IEC/IEEE 29119-3:2021 Software testing — Part 3: Test documentation*.
- Project Management Institute. (2021). *A guide to the project management body of knowledge (PMBOK guide)* (7.ª ed.).
- Ley N.° 21.719 de 2024. Regula la protección y el tratamiento de los datos personales y crea la Agencia de Protección de Datos Personales. Diario Oficial de la República de Chile.
