# Retiro por el técnico, cambio y revisión posterior

Actualización del 25 de octubre de 2026, a partir de la explicación de Dante.
Prevalece sobre las propuestas anteriores que atribuían el registro del despacho
a Bodega o enviaban directamente el término técnico al Autorizador.

Actualización del 15/11/2026 (D-39 a D-43), después del recorrido completo del 14/11:
Bodega puede devolver la OT al técnico, el Autorizador puede anular una OT sin retiros
ni trabajos, el peso se compara entre etapas con una tolerancia de 200 g y el cilindro
retirado vuelve a Bodega «Vacío». Las definió el responsable del proyecto, están en la
migración `11` y no se han validado con AFRISAN, cuya contraparte no está disponible
desde el 11/11 (D-36). Detalle en el [registro de decisiones](../04_SEGUIMIENTO/DECISIONES_Y_PENDIENTES.md)
y en las [correcciones del 14/11](../04_SEGUIMIENTO/CORRECCIONES_2026_11_14/README.md).

## Orden confirmado

1. El técnico elige en Bodega los cilindros del encargo de su OT.
2. Al llevárselos, registra el peso de salida y la fotografía de la balanza. El
   sistema los marca automáticamente en proceso de despacho, bajo su custodia.
3. Al realizar el cambio, identifica los cilindros y registra sus pesos con las
   fotos correspondientes. Se conservan las fotos del retirado y del instalado,
   exigidas en la definición anterior del reemplazo.
4. El técnico informa la entrega del retirado a Bodega y envía el trabajo a revisión.
5. Bodega recibe físicamente el cilindro, confirma su identificación y su peso,
   y aprueba el trabajo. Informar una devolución no equivale a recibirla.
6. Después de esa aprobación, el Autorizador revisa las fotografías contra el
   registro de salida, terreno y recepción. Su revisión queda registrada antes
   del cierre administrativo.

Se distinguen la autorización inicial del pedido y la revisión final del trabajo.
El Autorizador continúa creando/asignando la OT en el prototipo; la explicación
nueva cambia el responsable del retiro y el orden de revisión posterior.

## Implementación de revisión

- La selección del técnico muestra solamente cilindros disponibles y pesados en
  Bodega de los refrigerantes encargados en su OT. No permite listar el inventario
  completo desde la cuenta de Técnico.
- Cada retiro exige su peso y una foto JPEG, PNG o WebP. Guarda actor, fecha y
  código del cilindro. Un reintento idéntico no crea otro despacho.
- Estados de OT: Asignada → En proceso de despacho → En terreno → Pendiente de
  aprobación de Bodega → Pendiente de revisión del Autorizador → Cerrada. Antes de
  aprobarla, Bodega puede devolver la OT a En terreno con un motivo; el técnico
  corrige y la vuelve a enviar (D-39). El Autorizador puede anular, con un motivo,
  una OT Asignada que todavía no tiene retiros de Bodega ni trabajos: queda Anulada,
  un estado final, y los cilindros previstos para retiro quedan libres (D-40).
- Los pesos de terreno y de recepción se conservan por separado y la diferencia
  queda visible para revisión humana. Desde el 15/11 rige una tolerancia de 200 g
  entre etapas (D-42): el peso instalado no puede diferir en más de 200 g del peso
  de salida de Bodega, y un cilindro retirado no puede pesar más de 200 g sobre su
  último peso registrado, con las rectificaciones aprobadas.
- Bodega no puede aprobar mientras haya retirados sin recibir, envases de esa OT
  todavía sin instalar ni devolver, incidencias sin conclusión o rectificaciones
  pendientes (D-41). Debe existir el término técnico.
- El cilindro retirado vuelve a Bodega como «Vacío» y no se entrega a otra OT hasta
  que Bodega registre su pesaje de recarga con foto, que lo deja «Disponible». El
  cilindro despachado que no se usó vuelve «Disponible» (D-43).
- El Autorizador no puede revisar las fotos ni registrar su aprobación final
  antes de la aprobación de Bodega. La API aplica ese orden además de la pantalla.
- Las dos revisiones conservan usuario, fecha y observación. No se reemplazan
  libremente fotos ni pesos confirmados.

El botón de revisión registra la declaración del usuario; el software no acredita
automáticamente que una foto sea legible ni que corresponda a una balanza real.

## Límites del acuerdo y pendientes

Se implementó la selección por refrigerante del pedido. Después se definieron la
rectificación de pesos con aprobación del Autorizador (D-24, 08/11), la devolución de
la OT por Bodega antes de aprobarla (D-39) y la tolerancia de peso entre etapas (D-42).
Siguen sin definir una reserva previa de códigos específicos, la guía/ERP y el rechazo
de una OT después de la aprobación de Bodega. No se añadieron por inferencia consumos,
cargas a equipos ni emisiones.

La persistencia de este flujo en PostgreSQL (`afrisan`) y el almacenamiento de las fotografías en el bucket privado `afrisan-evidencias` de Supabase Storage quedaron implementados y verificados el **02/11/2026** (37 comprobaciones de persistencia y 55 de Storage). El retiro requiere conexión para confirmar disponibilidad y custodia; los borradores de terreno conservan el mecanismo local en `IndexedDB`.

Evidencias: [flujo implementado y pruebas](../04_SEGUIMIENTO/FLUJO_TERRENO_2026_10_25/README.md) · [persistencia PostgreSQL](../04_SEGUIMIENTO/PERSISTENCIA_2026_11_02/README.md) · [Supabase Storage](../04_SEGUIMIENTO/STORAGE_2026_11_02/README.md).
